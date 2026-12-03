using Blog.Fu.Common.Extensions;
using Blog.Fu.EFCore.Interceptor;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Blog.Fu.EFCore.Factory;

public class EFCoreFactory(IConfiguration configuration,
#if DEBUG
                     DBLogCommandInterceptor dBLogCommandInterceptor,
#endif
                     DbMasterSlaveCommandInterceptor dbMasterSlaveCommandInterceptor,
                     SaveAddIdentityInterceptor saveAddIdentityInterceptor)
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TDbContext"></typeparam>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public TDbContext CreateDbContext<TDbContext>() where TDbContext : DbContext, new()
    {
        string useSql = configuration.GetSection("UseSQL").Value ?? throw new Exception("请配置数据库连接");
        return CreateDbContext<TDbContext>(useSql);
    }
    /// <summary>
    /// default SQLSever
    /// </summary>
    /// <param name="useSql">MySQL | SQLSever | SQLite |Oracle | PostgreSQL</param>
    /// <returns></returns>
    /// <exception cref="Exception"></exception>
    public TDbContext CreateDbContext<TDbContext>(string? useSql = default) where TDbContext : DbContext, new()
    {
        useSql ??= "SQLSever";

        DbContextOptionsBuilder<TDbContext> dbContextOptionsBuilder = new();
#if DEBUG
        dbContextOptionsBuilder.AddInterceptors(dBLogCommandInterceptor);
#endif
        if (configuration.GetSection("IsReadWriteSeparation").Value.ToBool())
        {
            dbContextOptionsBuilder
                .AddInterceptors(dbMasterSlaveCommandInterceptor);
        }
        dbContextOptionsBuilder.AddInterceptors(saveAddIdentityInterceptor);
        dbContextOptionsBuilder = useSql switch
        {
            //"MySQL" => dbContextOptionsBuilder.UseMySql(Get(), ServerVersion.Parse("8.0.22-mysql"))
            //.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "SQLSever" => dbContextOptionsBuilder
            .UseSqlServer(Get(), s =>
            {
#if DEBUG
                s.EnableRetryOnFailure();
#endif
            }).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "SQLite" => dbContextOptionsBuilder.UseSqlite(Get()).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "Oracle" => dbContextOptionsBuilder.UseOracle(Get()).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "PostgreSQL" => dbContextOptionsBuilder.UseNpgsql(Get()).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            _ => dbContextOptionsBuilder.UseSqlServer(Get()).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
        };

        PooledDbContextFactory<TDbContext> pooledDbContextFactory = new(dbContextOptionsBuilder.Options);
        TDbContext context = pooledDbContextFactory.CreateDbContext();
        //var context = new BlogDBContext(dbContextOptionsBuilder.Options);
        if (useSql == "PostgreSQL")
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
        }

        return context;
        string Get()
        {
            return configuration.GetConnectionString(useSql) ?? throw new Exception($"请配置{useSql}数据库连接");
        }
    }

}

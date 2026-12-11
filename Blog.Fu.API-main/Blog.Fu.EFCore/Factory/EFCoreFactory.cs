using Blog.Fu.Common.Extensions;
using Blog.Fu.EFCore.Interceptor;

using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;

using System.Collections.Concurrent;

namespace Blog.Fu.EFCore.Factory;

public class EFCoreFactory(IConfiguration configuration,
#if DEBUG
                     DBLogCommandInterceptor dBLogCommandInterceptor,
#endif
                     SaveAddIdentityInterceptor saveAddIdentityInterceptor)
{
    // 修改人：fgz
    // 修改时间：2026-12-08 11:05
    // 修改内容：原来每次解析 DbContext 都 new 一个 PooledDbContextFactory，连接池随请求创建又丢弃；
    //           改为按“上下文类型 + Provider”缓存工厂，DbContext 仍按作用域创建/释放。
    private static readonly ConcurrentDictionary<string, object> PooledFactories = new(StringComparer.Ordinal);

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
        useSql ??= "SQLServer";

        // 修改人：fgz
        // 修改时间：2026-12-10 17:24
        // 修改内容：修正历史拼写 SQLSever，统一为 SQLServer；读取连接串时兼容旧键，已有部署不必立刻改环境变量。
        useSql = string.Equals(useSql, "SQLSever", StringComparison.OrdinalIgnoreCase) ? "SQLServer" : useSql;

        DbContextOptionsBuilder<TDbContext> dbContextOptionsBuilder = new();
#if DEBUG
        dbContextOptionsBuilder.AddInterceptors(dBLogCommandInterceptor);
#endif
        dbContextOptionsBuilder.AddInterceptors(saveAddIdentityInterceptor);
        // 修改人：fgz
        // 修改时间：2026-12-08 11:10
        // 修改内容：连接串只解析一次；缓存键带上连接串，避免同一进程切换/覆盖数据库时复用旧连接池。
        string connectionString = Get();
        dbContextOptionsBuilder = useSql switch
        {
            "SQLServer" => dbContextOptionsBuilder
            .UseSqlServer(connectionString, s =>
            {
#if DEBUG
                s.EnableRetryOnFailure();
#endif
            }).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "SQLite" => dbContextOptionsBuilder.UseSqlite(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "Oracle" => dbContextOptionsBuilder.UseOracle(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            "PostgreSQL" => dbContextOptionsBuilder.UseNpgsql(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking),
            _ => dbContextOptionsBuilder.UseSqlServer(connectionString).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
        };

        string cacheKey = $"{typeof(TDbContext).FullName}:{useSql}:{connectionString}";
        PooledDbContextFactory<TDbContext> pooledDbContextFactory = (PooledDbContextFactory<TDbContext>)PooledFactories.GetOrAdd(
            cacheKey,
            _ => new PooledDbContextFactory<TDbContext>(dbContextOptionsBuilder.Options));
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
            // 修改人：fgz
            // 修改时间：2026-12-10 17:24
            // 修改内容：SQLServer 优先读新键，回退旧拼写 SQLSever；其它 Provider 保持原键。
            if (string.Equals(useSql, "SQLServer", StringComparison.OrdinalIgnoreCase))
            {
                return configuration.GetConnectionString("SQLServer")
                    ?? configuration.GetConnectionString("SQLSever")
                    ?? throw new Exception("请配置 SQLServer 数据库连接");
            }

            return configuration.GetConnectionString(useSql) ?? throw new Exception($"请配置{useSql}数据库连接");
        }
    }

}

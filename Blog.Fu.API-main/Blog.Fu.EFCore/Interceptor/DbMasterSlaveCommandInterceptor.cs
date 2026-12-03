using Blog.Fu.Common.Extensions;

using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

using System.Data.Common;
using System.Transactions;

namespace Blog.Fu.EFCore.Interceptor;
/// <summary>
/// 读写分离拦截器
/// </summary>
public class DbMasterSlaveCommandInterceptor(IConfiguration configuration) : DbCommandInterceptor
{
    private IConfiguration Configuration { get; } = configuration;

    private static IConfigurationSection[]? readArray = null;
    private string? GetSlaveConnectionString()
    {
        readArray ??= Configuration.GetSection(Configuration.GetSection("UseSQL").Value!).GetChildren().ToArray();
        return readArray.Length == 0 ? null : readArray[new Random().Next(0, readArray.Length)].Value ?? throw new Exception("请配置读库");
    }
    private void UpdateToSlave(DbCommand command)
    {
        if (command.CommandText.ToLower().StartsWith("SELECT", StringComparison.InvariantCultureIgnoreCase))
        {
            bool isDistributedTran = Transaction.Current != null &&
                                     Transaction.Current.TransactionInformation.Status !=
                                     TransactionStatus.Committed;
            bool isDbTran = command.Transaction != null;
            if (!isDbTran && !isDistributedTran && command.Connection != null)
            {
                command.Connection.Close();
                string? connectionString = GetSlaveConnectionString();
                if (connectionString.IsNotNull())
                {
                    command.Connection.ConnectionString = connectionString;
                }

                command.Connection.Open();

            }
        }
    }
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        UpdateToSlave(command);
        return base.ReaderExecuting(command, eventData, result);
    }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        UpdateToSlave(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
    {
        UpdateToSlave(command);
        return base.ScalarExecuting(command, eventData, result);
    }
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
    {
        UpdateToSlave(command);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }
}

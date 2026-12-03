using Blog.Fu.Common.Extensions;

using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

using System.Collections.Concurrent;
using System.Data;
using System.Data.Common;
using System.Text;
namespace Blog.Fu.EFCore.Interceptor;
/// <summary>
/// SQL日志记录拦截器
/// </summary>
public class DBLogCommandInterceptor(ILogger<DBLogCommandInterceptor> logger) : DbCommandInterceptor
{
    private readonly ConcurrentDictionary<DbCommand, DateTime> MStartTime = new();

    private void OnStart(DbCommand command)
    {
        _ = MStartTime.TryAdd(command, DateTime.Now);
    }

    private void Log(DbCommand command)
    {
        _ = MStartTime.TryRemove(command, out DateTime startTime);
        TimeSpan duration = startTime != default ? DateTime.Now - startTime : TimeSpan.Zero;
        string sql = command.CommandText;
        StringBuilder parameters = new();
        foreach (DbParameter param in command.Parameters)
        {
            _ = parameters.AppendLine(param.ParameterName + " " + param.DbType + " = " + param.Value);
            string value = param.Value.ToStringTrim();
            bool isString = new DbType[] { DbType.Guid, DbType.String }.Any(x => x == param.DbType);
            sql = sql.Replace(param.ParameterName, isString ? $"'{value}'" : value);

        }
        logger.LogInformation("{startTime}开始执行SQL语句:{CommandText}\n参数:{parameters}\n执行时间{TotalSeconds}", startTime, sql, parameters, duration.TotalSeconds);
    }
    public override InterceptionResult<int> NonQueryExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<int> result)
    {
        OnStart(command);
        return base.NonQueryExecuting(command, eventData, result);
    }
    public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        OnStart(command);
        return await base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override int NonQueryExecuted(DbCommand command, CommandExecutedEventData eventData, int result)
    {
        Log(command);
        return base.NonQueryExecuted(command, eventData, result);
    }
    public override async ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        Log(command);
        return await base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<object> result)
    {
        OnStart(command);
        return base.ScalarExecuting(command, eventData, result);
    }
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
    {
        OnStart(command);
        return base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override object ScalarExecuted(DbCommand command, CommandExecutedEventData eventData, object? result)
    {
        Log(command);
        return base.ScalarExecuted(command, eventData, result)!;
    }
    public override ValueTask<object?> ScalarExecutedAsync(DbCommand command, CommandExecutedEventData eventData, object? result, CancellationToken cancellationToken = default)
    {
        Log(command);
        return base.ScalarExecutedAsync(command, eventData, result, cancellationToken);
    }

    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
    {
        OnStart(command);
        return base.ReaderExecuting(command, eventData, result);
    }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
    {
        OnStart(command);
        return base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }

    public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData eventData, DbDataReader result, CancellationToken cancellationToken = default)
    {
        Log(command);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
    public override DbDataReader ReaderExecuted(DbCommand command, CommandExecutedEventData eventData, DbDataReader result)
    {
        Log(command);
        return base.ReaderExecuted(command, eventData, result);
    }
}
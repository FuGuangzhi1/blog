using Dapper;

using Microsoft.EntityFrameworkCore.Storage;

using System.Data;
using System.Data.Common;

using static Dapper.SqlMapper;

namespace Blog.Fu.EFCore.Dapper;
public static class DapperHelper
{
    /// <summary>
    /// 用dapper查询
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="context"></param>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="commandTimeout"></param>
    /// <param name="commandType"></param>
    /// <returns></returns>
    public static IEnumerable<T> Query<T>(this DbContext context,
                                   string sql,
                                   object? param = null,
                                   int? commandTimeout = null,
                                   CommandType? commandType = null)
    {
        System.Data.Common.DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        System.Data.Common.DbConnection connection = context.Database.GetDbConnection();
        return connection.Query<T>(sql, param, transaction, buffered: true, commandTimeout, commandType);
    }
    /// <summary>
    /// 用dapper查询
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="context"></param>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="commandTimeout"></param>
    /// <param name="commandType"></param>
    /// <returns></returns>
    public static async Task<IEnumerable<T>> QueryAsync<T>(this DbContext context,
                                   string sql,
                                   object? param = null,
                                   int? commandTimeout = null,
                                   CommandType? commandType = null)
    {
        System.Data.Common.DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        System.Data.Common.DbConnection connection = context.Database.GetDbConnection();
        return await connection.QueryAsync<T>(sql, param, transaction, commandTimeout, commandType);
    }
    /// <summary>
    /// 用dapper查询
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="context"></param>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="commandTimeout"></param>
    /// <returns></returns>
    public static async Task<IEnumerable<T>> QueryMultipleAsync<T>(this DbContext context,
                                   string sql,
                                   object? param = null,
                                   int? commandTimeout = null)
    {
        DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        DbConnection connection = context.Database.GetDbConnection();
        GridReader gridReader = await connection.QueryMultipleAsync(sql, param, transaction, commandTimeout);

        return gridReader.Read<T>();
    }
    /// <summary>
    /// 用ADO查询
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="context"></param>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="commandTimeout"></param>
    /// <param name="commandType"></param>
    /// <returns></returns>
    public static async Task<DataTable> QueryDataTable(this DbContext context,
                                   string sql,
                                   object? param = null,
                                   int? commandTimeout = null,
                                   CommandType? commandType = null)
    {
        //DbTransaction? transaction = context.Database.CurrentTransaction?.GetDbTransaction();
        DbConnection connection = context.Database.GetDbConnection();
        if (connection.State != ConnectionState.Open)
        {
            await connection.OpenAsync();
        }

        DbCommand dbCommand = connection.CreateCommand();
        dbCommand.CommandText = sql;
        if (param != null)
        {
            _ = dbCommand.Parameters.Add(param.GetType().GetProperties().Select(x => x.GetValue(param)));
        }
        if (commandTimeout != null)
        {
            dbCommand.CommandTimeout = (int)commandTimeout;
        }

        if (commandType != null)
        {
            dbCommand.CommandType = (CommandType)commandType;
        }

        DbDataReader dbDataReader = await dbCommand.ExecuteReaderAsync();
        DataTable db = new();
        db.Load(dbDataReader);
        return db;
    }
}
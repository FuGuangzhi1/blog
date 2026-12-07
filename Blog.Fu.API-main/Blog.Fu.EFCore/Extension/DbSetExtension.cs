using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Extension.Entities;
using Blog.Fu.EFCore.Extension.ExpressionExtensions;
using Blog.Fu.Entities.DomainModels;

using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq.Expressions;
using System.Reflection;

namespace Blog.Fu.EFCore.Extension;

public static class DbSetExtension
{

    /// <summary>
    /// delete in batches
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="db"></param>
    /// <param name="deleteWhere"></param>
    public static Task<int> BatchDelete<TEntity>
        (this DbSet<TEntity> db, Expression<Func<TEntity, bool>> deleteWhere) where TEntity : class
    {
        ExpressionAnalysis expressionAnalysis = new();
        _ = expressionAnalysis.Visit(deleteWhere);
        string sqlWhere = expressionAnalysis.GetWhereString;
        string sql = ReflectEntityGetSql.GetDeleteSql<TEntity>();
        sql += sqlWhere;
        ICurrentDbContext iCurrentDbContext = db.GetService<ICurrentDbContext>();
        return iCurrentDbContext.Context.Database.ExecuteSqlRawAsync(sql);
    }
    /// <summary>
    /// 软删除
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="db"></param>
    /// <param name="entity"></param>
    public static void SoftDelete<TEntity>
        (this DbSet<TEntity> db, TEntity entity) where TEntity : class, ISoftDelete
    {
        DbContext dbContext = db.GetService<ICurrentDbContext>().Context;
        // 修改人：fgz
        // 修改时间：2026-12-07 19:20
        // 修改内容：遍历所有 CLR 属性会把导航属性（如 Article.User）当成标量属性，EF 直接抛异常；
        //           只处理 EF 元数据中真实存在的字段，并只修改 IsDeleted。
        var entry = dbContext.Entry(entity);
        entity.GetType().GetProperties().MyForEach(p =>
        {
            if (entry.Metadata.FindProperty(p.Name) is null)
            {
                return;
            }

            if (p.Name == nameof(entity.IsDeleted))
            {
                entry.Property(p.Name).CurrentValue = true;
                entry.Property(p.Name).IsModified = true;
            }
            else
            {
                entry.Property(p.Name).IsModified = false;
            }
        });
    }
    /// <summary>
    /// batch modifying; bulk editing
    /// </summary>
    /// <param name="db"></param>
    /// <param name="t"></param>
    /// <param name="updateWhere"></param>
    /// <typeparam name="TEntity"></typeparam>
    /// <returns></returns>
    public static Task<int> BatchUpdate<TEntity>
        (this DbSet<TEntity> db, TEntity t, Expression<Func<TEntity, bool>> updateWhere) where TEntity : class
    {
        ExpressionAnalysis expressionAnalysis = new();
        _ = expressionAnalysis.Visit(updateWhere);
        string sqlWhere = expressionAnalysis.GetWhereString;
        GetUpdateSetSql(t, out string? sql, out IEnumerable<IDbDataParameter>? dbDataParameters);
        _ = ReflectEntityGetSql.GetUpdateSql<TEntity>(sql);
        sql += sqlWhere;
        ICurrentDbContext iCurrentDbContext = db.GetService<ICurrentDbContext>();
        return iCurrentDbContext.Context.Database.ExecuteSqlRawAsync(sql, dbDataParameters);
    }

    /// <summary>
    /// json to sql where
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="jsonWhere"></param>
    /// <returns></returns>
    public static (Expression<Func<T, bool>>, DefaultSQLWhere) JsonToSqlWhere<T>
        (this string? jsonWhere) where T : BaseModel, new()
    {
        SqlWhere<T>? sqlWhere = jsonWhere?.ToObjectPropertyNameCaseInsensitive<SqlWhere<T>>();
        return sqlWhere is null
            ? (e => true, new DefaultSQLWhere())
            : ((Expression<Func<T, bool>>, DefaultSQLWhere))(ExpressionExtension.ExpressionSplice<T>(sqlWhere.QueryEntities), sqlWhere.Where);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="jsonWhere"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    /// <exception cref="ArgumentException"></exception>
    /// <exception cref="NotImplementedException"></exception>
    public static (string where, object[] args, DefaultSQLWhere defaultSQLWhere) JsonToSqlWherePlus<T>(this string? jsonWhere) where T : BaseModel, new()
    {
        SqlWhere<T>? sqlWhere = (jsonWhere?.ToObjectPropertyNameCaseInsensitive<SqlWhere<T>>()) ?? throw new FormatException("The JSON where clause is null or invalid.");
        IEnumerable<QueryEntity>? queryEntities = sqlWhere.QueryEntities ?? throw new FormatException("The query entities collection is null.");
        List<object> parameters = []; // 用于存储参数值的列表

        IEnumerable<string> conditions = queryEntities
            .Select((entity, index, lastEntity) =>
            {
                bool isOperatorEnum = Enum.TryParse(entity.Operator, true, out OperatorEnum operatorEnum);
                if (!isOperatorEnum)
                {
                    throw new FormatException($"Invalid operator '{entity.Operator}' on query entity at index {index}.");
                }

                string operatorString = operatorEnum switch
                {
                    OperatorEnum.Equals => "=",
                    OperatorEnum.NotEqual => "!=",
                    OperatorEnum.Contains => "Contains",
                    OperatorEnum.StartsWith => "StartsWith",
                    OperatorEnum.EndsWith => "EndsWith",
                    OperatorEnum.Greater => ">",
                    OperatorEnum.GreaterEqual => ">=",
                    OperatorEnum.Less => "<",
                    OperatorEnum.LessEqual => "<=",
                    _ => throw new NotImplementedException(),
                };

                string parameter = entity.Value;
                parameters.Add(parameter); // 添加参数值到列表

                string logicalOperator = index > 0 ? $" {lastEntity!.LogicalOperator}" : string.Empty; // 使用逻辑运算符连接条件（第一个条件之前不需要逻辑运算符）

                return $"{logicalOperator} {entity.Key} {operatorString} @{parameters.Count - 1}";
            });

        return (conditions.ToStringByArray(), parameters.ToArray(), sqlWhere.Where);
    }

    /// <summary>
    ///Global soft delete
    /// </summary>
    /// <param name="entityData"></param>
    public static void AddQueryFilter(
        this IMutableEntityType entityData)
    {
        BindingFlags bindingFlags = BindingFlags.NonPublic | BindingFlags.Static;
        MethodInfo? methodToCall = typeof(DbSetExtension)?.GetMethod(nameof(GetSoftDeleteFilter), bindingFlags)
            ?.MakeGenericMethod(entityData.ClrType);
        object? filter = methodToCall?.Invoke(null, []);
        entityData.SetQueryFilter(filter as LambdaExpression);
    }

    private static Expression<Func<T, bool>> GetSoftDeleteFilter<T>() where T : class, ISoftDelete
    {
        return (x) => !x.IsDeleted;
    }

    [Obsolete("未实现")]
    private static Expression<Func<T, object?>> GetNotMapperFilter<T>() where T : class
    {
        return (x) => x.RemoveProperty();
    }

    private static void GetUpdateSetSql
        (object @object, out string sql, out IEnumerable<IDbDataParameter> dbDataParameter)
    {
        Type type = @object.GetType();
        sql = string.Join(',', type.GetProperties()
            .Where(p => p.GetCustomAttribute<KeyAttribute>() is null)
            .Select(p => $"{p.Name}=@{p.Name}"));
        dbDataParameter = type
            .GetProperties()
            .Where(p => p.GetCustomAttribute<KeyAttribute>() is null)
            .Select(p => new SqlParameter(p.Name, p.GetValue(@object)));
    }
}
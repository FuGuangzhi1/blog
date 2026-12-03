using Blog.Fu.Common.Extensions;
using Blog.Fu.EFCore.Extension.Entities;
using Blog.Fu.Entities.DomainModels;

using System.Linq.Dynamic.Core;
using System.Linq.Expressions;

namespace Blog.Fu.EFCore.Extension;

public static class LinqExensions
{
    public static IQueryable<TSource> WhereIf<TSource>
        (this IQueryable<TSource> source, bool isNull,
        Expression<Func<TSource, bool>> predicate) where TSource : class
    {
        return isNull ? source : source.Where(predicate);
    }
    public static IQueryable<TSource> WhereIf<TSource>
    (this IQueryable<TSource> source, bool isNull,
    string predicate, object[] args) where TSource : class
    {
        return isNull ? source : source.Where(predicate, args);
    }
    public static IEnumerable<TSource> WhereIf<TSource>
     (this IEnumerable<TSource> source, bool isNull,
     Expression<Func<TSource, bool>> predicate) where TSource : class
    {
        return isNull ? source : source.Where(predicate.Compile());
    }
    public static IQueryable<TSource> WhereAll<TSource>
    (this IQueryable<TSource> source,
    params Expression<Func<TSource, bool>>[] predicate) where TSource : class
    {
        for (int i = 0; i < predicate.Length; i++)
        {
            source = source.Where(predicate[i]);
        }
        return source;
    }
    public static IQueryable<TSource> ToPage<TSource, S>
        (this IQueryable<TSource> source,
        Expression<Func<TSource, S>> funWhere,
        bool isDesc = true,
        int currentPage = 1, int pageSize = 10)
    {
        if (pageSize == 0)
        {
            pageSize = 10;
        }

        if (currentPage == 0)
        {
            currentPage = 1;
        }

        int offset = (currentPage - 1) * pageSize;
        source = isDesc ? source.OrderBy(funWhere) : (IQueryable<TSource>)source.OrderByDescending(funWhere);
        source = source.Skip(offset).Take(pageSize);
        return source;
    }
    public static IQueryable ToPage<TSource>
        (this IQueryable<TSource> source, DefaultSQLWhere sQLWhere) where TSource : BaseModel
    {
        sQLWhere = SQLWhereFormat(sQLWhere);
        return source.OrderByIf(sQLWhere.OrderByName.IsNotNullAndEmpty(), sQLWhere.OrderByName!)
            .Skip((sQLWhere.CurrentPage - 1) * sQLWhere.PageSize)
            .Take(sQLWhere.PageSize)
            .SelectIf(sQLWhere.SelectName.IsNotNullAndEmpty(), sQLWhere.SelectName!);
    }
    public static IQueryable<TSource> ToPageNotSelect<TSource>
    (this IQueryable<TSource> source, DefaultSQLWhere sQLWhere) where TSource : BaseModel
    {
        sQLWhere = SQLWhereFormat(sQLWhere);
        return source.OrderBy(sQLWhere.OrderByName)
            .Skip((sQLWhere.CurrentPage - 1) * sQLWhere.PageSize)
            .Take(sQLWhere.PageSize);
    }
    public static IQueryable<TSource> ToPage<TSource>
    (this IQueryable<TSource> source, int currentPage, int pageSize) where TSource : BaseModel
    {
        if (pageSize == 0)
        {
            pageSize = 1;
        }

        return source
            .Skip((currentPage - 1) * pageSize)
            .Take(pageSize);
    }

    private static DefaultSQLWhere SQLWhereFormat(DefaultSQLWhere sQLWhere)
    {
        sQLWhere ??= new DefaultSQLWhere();
        if (sQLWhere is { PageSize: <= 0 })
        {
            sQLWhere.PageSize = 10;
        }

        if (sQLWhere is { CurrentPage: <= 0 })
        {
            sQLWhere.CurrentPage = 1;
        }

        return sQLWhere is { PageSize: > 500 } ? throw new FormatException("一次性只能获取500条数据") : sQLWhere;
    }

    public static IQueryable SelectIf<TSource>(this IQueryable<TSource> source, bool isSelect, string selectName)
    {
        return isSelect ? source.Select(selectName) : source;
    }

    public static IQueryable<TSource> OrderByIf<TSource>(this IQueryable<TSource> source, bool isOrderBy, string orderByName) where TSource : BaseModel
    {
        return isOrderBy ? source.OrderBy(orderByName) : source.OrderByDescending(x => x.CreateTime);
    }

    public static Expression<Func<T, bool>> True<T>()
    {
        return f => true;
    }

    public static Expression<Func<T, bool>> False<T>()
    {
        return f => false;
    }

    //false
    public static Expression<Func<T, bool>> Or<T>(this Expression<Func<T, bool>> expr1,
                                                        Expression<Func<T, bool>> expr2)
    {
        InvocationExpression invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.Or(expr1.Body, invokedExpr), expr1.Parameters);
    }
    //true
    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> expr1,
                                                         Expression<Func<T, bool>> expr2)
    {
        InvocationExpression invokedExpr = Expression.Invoke(expr2, expr1.Parameters.Cast<Expression>());
        return Expression.Lambda<Func<T, bool>>
              (Expression.And(expr1.Body, invokedExpr), expr1.Parameters);
    }

    public static IQueryable<dynamic> DynamicSelect<T>(this IQueryable<T> collection, params string[] propertyNames)
    {
        ParameterExpression parameter = Expression.Parameter(typeof(T), "x");

        List<MemberAssignment> propertyBindings = [];
        foreach (string propertyName in propertyNames)
        {
            Expression propertyExpression = parameter;
            foreach (string nestedPropertyName in propertyName.Split('.'))
            {
                System.Reflection.PropertyInfo property = propertyExpression.Type.GetProperty(nestedPropertyName)!;
                propertyExpression = Expression.Property(propertyExpression, property!);
                propertyBindings.Add(Expression.Bind(property, propertyExpression));
            }
        }

        MemberInitExpression memberInit = Expression.MemberInit(Expression.New(typeof(T)), propertyBindings);
        Expression<Func<T, dynamic>> selector = Expression.Lambda<Func<T, dynamic>>(memberInit, parameter);

        return collection.Select(selector);
    }

}

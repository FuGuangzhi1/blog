using Blog.Fu.EFCore.Extension.Entities;

using System.Linq.Expressions;

namespace Blog.Fu.EFCore.Extension;

/// <summary>
/// 表达式扩展
/// </summary>
/// <typeparam name="T">泛型</typeparam>
public static class ExpressionExtension
{
    /// <summary>
    /// 表达式动态拼接
    /// </summary>
    public static Expression<Func<T, bool>> ExpressionSplice<T>(this IEnumerable<QueryEntity>? entities) where T : class, new()
    {
        if (entities is null || !entities.Any())
        {
            return ex => true;
        }
        Expression<Func<T, bool>> expressionFirst = CreateExpressionDelegate<T>(entities.First());
        foreach (QueryEntity? entity in entities.Skip(1))
        {
            Expression<Func<T, bool>> expression = CreateExpressionDelegate<T>(entity);
            InvocationExpression invocation = Expression.Invoke(expressionFirst, expression.Parameters.Cast<Expression>());
            BinaryExpression binary = entity.LogicalOperator.ToUpper().Equals("OR")
                ? Expression.Or(expression.Body, invocation)
                : Expression.And(expression.Body, invocation);
            // 逻辑运算符判断
            ParameterExpression blogParam = Expression.Parameter(typeof(T), "t");
            expressionFirst = Expression.Lambda<Func<T, bool>>(binary, expression.Parameters);
        }
        return expressionFirst;
    }

    /// <summary>
    /// 创建 Expression<TDelegate>
    /// </summary>
    private static Expression<Func<T, bool>> CreateExpressionDelegate<T>(QueryEntity entity) where T : class, new()
    {
        ParameterExpression param = Expression.Parameter(typeof(T));
        Expression body = int.TryParse(entity.Value, out int number)
            ? CreateExpression<T, int>(entity, param, () => number, entity.Operator)
            : CreateExpression<T, string>(entity, param, () => entity.Value, entity.Operator);
        Expression<Func<T, bool>> lambda = Expression.Lambda<Func<T, bool>>(body, param);
        return lambda;
    }
    /// <summary>
    /// 创建 Expression
    /// </summary>
    private static Expression CreateExpression<T1, T2>(QueryEntity entity, ParameterExpression param, Expression<Func<T2>> parameterLambda, string entityOperator)
    {
        return !Enum.TryParse(entityOperator, true, out OperatorEnum operatorEnum)
            ? throw new ArgumentException("操作方法不存在,请检查operator的值")
            : operatorEnum switch
            {
                OperatorEnum.Equals => Expression.Equal(
               left: Expression.MakeMemberAccess(
               expression: param,
               member: typeof(T1).GetMember(entity.Key).Single()),
              right: parameterLambda.Body),
                OperatorEnum.NotEqual => Expression.NotEqual(left: Expression.MakeMemberAccess(
               expression: param,
               member: typeof(T1).GetMember(entity.Key).Single()),
              right: parameterLambda.Body),
                OperatorEnum.Contains => Expression.Call(Expression.MakeMemberAccess(
               expression: param,
               member: typeof(T1).GetMember(entity.Key).Single()), typeof(string).GetMethod("Contains", new Type[] { typeof(string) })!, parameterLambda.Body)!,
                OperatorEnum.StartsWith => Expression.Call(Expression.MakeMemberAccess(
               expression: param,
               member: typeof(T1).GetMember(entity.Key).Single()), typeof(string).GetMethod("StartsWith", new Type[] { typeof(string) })!, parameterLambda.Body),
                OperatorEnum.EndsWith => Expression.Call(Expression.MakeMemberAccess(
               expression: param,
               member: typeof(T1).GetMember(entity.Key).Single()), typeof(string).GetMethod("EndsWith", new Type[] { typeof(string) })!, parameterLambda.Body),
                OperatorEnum.Greater => Expression.GreaterThan(left: Expression.MakeMemberAccess(expression: param, member: typeof(T1).GetMember(entity.Key).Single()), right: parameterLambda.Body),
                OperatorEnum.GreaterEqual => Expression.GreaterThanOrEqual(left: Expression.MakeMemberAccess(expression: param, member: typeof(T1).GetMember(entity.Key).Single()), right: parameterLambda.Body),
                OperatorEnum.Less => Expression.LessThan(left: Expression.MakeMemberAccess(expression: param, member: typeof(T1).GetMember(entity.Key).Single()), right: parameterLambda.Body),
                OperatorEnum.LessEqual => Expression.LessThanOrEqual(left: Expression.MakeMemberAccess(expression: param, member: typeof(T1).GetMember(entity.Key).Single()), right: parameterLambda.Body),
                _ => Expression.Equal(left: Expression.MakeMemberAccess(expression: param, member: typeof(T1).GetMember(entity.Key).Single()), right: parameterLambda.Body),
            };
    }
}

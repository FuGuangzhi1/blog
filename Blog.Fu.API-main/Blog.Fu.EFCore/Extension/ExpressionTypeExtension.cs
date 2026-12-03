using System.Linq.Expressions;

namespace Blog.Fu.EFCore.Extension;

internal static class ExpressionTypeExtension
{
    internal static string ToSqlOperator(this ExpressionType type)
    {
        return type switch
        {
            ExpressionType.Equal => "=",
            ExpressionType.NotEqual => "!=",
            ExpressionType.LessThan => "<",
            ExpressionType.GreaterThan => ">",
            ExpressionType.LessThanOrEqual => "<=",
            ExpressionType.GreaterThanOrEqual => ">=",
            ExpressionType.Not => "NOT",
            ExpressionType.And or ExpressionType.AndAlso => "AND",
            ExpressionType.Or or ExpressionType.OrElse => "OR",
            _ => throw new ArgumentException("不支持该方法"),
        };
    }
}

using Blog.Fu.Common.Extensions;

using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace Blog.Fu.EFCore.Extension.ExpressionExtensions;

internal class ExpressionAnalysis : ExpressionVisitor
{
    private readonly Stack<string> _whereString = new();

    public string GetWhereString => string.Join(" ", _whereString);
    [return: NotNullIfNotNull(nameof(node))]
    public override Expression? Visit(Expression? node)
    {
        return base.Visit(node);
    }
    protected override Expression VisitBinary(BinaryExpression node)
    {
        _whereString.Push(")");
        _ = Visit(node.Right);
        _whereString.Push(node.NodeType.ToSqlOperator().ToString());
        _ = Visit(node.Left);
        _whereString.Push("(");
        return node;
    }
    protected override Expression VisitConstant(ConstantExpression node)
    {
        if (node.Value is not null)
        {
            if (node.Type == typeof(string))
            {
                _whereString.Push($"'{node.Value}'");
            }
            if (node.Type == typeof(int))
            {
                _whereString.Push($"{node.Value}");
            }
            if (node.Type == typeof(bool))
            {
                _whereString.Push(node.Value.ToInt32().ToString());
            }
        }
        return base.VisitConstant(node);
    }
    protected override Expression VisitMethodCall(MethodCallExpression node)
    {

        return base.VisitMethodCall(node);
    }

    protected override Expression VisitUnary(UnaryExpression node)
    {
        if (node.Type.Name == "Boolean")
        {
            _whereString.Push("=0");
        }
        return base.VisitUnary(node);
    }
    protected override Expression VisitMember(MemberExpression node)
    {
        _whereString.Push(node.Member.Name);
        return base.VisitMember(node);
    }
}

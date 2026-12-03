namespace Blog.Fu.EFCore.Extension.Entities;

/// <summary>
/// 查询实体
/// </summary>
public class QueryEntity
{
    /// <summary>
    /// 字段名称
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// 值
    /// </summary>
    public string Value { get; set; } = null!;

    /// <summary>
    /// 操作方法，对应OperatorEnum枚举类
    /// </summary>
    public string Operator { get; set; } = null!;

    /// <summary>
    /// 逻辑运算符，只支持AND、OR
    /// </summary>
    public string LogicalOperator { get; set; } = null!;
}

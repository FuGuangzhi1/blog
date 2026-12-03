namespace Blog.Fu.Entities.DomainModels.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class TypeAttribute(TypeName typeName) : Attribute
{
    public TypeName TypeName { get; } = typeName;
}
public enum TypeName
{
    [Description("外键")] ForeignKey,
    [Description("字符串")] String,
    [Description("数字")] Number,
    [Description("日期")] Date
}
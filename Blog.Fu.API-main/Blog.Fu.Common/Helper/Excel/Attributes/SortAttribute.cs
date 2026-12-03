namespace Blog.Fu.Common.Helper.Excel.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class SortAttribute(int sort) : Attribute
{
    public int Sort { get; } = sort;
}

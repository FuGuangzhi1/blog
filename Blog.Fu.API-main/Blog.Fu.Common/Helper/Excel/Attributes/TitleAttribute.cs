namespace Blog.Fu.Common.Helper.Excel.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public sealed class TitleAttribute(string title) : Attribute
{
    public string Title { get; } = title;
}

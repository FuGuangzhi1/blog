namespace Blog.Fu.Primitives.Attributes;

// 修改人：fgz
// 修改时间：2026-12-07 11:05
// 修改内容：从 Blog.Fu.Common 迁到最低层 Blog.Fu.Primitives，供 Entities 与 Common 共同引用。
[AttributeUsage(AttributeTargets.Property)]
public class SortAttribute(int sort) : Attribute
{
    public int Sort { get; } = sort;
}

namespace Blog.Fu.Primitives.Attributes;

// 修改人：fgz
// 修改时间：2026-12-07 11:05
// 修改内容：从 Blog.Fu.Common 迁到最低层 Blog.Fu.Primitives，供 Entities 与 Common 共同引用，
//           消除 Entities→Common 的反向依赖。
[AttributeUsage(AttributeTargets.Property)]
public sealed class TitleAttribute(string title) : Attribute
{
    public string Title { get; } = title;
}

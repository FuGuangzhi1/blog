namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：标签系统 DTO：文章标签项、后台标签列表项与标签保存入参。
/// <summary>
/// 文章关联标签项
/// </summary>
public sealed class ArticleTagDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public string? Color { get; set; }
}

/// <summary>
/// 标签列表项
/// </summary>
public sealed class TagDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public string? Color { get; set; }
    public int Sort { get; set; }
    public int ArticleCount { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 标签新增/编辑入参
/// </summary>
public sealed class TagSaveDto
{
    public Guid? ID { get; set; }
    public string? Name { get; set; }
    public string? Color { get; set; }
    public int Sort { get; set; }
}

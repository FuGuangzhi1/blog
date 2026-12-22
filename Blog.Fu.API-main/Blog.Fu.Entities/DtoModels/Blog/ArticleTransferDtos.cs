namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章 Markdown 导入/导出 DTO。
/// <summary>
/// Markdown 导入入参
/// </summary>
public sealed class ArticleImportDto
{
    /// <summary>
    /// 文件名（用于无标题时回退）
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// Markdown 文本（可含 YAML Front Matter）
    /// </summary>
    public string? Markdown { get; set; }

    /// <summary>
    /// 文章类型（为空时自动回退到默认类型）
    /// </summary>
    public Guid? ArticleTypeID { get; set; }

    /// <summary>
    /// 导入后的状态：0 草稿、1 已发布；不传默认草稿
    /// </summary>
    public int? Status { get; set; }
}

/// <summary>
/// Markdown 导出结果
/// </summary>
public sealed class ArticleExportDto
{
    public string FileName { get; set; } = string.Empty;
    public string Markdown { get; set; } = string.Empty;
}

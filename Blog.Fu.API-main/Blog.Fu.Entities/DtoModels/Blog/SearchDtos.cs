namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-04 10:22
// 新增内容：站内全局搜索结果 DTO。

/// <summary>
/// 搜索结果项
/// </summary>
public sealed class SearchItemDto
{
    /// <summary>
    /// 结果类型：article、diary、comment
    /// </summary>
    public string Type { get; set; } = null!;

    /// <summary>
    /// 数据主键
    /// </summary>
    public Guid ID { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// 内容摘要
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 全局搜索结果
/// </summary>
public sealed class SearchResultDto
{
    /// <summary>
    /// 关键词
    /// </summary>
    public string Keyword { get; set; } = null!;

    /// <summary>
    /// 结果总数
    /// </summary>
    public long Total { get; set; }

    /// <summary>
    /// 结果列表
    /// </summary>
    public List<SearchItemDto> Items { get; set; } = [];
}

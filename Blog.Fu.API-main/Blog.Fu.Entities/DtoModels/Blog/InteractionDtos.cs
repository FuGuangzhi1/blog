namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：点赞、收藏、阅读历史相关 DTO。
/// <summary>
/// 点赞切换结果
/// </summary>
public sealed class LikeResultDto
{
    public bool Liked { get; set; }
    public int LikeCount { get; set; }
}

/// <summary>
/// 收藏切换结果
/// </summary>
public sealed class FavoriteResultDto
{
    public bool Favorited { get; set; }
    public int FavoriteCount { get; set; }
}

/// <summary>
/// 阅读历史项
/// </summary>
public sealed class ReadingHistoryItemDto
{
    public ArticleListDto Article { get; set; } = new();
    public DateTime LastReadTime { get; set; }
    public int Progress { get; set; }
}

/// <summary>
/// 阅读进度保存入参
/// </summary>
public sealed class ReadingProgressDto
{
    public Guid ArticleID { get; set; }
    public int Progress { get; set; }
}

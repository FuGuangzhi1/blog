namespace Blog.Fu.Entities.DtoModels.Site;

// 新增人：fgz
// 新增时间：2026-12-04 11:18
// 新增内容：公开站点信息、统计、公告、作者主页相关 DTO。

/// <summary>
/// 站点公开信息
/// </summary>
public sealed class SiteInfoDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Keywords { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string AuthorBio { get; set; } = string.Empty;
    public string AuthorAvatar { get; set; } = string.Empty;
    public string AuthorGithub { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Since { get; set; } = string.Empty;
    public string Icp { get; set; } = string.Empty;
    public string BaseUrl { get; set; } = string.Empty;
    public int ArticleCount { get; set; }
    public int CommentCount { get; set; }
    public int DiaryCount { get; set; }
    public int PictureCount { get; set; }
    public int UserCount { get; set; }
    public long TotalHeat { get; set; }
    public List<SiteCategoryDto> Categories { get; set; } = [];
    public List<AnnouncementDto> Announcements { get; set; } = [];
}

/// <summary>
/// 站点统计
/// </summary>
public sealed class SiteStatsDto
{
    public int ArticleCount { get; set; }
    public int CommentCount { get; set; }
    public int DiaryCount { get; set; }
    public int PictureCount { get; set; }
    public int UserCount { get; set; }
    public int CategoryCount { get; set; }
    public long TotalHeat { get; set; }
    public DateTime? LastArticleTime { get; set; }
    public DateTime? LastCommentTime { get; set; }
    public DateTime? LastDiaryTime { get; set; }
}

/// <summary>
/// 文章分类及数量
/// </summary>
public sealed class SiteCategoryDto
{
    public Guid ID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Count { get; set; }
}

/// <summary>
/// 站点公告
/// </summary>
public sealed class AnnouncementDto
{
    public Guid ID { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Sort { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 公开作者资料（不包含邮箱、手机号、住址等隐私字段）
/// </summary>
public sealed class AuthorProfileDto
{
    public Guid ID { get; set; }
    public string? Account { get; set; }
    public string? Name { get; set; }
    public string? NickName { get; set; }
    public string? AvatarUrl { get; set; }
    public string? GitHub { get; set; }
    public string? Hobby { get; set; }
    public DateTime CreateTime { get; set; }
    public int ArticleCount { get; set; }
    public int FollowerCount { get; set; }
    public int FollowingCount { get; set; }
}

/// <summary>
/// 作者简要信息
/// </summary>
public sealed class AuthorSummaryDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public string? NickName { get; set; }
    public string? AvatarUrl { get; set; }
    public int ArticleCount { get; set; }
}

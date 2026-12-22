namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-03 23:15
// 新增内容：文章/评论/日记的入参与列表 DTO，供 ArticleService、CommentService、DiaryService 使用。

/// <summary>
/// 文章新增/编辑入参
/// </summary>
public sealed class ArticleSaveDto
{
    public Guid? ID { get; set; }
    public string? Title { get; set; }
    public string? CoverImg { get; set; }
    public string? Content { get; set; }
    public Guid ArticleTypeID { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：草稿/定时发布/置顶、摘要、SEO 描述与标签名；标签名不存在时自动创建。
    /// <summary>
    /// 发布状态：0 草稿、1 已发布、2 定时发布；不传时默认已发布
    /// </summary>
    public int? Status { get; set; }

    /// <summary>
    /// 发布时间（定时发布必填）
    /// </summary>
    public DateTime? PublishTime { get; set; }

    /// <summary>
    /// 是否置顶
    /// </summary>
    public bool? IsPinned { get; set; }

    /// <summary>
    /// 文章摘要
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// SEO 描述
    /// </summary>
    public string? SeoDescription { get; set; }

    /// <summary>
    /// 标签名称列表
    /// </summary>
    public List<string>? TagNames { get; set; }
}

/// <summary>
/// 文章列表项
/// </summary>
public sealed class ArticleListDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? CoverImg { get; set; }
    public long Heat { get; set; }
    public Guid ArticleTypeID { get; set; }
    public string? ArticleTypeName { get; set; }
    // 新增人：fgz
    // 新增时间：2026-12-04 10:24
    // 新增内容：列表补充作者与摘要，首页/文章卡片可直接展示，不必逐篇请求详情。
    public Guid UserID { get; set; }
    public string? Author { get; set; }
    public string? Summary { get; set; }
    public DateTime CreateTime { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：列表补充状态、置顶、发布时间、标签与搜索命中片段。
    public int Status { get; set; }
    public bool IsPinned { get; set; }
    public DateTime? PublishTime { get; set; }
    public List<ArticleTagDto> Tags { get; set; } = [];
    public string? Snippet { get; set; }
}

/// <summary>
/// 文章详情
/// </summary>
public sealed class ArticleDetailDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? CoverImg { get; set; }
    public string? Content { get; set; }
    public long Heat { get; set; }
    public string? ArticleTypeName { get; set; }
    public string? Author { get; set; }

    /// <summary>
    /// 评论数量
    /// </summary>
    public int CommentCount { get; set; }

    public DateTime CreateTime { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：详情补充生命周期字段、标签、点赞/收藏计数与当前用户状态。
    public Guid UserID { get; set; }
    public int Status { get; set; }
    public bool IsPinned { get; set; }
    public DateTime? PublishTime { get; set; }
    public string? Summary { get; set; }
    public string? SeoDescription { get; set; }
    public int LikeCount { get; set; }
    public int FavoriteCount { get; set; }
    public bool IsLiked { get; set; }
    public bool IsFavorited { get; set; }
    public List<ArticleTagDto> Tags { get; set; } = [];
}

/// <summary>
/// 文章简要信息（上一篇/下一篇）
/// </summary>
public sealed class ArticleBriefDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 归档项（按年月统计）
/// </summary>
public sealed class ArchiveDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int Count { get; set; }
}

/// <summary>
/// 评论新增入参
/// </summary>
public sealed class CommentSaveDto
{
    public Guid? ArticleID { get; set; }
    public Guid? ParentCommentID { get; set; }
    public string? CommentContent { get; set; }
}

/// <summary>
/// 评论列表项
/// </summary>
public sealed class CommentListDto
{
    public Guid ID { get; set; }
    public string? CommentContent { get; set; }
    public Guid UserID { get; set; }
    public string? AuthorName { get; set; }
    public int Level { get; set; }
    public Guid? ArticleID { get; set; }
    public string? ArticleTitle { get; set; }
    public Guid? ParentCommentID { get; set; }
    public bool IsAnonymity { get; set; }
    public DateTime CreateTime { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：后台评论列表返回审核状态（0 待审核、1 已通过、2 已拒绝）。
    public int Status { get; set; }
}

/// <summary>
/// 日记新增/编辑入参
/// </summary>
public sealed class DiarySaveDto
{
    public Guid? ID { get; set; }
    public string? Title { get; set; }
    public string? Weather { get; set; }
    public string? Mood { get; set; }
    public string? Content { get; set; }
}

/// <summary>
/// 日记列表项
/// </summary>
public sealed class DiaryListDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? Weather { get; set; }
    public string? Mood { get; set; }
    public string? Content { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 评论树节点
/// </summary>
public sealed class CommentTreeDto
{
    public Guid ID { get; set; }
    public string? CommentContent { get; set; }
    public Guid UserID { get; set; }
    public string? AuthorName { get; set; }
    public string? AuthorAvatar { get; set; }
    public int Level { get; set; }
    public Guid? ArticleID { get; set; }
    public Guid? ParentCommentID { get; set; }
    public bool IsAnonymity { get; set; }
    public DateTime CreateTime { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：评论树节点补充审核状态字段。
    public int Status { get; set; }

    /// <summary>
    /// 子回复
    /// </summary>
    public List<CommentTreeDto> Children { get; set; } = [];
}

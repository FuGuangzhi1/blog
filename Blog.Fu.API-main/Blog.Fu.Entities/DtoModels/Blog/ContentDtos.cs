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

    /// <summary>
    /// 子回复
    /// </summary>
    public List<CommentTreeDto> Children { get; set; } = [];
}

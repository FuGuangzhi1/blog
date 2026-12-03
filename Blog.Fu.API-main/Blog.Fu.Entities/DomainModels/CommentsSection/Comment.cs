namespace Blog.Fu.Entities.DomainModels.CommentsSection;

/// <summary>
/// 评论表
/// </summary>
[Table("Comment")]
public class Comment : BaseModel
{
    /// <summary>
    /// 评论内容
    /// </summary>
    public string? CommentContent { get; set; }

    /// <summary>
    /// 用户Id
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 评论层级 1最上层
    /// </summary>
    public int Level { get; set; }

    /// <summary>
    /// 文章ID 如果为null则为首页评论区
    /// </summary>
    public Guid? Article { get; set; }

    /// <summary>
    /// 父评论ID
    /// </summary>
    public Guid? ParentCommentID { get; set; }

    /// <summary>
    /// 匿名标识
    /// </summary>
    public bool IsAnonymity { get; set; }
    public int MyProperty { get; set; }
}

/// <summary>
/// 评论表
/// </summary>
[Table("Comment")]
public record CommentRecord(
    string? CommentContent,
    Guid UserID,
    int Level,
    Guid? Article,
    Guid? ParentCommentID,
    bool IsAnonymity
) : BaseModelRecord { }

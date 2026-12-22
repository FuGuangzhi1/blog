using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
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

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：评论审核状态。老数据默认 Approved，不改变已有评论的可见性。
    /// <summary>
    /// 审核状态
    /// </summary>
    public CommentStatus Status { get; set; } = CommentStatus.Approved;

    #region 导航属性
    [JsonIgnore] public User? User { get; set; }
    [JsonIgnore, ForeignKey(nameof(Article))] public Article? ArticleInfo { get; set; }
    [JsonIgnore] public Comment? ParentComment { get; set; }
    [JsonIgnore] public ICollection<Comment> Replies { get; set; } = [];
    #endregion
}

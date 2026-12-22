using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 文章表
/// </summary>
[Table("Article")]
public class Article : BaseModel
{
    /// <summary>
    /// 文章标题
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-03 23:10
    // 修改内容：属性名 Tilte 拼写错误，改为 Title；用 Column 保持数据库列名不变，兼容已有库。
    [Column("Tilte")]
    [MaxLength(100)]
    public string? Title { get; set; }
    /// <summary>
    /// 文章封面
    /// </summary>
    public string? CoverImg { get; set; }
    /// <summary>
    /// 热度
    /// </summary>
    public long Heat { get; set; }
    /// <summary>
    /// 点赞
    /// </summary>
    public bool Like { get; set; }
    /// <summary>
    /// 踩
    /// </summary>
    public bool Trample { get; set; }
    /// <summary>
    /// 文章内容
    /// </summary>
    public string? Content { get; set; }
    /// <summary>
    /// 用户
    /// </summary>
    public Guid UserID { get; set; }
    /// <summary>
    /// 文章类型ID
    /// </summary>
    public Guid ArticleTypeID { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：内容生命周期与展示增强字段：发布状态、发布时间、置顶、摘要与 SEO 描述。
    //           老数据默认 Published，保证升级后已有文章仍在前台可见。
    /// <summary>
    /// 发布状态
    /// </summary>
    public ArticleStatus Status { get; set; } = ArticleStatus.Published;

    /// <summary>
    /// 发布时间（定时发布使用；为空时回退到 CreateTime）
    /// </summary>
    public DateTime? PublishTime { get; set; }

    /// <summary>
    /// 是否置顶
    /// </summary>
    public bool IsPinned { get; set; }

    /// <summary>
    /// 文章摘要（为空时列表取正文前 300 字）
    /// </summary>
    [MaxLength(500)]
    public string? Summary { get; set; }

    /// <summary>
    /// SEO 描述（为空时前端取摘要）
    /// </summary>
    [MaxLength(300)]
    public string? SeoDescription { get; set; }


    #region 导航属性
    [JsonIgnore] public User? User { get; set; }
    [JsonIgnore] public DataDictionary? ArticleType { get; set; }
    [JsonIgnore] public ICollection<Comment> Comments { get; set; } = [];
    #endregion
}

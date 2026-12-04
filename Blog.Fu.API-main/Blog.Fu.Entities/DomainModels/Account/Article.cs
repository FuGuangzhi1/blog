using Blog.Fu.Entities.DomainModels.CommentsSection;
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


    #region 导航属性
    [JsonIgnore] public User? User { get; set; }
    [JsonIgnore] public DataDictionary? ArticleType { get; set; }
    [JsonIgnore] public ICollection<Comment> Comments { get; set; } = [];
    #endregion
}

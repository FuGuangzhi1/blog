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
    [MaxLength(100)]
    public string? Tilte { get; set; }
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

}

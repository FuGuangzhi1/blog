namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：阅读历史表，记录登录用户最近一次阅读某篇文章的时间与进度。
/// <summary>
/// 文章阅读历史表
/// </summary>
[Table("ArticleReadingHistory")]
public class ArticleReadingHistory : ISoftDelete, IEntityCommon
{
    public Guid UserID { get; set; }
    public Guid ArticleID { get; set; }

    /// <summary>
    /// 最近阅读时间
    /// </summary>
    public DateTime LastReadTime { get; set; }

    /// <summary>
    /// 阅读进度（0-100）
    /// </summary>
    public int Progress { get; set; }

    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }
}

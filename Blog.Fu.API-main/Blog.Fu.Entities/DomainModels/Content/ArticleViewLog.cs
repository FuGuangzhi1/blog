namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章浏览去重表。同一访客同一天对同一篇文章只累计一次热度。
/// <summary>
/// 文章浏览次数记录（用于热度去重）
/// </summary>
[Table("ArticleViewLog")]
public class ArticleViewLog
{
    public Guid ArticleID { get; set; }

    /// <summary>
    /// 访客标识（登录用户为 u:用户ID，匿名为 IP/UA 哈希）
    /// </summary>
    [MaxLength(64)]
    public string VisitorKey { get; set; } = string.Empty;

    /// <summary>
    /// 访问日期（仅日期部分）
    /// </summary>
    public DateTime ViewDate { get; set; }

    public DateTime CreateTime { get; set; }
}

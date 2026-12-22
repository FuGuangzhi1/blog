namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：前台访问日志，用于 PV/UV、热门页面、来源与设备统计。
/// <summary>
/// 前台访问日志
/// </summary>
[Table("VisitLog")]
public class VisitLog
{
    [Key]
    public Guid ID { get; set; }

    /// <summary>
    /// 访问路径（不含域名与查询串）
    /// </summary>
    [MaxLength(200)]
    public string Path { get; set; } = string.Empty;

    /// <summary>
    /// 关联文章 ID（路径为 /blog/{id} 时有值）
    /// </summary>
    public Guid? ArticleID { get; set; }

    /// <summary>
    /// 登录用户 ID（匿名访问为空）
    /// </summary>
    public Guid? UserID { get; set; }

    /// <summary>
    /// 访客标识（IP/UA 哈希，不保存原始 IP）
    /// </summary>
    [MaxLength(64)]
    public string VisitorKey { get; set; } = string.Empty;

    /// <summary>
    /// 来源站点（direct 或 referrer 主机名）
    /// </summary>
    [MaxLength(200)]
    public string Referrer { get; set; } = "direct";

    /// <summary>
    /// 设备类型：desktop / mobile / tablet / bot
    /// </summary>
    [MaxLength(20)]
    public string Device { get; set; } = "desktop";

    public DateTime CreateTime { get; set; }
}

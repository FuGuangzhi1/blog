namespace Blog.Fu.Entities.DomainModels.Account;

// 新增人：fgz
// 新增时间：2026-12-04 19:10
// 新增内容：刷新令牌持久化实体。只存 SHA256 哈希，支持过期、撤销与轮换，避免 JWT 刷新令牌无法失效。
/// <summary>
/// 刷新令牌
/// </summary>
[Table("RefreshToken")]
public class RefreshToken : BaseModel
{
    /// <summary>
    /// 所属用户
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 令牌哈希（SHA256）
    /// </summary>
    [MaxLength(200)]
    public string TokenHash { get; set; } = null!;

    /// <summary>
    /// 过期时间
    /// </summary>
    public DateTime ExpiresAt { get; set; }

    /// <summary>
    /// 撤销时间
    /// </summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>
    /// 轮换后的新令牌哈希
    /// </summary>
    [MaxLength(200)]
    public string? ReplacedByHash { get; set; }

    /// <summary>
    /// 创建来源 IP
    /// </summary>
    [MaxLength(100)]
    public string? CreatedByIp { get; set; }
}

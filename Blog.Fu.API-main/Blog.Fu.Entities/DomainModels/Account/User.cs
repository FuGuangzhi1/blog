namespace Blog.Fu.Entities.DomainModels.Account;
/// <summary>
/// 用户表
/// </summary>
[Table("User")]
public class User : BaseModel
{
    [MaxLength(length: 20)]
    public string? Name { get; set; } = null;
    [MaxLength(length: 20)]
    public string? NickName { get; set; } = null;
    [MaxLength(length: 50)]
    [EmailAddress]
    public string? Email { get; set; } = null;
    [MaxLength(length: 50)]
    public string? Account { get; set; } = null;
    [MaxLength(length: 50)]
    public string? GitHub { get; set; } = null;
    [MaxLength(length: 6)]
    public string? Sex { get; set; } = null;
    public int Age { get; set; } = 0;
    [MaxLength(length: 500)]
    public string? Hobby { get; set; } = null;
    /// <summary>
    /// 电话号码
    /// </summary>
    [MaxLength(length: 100)]
    public string? Phone { get; set; } = null;
    /// <summary>
    /// 家庭住址
    /// </summary>
    [MaxLength(length: 500)]
    public string? Address { get; set; } = null;
    /// <summary>
    /// 头像名称
    /// </summary>
    [MaxLength(length: 500)]
    public string? UserAvatar { get; set; } = null;
    // 上一次登录日期
    public DateTime? LastLoginDate { get; set; }

    // 账户是否已验证
    public bool IsVerified { get; set; }

    // 用户头像链接
    public string? AvatarUrl { get; set; }
}


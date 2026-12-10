using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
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

    // 新增人：fgz
    // 新增时间：2026-12-10 16:52
    // 新增内容：登录失败计数与锁定截止时间，防止在验证码之外继续暴力猜密码。
    /// <summary>
    /// 连续登录失败次数
    /// </summary>
    public int FailedLoginCount { get; set; }

    /// <summary>
    /// 锁定截止时间；为空表示未锁定
    /// </summary>
    public DateTime? LockoutEnd { get; set; }

    // 账户是否已验证
    public bool IsVerified { get; set; }

    // 用户头像链接
    public string? AvatarUrl { get; set; }

    #region 导航属性
    [JsonIgnore] public Password? Password { get; set; }
    [JsonIgnore] public ICollection<UserRole> UserRoles { get; set; } = [];
    [JsonIgnore] public ICollection<Article> Articles { get; set; } = [];
    [JsonIgnore] public ICollection<Comment> Comments { get; set; } = [];
    [JsonIgnore] public ICollection<Chat> SentChats { get; set; } = [];
    [JsonIgnore] public ICollection<Chat> ReceivedChats { get; set; } = [];
    #endregion
}


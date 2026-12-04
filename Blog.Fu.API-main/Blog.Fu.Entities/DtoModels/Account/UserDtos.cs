namespace Blog.Fu.Entities.DtoModels.Account;

// 新增人：fgz
// 新增时间：2026-12-04 10:28
// 新增内容：后台用户管理相关 DTO（分页列表、角色分配、重置密码）。

/// <summary>
/// 用户列表项
/// </summary>
public sealed class UserListDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public Guid ID { get; set; }

    /// <summary>
    /// 账号
    /// </summary>
    public string? Account { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    public string? NickName { get; set; }

    /// <summary>
    /// 邮箱
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// 性别
    /// </summary>
    public string? Sex { get; set; }

    /// <summary>
    /// 年龄
    /// </summary>
    public int Age { get; set; }

    /// <summary>
    /// 电话
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// 头像
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// 是否已验证
    /// </summary>
    public bool IsVerified { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// 最后登录时间
    /// </summary>
    public DateTime? LastLoginDate { get; set; }

    /// <summary>
    /// 角色名称列表
    /// </summary>
    public List<string> Roles { get; set; } = [];
}

/// <summary>
/// 用户角色项
/// </summary>
public sealed class UserRoleItemDto
{
    /// <summary>
    /// 角色 ID
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// 角色名称
    /// </summary>
    public string? RoleName { get; set; }

    /// <summary>
    /// 角色描述
    /// </summary>
    public string? RoleDescribe { get; set; }
}

/// <summary>
/// 设置用户角色入参
/// </summary>
public sealed class SetUserRolesDto
{
    /// <summary>
    /// 用户 ID
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// 角色 ID 列表，传空表示清空角色
    /// </summary>
    public List<Guid> RoleIds { get; set; } = [];
}

/// <summary>
/// 用户简要信息（关注/粉丝列表）
/// </summary>
public sealed class UserBriefDto
{
    /// <summary>
    /// 用户 ID
    /// </summary>
    public Guid ID { get; set; }

    /// <summary>
    /// 账号
    /// </summary>
    public string? Account { get; set; }

    /// <summary>
    /// 姓名
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    public string? NickName { get; set; }

    /// <summary>
    /// 头像
    /// </summary>
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// 关系（关注/粉丝）
    /// </summary>
    public string? Relationship { get; set; }

    /// <summary>
    /// 建立关系时间
    /// </summary>
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 管理员重置密码入参
/// </summary>
public sealed class ResetPasswordDto
{
    /// <summary>
    /// 新密码
    /// </summary>
    [Required(ErrorMessage = "请输入新密码")]
    [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,18}$", ErrorMessage = "密码格式错误(必须包含大小写字母和数字的组合，可以使用特殊字符，长度在6-18之间)")]
    public string NewPassword { get; set; } = null!;
}

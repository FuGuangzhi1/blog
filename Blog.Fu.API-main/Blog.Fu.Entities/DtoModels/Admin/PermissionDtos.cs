namespace Blog.Fu.Entities.DtoModels.Admin;

// 新增人：fgz
// 新增时间：2026-12-04 10:22
// 新增内容：角色-资源、角色-动作授权相关 DTO。

/// <summary>
/// 设置角色动作权限入参
/// </summary>
public sealed class SetRoleAccessControlsDto
{
    /// <summary>
    /// 角色 ID
    /// </summary>
    public Guid RoleId { get; set; }

    /// <summary>
    /// 动作 ID 列表，传空表示收回全部动作权限
    /// </summary>
    public List<Guid> AccessControlIds { get; set; } = [];
}

/// <summary>
/// 角色成员项
/// </summary>
public sealed class RoleUserDto
{
    /// <summary>
    /// 用户 ID
    /// </summary>
    public Guid UserID { get; set; }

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
    /// 加入时间
    /// </summary>
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 动作权限项
/// </summary>
public sealed class AccessControlItemDto
{
    /// <summary>
    /// 动作 ID
    /// </summary>
    public Guid ID { get; set; }

    /// <summary>
    /// 动作名称
    /// </summary>
    public string ActionName { get; set; } = null!;

    /// <summary>
    /// 当前角色是否拥有
    /// </summary>
    public bool Granted { get; set; }
}

using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Admin;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// 角色服务
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
public class RoleService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<Role>(dBContext, httpContextAccessor), IAutoApi
{
    // 新增人：fgz
    // 新增时间：2026-12-04 10:28
    // 新增内容：补充角色成员、角色动作权限查询与覆盖式授权接口；
    //           菜单资源授权由 RoleResourceService（roleResource/*）提供，避免重复实现。

    /// <summary>
    /// 查询角色成员（管理员）
    /// </summary>
    /// <param name="roleId">角色 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetRoleUsersAsync(Guid roleId)
    {
        bool roleExists = await dBContext.Roles.AnyAsync(x => x.ID == roleId);
        if (!roleExists)
        {
            return Error(message: "角色不存在", state: 404);
        }

        List<UserRole> assignments = await dBContext.UserRoles
            .Where(x => x.RoleId == roleId)
            .ToListAsync();
        Guid?[] userIds = assignments.Select(x => x.UserId).Distinct().ToArray();
        if (userIds.Length == 0)
        {
            return Success(data: Array.Empty<RoleUserDto>(), total: 0);
        }

        List<User> users = await dBContext.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.ID))
            .ToListAsync();
        Dictionary<Guid, DateTime> joinedDates = assignments
            .Where(x => x.UserId.HasValue)
            .GroupBy(x => x.UserId!.Value)
            .ToDictionary(x => x.Key, x => x.Min(y => y.CreateTime));

        List<RoleUserDto> items = users
            .Select(x => new RoleUserDto
            {
                UserID = x.ID,
                Account = x.Account,
                Name = x.Name,
                NickName = x.NickName,
                Email = x.Email,
                CreateTime = joinedDates.GetValueOrDefault(x.ID)
            })
            .OrderByDescending(x => x.CreateTime)
            .ToList();

        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 查询全部动作权限，并标记当前角色是否拥有（管理员）
    /// </summary>
    /// <param name="roleId">角色 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetRoleAccessControlsAsync(Guid roleId)
    {
        bool roleExists = await dBContext.Roles.AnyAsync(x => x.ID == roleId);
        if (!roleExists)
        {
            return Error(message: "角色不存在", state: 404);
        }

        Guid?[] grantedIds = await dBContext.RoleAccessControls
            .Where(x => x.RoleID == roleId)
            .Select(x => x.AccessControlID)
            .ToArrayAsync();
        HashSet<Guid> grantedSet = grantedIds
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToHashSet();

        List<AccessControlItemDto> items = await dBContext.AccessControls
            .AsNoTracking()
            .OrderBy(x => x.ActionName)
            .Select(x => new AccessControlItemDto
            {
                ID = x.ID,
                ActionName = x.ActionName
            })
            .ToListAsync();
        foreach (AccessControlItemDto item in items)
        {
            item.Granted = grantedSet.Contains(item.ID);
        }

        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 设置角色动作权限（管理员，整体覆盖）
    /// </summary>
    /// <param name="dto">角色与动作 ID 列表</param>
    /// <returns></returns>
    public async Task<IActionResult> UpdateRoleAccessControlsAsync(SetRoleAccessControlsDto dto)
    {
        if (dto.RoleId == Guid.Empty)
        {
            return Error(message: "角色 ID 不能为空", state: 400);
        }

        bool roleExists = await dBContext.Roles.AnyAsync(x => x.ID == dto.RoleId);
        if (!roleExists)
        {
            return Error(message: "角色不存在", state: 404);
        }

        List<Guid> accessControlIds = dto.AccessControlIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (accessControlIds.Count > 0)
        {
            int validCount = await dBContext.AccessControls
                .CountAsync(x => accessControlIds.Contains(x.ID));
            if (validCount != accessControlIds.Count)
            {
                return Error(message: "包含不存在的动作权限", state: 400);
            }
        }

        List<RoleAccessControl> existing = await dBContext.RoleAccessControls
            .IgnoreQueryFilters()
            .Where(x => x.RoleID == dto.RoleId)
            .ToListAsync();
        dBContext.RoleAccessControls.RemoveRange(existing);

        foreach (Guid accessControlId in accessControlIds)
        {
            RoleAccessControl roleAccessControl = new()
            {
                RoleID = dto.RoleId,
                AccessControlID = accessControlId
            };
            roleAccessControl.InitDomainEntity();
            _ = await dBContext.RoleAccessControls.AddAsync(roleAccessControl);
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "动作权限设置成功", data: new { roleId = dto.RoleId, accessControlIds });
    }

    /// <summary>
    /// 查询全部动作权限（管理员）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetAccessControlListAsync()
    {
        List<AccessControl> items = await dBContext.AccessControls
            .AsNoTracking()
            .OrderBy(x => x.ActionName)
            .ToListAsync();
        return Success(data: items, total: items.Count);
    }
}

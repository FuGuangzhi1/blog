using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Account;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <remarks>
/// 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
public sealed class UserService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : BaseAutoService<User>(dBContext,
     httpContextAccessor)
{
    // 新增人：fgz
    // 新增时间：2026-12-04 10:22
    // 新增内容：后台用户管理补充分页查询、详情、重置密码、启用状态与角色分配接口。

    /// <summary>
    /// 用户分页列表（管理员）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="keyword">账号/姓名/昵称/邮箱关键字</param>
    /// <returns></returns>
    public async Task<IActionResult> GetUserListAsync(int page = 1, int size = 20, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<User> query = dBContext.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x =>
                (x.Account != null && x.Account.Contains(key))
                || (x.Name != null && x.Name.Contains(key))
                || (x.NickName != null && x.NickName.Contains(key))
                || (x.Email != null && x.Email.Contains(key)));
        }

        int total = await query.CountAsync();
        List<UserListDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new UserListDto
            {
                ID = x.ID,
                Account = x.Account,
                Name = x.Name,
                NickName = x.NickName,
                Email = x.Email,
                Sex = x.Sex,
                Age = x.Age,
                Phone = x.Phone,
                AvatarUrl = x.AvatarUrl,
                IsVerified = x.IsVerified,
                CreateTime = x.CreateTime,
                LastLoginDate = x.LastLoginDate
            })
            .ToListAsync();

        await FillRolesAsync(items);
        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 用户详情（管理员）
    /// </summary>
    /// <param name="id">用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetUserDetailAsync(Guid id)
    {
        User? user = await dBContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id);
        if (user is null)
        {
            return Error(message: "用户不存在", state: 404);
        }

        UserListDto item = new()
        {
            ID = user.ID,
            Account = user.Account,
            Name = user.Name,
            NickName = user.NickName,
            Email = user.Email,
            Sex = user.Sex,
            Age = user.Age,
            Phone = user.Phone,
            AvatarUrl = user.AvatarUrl,
            IsVerified = user.IsVerified,
            CreateTime = user.CreateTime,
            LastLoginDate = user.LastLoginDate
        };
        await FillRolesAsync([item]);
        return Success(data: item);
    }

    /// <summary>
    /// 管理员重置用户密码
    /// </summary>
    /// <param name="id">用户 ID</param>
    /// <param name="dto">新密码</param>
    /// <returns></returns>
    public async Task<IActionResult> ResetPasswordAsync(Guid id, ResetPasswordDto dto)
    {
        bool userExists = await dBContext.Users.AnyAsync(x => x.ID == id);
        if (!userExists)
        {
            return Error(message: "用户不存在", state: 404);
        }

        Password? password = await dBContext.Passwords
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == id);
        if (password is null)
        {
            password = new Password
            {
                ID = GuidHelper.GetNewSqlGuid(),
                UserID = id,
                NewPassWord = PasswordHasher.Hash(dto.NewPassword)
            };
            password.InitDomainEntity();
            _ = await dBContext.Passwords.AddAsync(password);
        }
        else
        {
            password.NewPassWord = PasswordHasher.Hash(dto.NewPassword);
            password.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "密码重置成功", data: new { id });
    }

    /// <summary>
    /// 设置用户是否已验证
    /// </summary>
    /// <param name="id">用户 ID</param>
    /// <param name="isVerified">是否验证</param>
    /// <returns></returns>
    public async Task<IActionResult> UpdateUserVerifiedAsync(Guid id, bool isVerified)
    {
        User? user = await dBContext.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id);
        if (user is null)
        {
            return Error(message: "用户不存在", state: 404);
        }

        user.IsVerified = isVerified;
        user.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id, isVerified });
    }

    /// <summary>
    /// 查询用户拥有的角色（管理员）
    /// </summary>
    /// <param name="id">用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetUserRolesAsync(Guid id)
    {
        bool userExists = await dBContext.Users.AnyAsync(x => x.ID == id);
        if (!userExists)
        {
            return Error(message: "用户不存在", state: 404);
        }

        List<UserRoleItemDto> roles = await (
            from userRole in dBContext.UserRoles
            join role in dBContext.Roles on userRole.RoleId equals role.ID
            where userRole.UserId == id
            select new UserRoleItemDto
            {
                RoleId = role.ID,
                RoleName = role.RoleName,
                RoleDescribe = role.RoleDescribe
            }).ToListAsync();

        return Success(data: roles, total: roles.Count);
    }

    /// <summary>
    /// 设置用户角色（管理员，整体覆盖）
    /// </summary>
    /// <param name="dto">用户与角色 ID 列表</param>
    /// <returns></returns>
    public async Task<IActionResult> UpdateUserRolesAsync(SetUserRolesDto dto)
    {
        if (dto.UserId == Guid.Empty)
        {
            return Error(message: "用户 ID 不能为空", state: 400);
        }

        bool userExists = await dBContext.Users.AnyAsync(x => x.ID == dto.UserId);
        if (!userExists)
        {
            return Error(message: "用户不存在", state: 404);
        }

        List<Guid> roleIds = dto.RoleIds.Where(x => x != Guid.Empty).Distinct().ToList();
        if (roleIds.Count > 0)
        {
            int validRoleCount = await dBContext.Roles.CountAsync(x => roleIds.Contains(x.ID));
            if (validRoleCount != roleIds.Count)
            {
                return Error(message: "包含不存在的角色", state: 400);
            }
        }

        // 关系表使用联合主键，软删除后再次授权会触发主键冲突；这里统一物理删除后重建。
        List<UserRole> existing = await dBContext.UserRoles
            .IgnoreQueryFilters()
            .Where(x => x.UserId == dto.UserId)
            .ToListAsync();
        dBContext.UserRoles.RemoveRange(existing);

        foreach (Guid roleId in roleIds)
        {
            UserRole userRole = new()
            {
                UserId = dto.UserId,
                RoleId = roleId
            };
            userRole.InitDomainEntity();
            _ = await dBContext.UserRoles.AddAsync(userRole);
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "角色设置成功", data: new { userId = dto.UserId, roleIds });
    }

    private async Task FillRolesAsync(List<UserListDto> items)
    {
        if (items.Count == 0)
        {
            return;
        }

        // 与 ArticleService 相同，Guid? 主键 + Contains 在 EF Core 9 下可能翻译失败，先取列表再在内存组装。
        Guid?[] userIds = items.Select(x => (Guid?)x.ID).ToArray();
        List<UserRole> userRoles = await dBContext.UserRoles
            .Where(x => userIds.Contains(x.UserId))
            .ToListAsync();
        Guid?[] roleIds = userRoles.Select(x => x.RoleId).Distinct().ToArray();
        if (roleIds.Length == 0)
        {
            return;
        }

        List<Role> roles = await dBContext.Roles
            .Where(x => roleIds.Contains(x.ID))
            .ToListAsync();
        Dictionary<Guid, string> roleNames = roles
            .ToDictionary(x => x.ID, x => x.RoleName);

        foreach (UserListDto item in items)
        {
            item.Roles = userRoles
                .Where(x => x.UserId == item.ID)
                .Select(x => x.RoleId is null ? null : roleNames.GetValueOrDefault(x.RoleId.Value))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct()
                .ToList();
        }
    }
}

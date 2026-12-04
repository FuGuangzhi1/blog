using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;

// 修改人：fgz
// 修改时间：2026-12-04 12:35
// 修改内容：按前端 personalInfo 页面的契约恢复个人中心服务，使用 WorkspaceDtos 中的
//           UserProfileDto / UpdateProfileDto / ChangePasswordDto，并返回角色列表。
/// <summary>
/// 个人中心服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class PersonalService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    /// <summary>
    /// 获取当前登录用户资料
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetProfileAsync()
    {
        Guid userId = this.GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        User? user = await dBContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == userId && !x.IsDeleted);
        if (user is null)
        {
            return Error(message: "用户不存在", state: 404);
        }

        List<string> roles = await dBContext.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Join(dBContext.Roles.AsNoTracking(),
                userRole => userRole.RoleId,
                role => role.ID,
                (_, role) => role.RoleName)
            .ToListAsync();

        return Succee(data: new UserProfileDto
        {
            ID = user.ID!.Value,
            Account = user.Account,
            Name = user.Name,
            NickName = user.NickName,
            Email = user.Email,
            Sex = user.Sex,
            Age = user.Age,
            Hobby = user.Hobby,
            Phone = user.Phone,
            Address = user.Address,
            GitHub = user.GitHub,
            UserAvatar = user.UserAvatar,
            AvatarUrl = user.AvatarUrl,
            Roles = roles,
            CreateTime = user.CreateTime,
            LastLoginDate = user.LastLoginDate
        });
    }

    /// <summary>
    /// 修改当前用户资料
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<IActionResult> UpdateProfileAsync(UpdateProfileDto dto)
    {
        Guid userId = this.GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        User? user = await dBContext.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == userId && !x.IsDeleted);
        if (user is null)
        {
            return Error(message: "用户不存在", state: 404);
        }

        user.Name = dto.Name;
        user.NickName = dto.NickName;
        user.Email = dto.Email;
        user.Sex = dto.Sex;
        user.Age = dto.Age;
        user.Hobby = dto.Hobby;
        user.Phone = dto.Phone;
        user.Address = dto.Address;
        user.GitHub = dto.GitHub;
        user.AvatarUrl = dto.AvatarUrl;
        user.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "资料已更新", data: new { id = user.ID });
    }

    /// <summary>
    /// 修改密码
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<IActionResult> ChangePasswordAsync(ChangePasswordDto dto)
    {
        Guid userId = this.GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (string.IsNullOrWhiteSpace(dto.OldPassword) || string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            return Error(message: "旧密码和新密码不能为空", state: 400);
        }
        if (dto.NewPassword.Length < 6)
        {
            return Error(message: "新密码长度不能小于 6 位", state: 400);
        }

        PassWord? password = await dBContext.PassWords
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted);
        if (password is null)
        {
            return Error(message: "密码记录不存在", state: 404);
        }
        if (!PasswordHasher.Verify(dto.OldPassword, password.NewPassWord, out _))
        {
            return Error(message: "旧密码不正确", state: 400);
        }

        password.NewPassWord = PasswordHasher.Hash(dto.NewPassword);
        password.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "密码已修改");
    }

    private Guid GetCurrentUserID() => HttpContext.GetUserId();
}

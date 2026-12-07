using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 16:12
// 新增内容：授权策略名称与“主角”管理员要求的处理器。
internal static class AuthPolicies
{
    public const string Admin = "Admin";
}

internal sealed class AdminRoleRequirement : IAuthorizationRequirement
{
}

internal sealed class AdminRoleHandler(BlogDBContext dbContext) : AuthorizationHandler<AdminRoleRequirement>
{
    protected override async Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdminRoleRequirement requirement)
    {
        if (context.User.IsAdmin())
        {
            context.Succeed(requirement);
            return;
        }

        Guid userId = context.User.GetUserId();
        if (userId == Guid.Empty)
        {
            return;
        }

        IQueryable<Guid?> roleIds = dbContext.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Select(x => x.RoleId);
        bool isAdmin = await dbContext.Roles
            .AsNoTracking()
            .AnyAsync(x => roleIds.Contains(x.ID) && x.RoleName == "主角" && !x.IsDeleted);
        if (isAdmin)
        {
            context.Succeed(requirement);
        }
    }
}

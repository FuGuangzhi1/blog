using Blog.Fu.API.Utilities.Auth;

using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

// 修改人：fgz
// 修改时间：2026-12-07 16:10
// 修改内容：角色校验从自定义 ActionFilter 迁移到 ASP.NET Core 策略授权。
//           现有 [Role("主角")] 调用点保持不变，内部统一映射到 Admin 策略；
//           角色来源为 token 的 role claim，旧 token 回退数据库查询。
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
internal sealed class RoleAttribute : AuthorizeAttribute
{
    public RoleAttribute(string? needRole = null) : base(AuthPolicies.Admin)
    {
        NeedRole = string.IsNullOrWhiteSpace(needRole) ? "主角" : needRole;

        // 修改人：fgz
        // 修改时间：2026-12-08 11:00
        // 修改内容：原来 needRole 参数被忽略，[Role("别的角色")] 会静默按“主角”校验；
        //           当前授权处理器只实现了“主角”，对未实现角色直接快速失败，避免误以为权限已生效。
        if (!string.Equals(NeedRole, "主角", StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "当前授权策略只实现了“主角”角色；新增角色前请先实现对应的授权处理器。",
                nameof(needRole));
        }
    }

    public string NeedRole { get; }
}

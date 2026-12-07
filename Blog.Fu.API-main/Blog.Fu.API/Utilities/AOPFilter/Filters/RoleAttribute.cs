using Blog.Fu.API.Utilities.Auth;

using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

// 修改人：fgz
// 修改时间：2026-12-07 16:10
// 修改内容：角色校验从自定义 ActionFilter 迁移到 ASP.NET Core 策略授权。
//           现有 [Role("主角")] 调用点保持不变，内部统一映射到 Admin 策略；
//           角色来源为 token 的 role claim，旧 token 回退数据库查询。
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
internal sealed class RoleAttribute(string? needRole = null) : AuthorizeAttribute(AuthPolicies.Admin)
{
    public string NeedRole { get; } = string.IsNullOrWhiteSpace(needRole) ? "主角" : needRole;
}

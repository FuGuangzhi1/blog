using System.Security.Claims;

using Blog.Fu.Common.Extensions;
using Blog.Fu.EFCore.Interceptor;
using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-08 12:45
// 新增内容：IAuditUserContext 的 Web 实现，从 HttpContext claims 读取审计用户。
//           标准 sub/name claim 优先，旧 User JSON claim 回退；无请求上下文时返回 null（匿名）。
public sealed class HttpContextAuditUserContext(IHttpContextAccessor httpContextAccessor) : IAuditUserContext
{
    private HttpContext? HttpContext => httpContextAccessor.HttpContext;

    public Guid? UserId
    {
        get
        {
            IEnumerable<Claim> claims = Claims;
            string? subject = claims.FirstOrDefault(x => x.Type == "sub")?.Value
                ?? claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(subject, out Guid id))
            {
                return id;
            }

            string? legacy = claims.FirstOrDefault(x => x.Type == "User")?.Value;
            return legacy?.ToObject<User>()?.ID;
        }
    }

    public string? UserName
    {
        get
        {
            IEnumerable<Claim> claims = Claims;
            return claims.FirstOrDefault(x => x.Type == "name")?.Value
                ?? claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value
                ?? claims.FirstOrDefault(x => x.Type == "User")?.Value?.ToObject<User>()?.Name;
        }
    }

    private IEnumerable<Claim> Claims => HttpContext?.User.Claims ?? [];
}

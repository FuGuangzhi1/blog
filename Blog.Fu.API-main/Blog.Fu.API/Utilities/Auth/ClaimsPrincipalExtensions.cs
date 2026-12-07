using Blog.Fu.Entities.DomainModels.Account;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 14:07
// 新增内容：标准 claim 优先、旧 User JSON claim 回退的统一读取入口，
//           避免每个服务各写一份 Claim("User") 解析。
internal static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        string? subject = principal.FindFirst(JwtClaimNames.Subject)?.Value
            ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(subject, out Guid id))
        {
            return id;
        }

        string? legacy = principal.FindFirst(JwtClaimNames.LegacyUser)?.Value;
        return legacy?.ToObject<User>()?.ID ?? Guid.Empty;
    }

    public static string? GetAccount(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(JwtClaimNames.Account)?.Value
            ?? principal.FindFirst(ClaimTypes.Name)?.Value
            ?? principal.FindFirst(JwtClaimNames.LegacyUser)?.Value?.ToObject<User>()?.Account;
    }

    public static string? GetDisplayName(this ClaimsPrincipal principal)
    {
        return principal.FindFirst(JwtClaimNames.Name)?.Value
            ?? principal.FindFirst(ClaimTypes.Name)?.Value
            ?? principal.FindFirst(JwtClaimNames.LegacyUser)?.Value?.ToObject<User>()?.Name;
    }

    public static IReadOnlyList<string> GetRoles(this ClaimsPrincipal principal)
    {
        IEnumerable<string> roles = principal.FindAll(JwtClaimNames.Role)
            .Concat(principal.FindAll(ClaimTypes.Role))
            .Select(x => x.Value)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct(StringComparer.Ordinal);
        return roles.ToList();
    }

    public static bool IsAdmin(this ClaimsPrincipal principal)
    {
        return principal.GetRoles().Contains("主角", StringComparer.Ordinal);
    }
}

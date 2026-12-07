using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Entities.DomainModels.Account;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 14:12
// 新增内容：集中签发 JWT。新 token 只带 sub/unique_name/name/role 等标准 claim，
//           不再默认把完整 User JSON（含邮箱、电话、地址）写进 token；
//           Jwt:LegacyUserClaim=true 时仅为旧客户端保留过渡 claim。
/// <summary>
/// JWT 签发服务
/// </summary>
public sealed class JwtTokenIssuer(
    BlogDBContext dbContext,
    JWTTokenHelper jwtTokenHelper,
    IConfiguration configuration)
{
    /// <summary>
    /// 为用户签发访问令牌
    /// </summary>
    /// <param name="user">用户</param>
    /// <param name="expiresInSeconds">有效期（秒）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>JWT 字符串</returns>
    public async Task<string> IssueAsync(
        User user,
        double expiresInSeconds,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Guid?> roleIds = dbContext.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == user.ID && !x.IsDeleted)
            .Select(x => x.RoleId);
        List<string> roles = await dbContext.Roles
            .AsNoTracking()
            .Where(x => roleIds.Contains(x.ID) && !x.IsDeleted)
            .Select(x => x.RoleName)
            .Distinct()
            .ToListAsync(cancellationToken);

        List<Claim> claims =
        [
            new(JwtClaimNames.Subject, user.ID.ToString()),
            new(JwtClaimNames.Account, user.Account ?? string.Empty),
            new(JwtClaimNames.Name, user.NickName ?? user.Name ?? string.Empty)
        ];
        claims.AddRange(roles.Select(role => new Claim(JwtClaimNames.Role, role)));

        if (configuration.GetValue("Jwt:LegacyUserClaim", false))
        {
            claims.Add(new Claim(JwtClaimNames.LegacyUser, user.ToJSONNoHtml()));
        }

        return jwtTokenHelper.GetJWTString(claims, expiresInSeconds);
    }
}

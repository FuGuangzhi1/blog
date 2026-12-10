using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Snowflake;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// login and Register
/// </summary>
/// <param name="dBContext"></param>
/// <param name="jwtTokenIssuer"></param>
/// <param name="jWTTokenOptions"></param>
/// <param name="refreshTokenService"></param>
/// <param name="memoryCache"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="logInterface"></param>
[TypeFilter(typeof(CurrentLimitingAttribute))]
public sealed partial class AccountService(BlogDBContext dBContext,
    JwtTokenIssuer jwtTokenIssuer,
    JWTTokenOptions jWTTokenOptions,
    RefreshTokenService refreshTokenService,
    IMemoryCache memoryCache,
    IHttpContextAccessor httpContextAccessor,
    ILogInterface logInterface,
    IWebHostEnvironment environment
    ) : IAutoApi, IAccountInterface
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    // 修改人：fgz
    // 修改时间：2026-12-10 16:57
    // 修改内容：非开发/测试环境强制 Secure，避免反向代理未正确传递 X-Forwarded-Proto 时刷新 Cookie 走 HTTP。
    private bool RefreshCookieSecure
        => HttpContext.Request.IsHttps
            || (!environment.IsDevelopment() && !environment.IsEnvironment("Test"));

    private void SetRefreshCookie(string token, DateTime expiresAt)
    {
        HttpContext.Response.Cookies.Append("refresh_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = RefreshCookieSecure,
            SameSite = SameSiteMode.Lax,
            Path = "/api/account",
            Expires = expiresAt
        });
    }

    private void DeleteRefreshCookie()
    {
        HttpContext.Response.Cookies.Delete("refresh_token", new CookieOptions
        {
            Path = "/api/account",
            Secure = RefreshCookieSecure,
            SameSite = SameSiteMode.Lax
        });
    }

    private async Task<bool> EmailAddressExistAsync(string? email)
    {
        return await dBContext.Users.AnyAsync(x => x.Email == email);
    }

    private static string NewId
       => new SnowflakeHelper(1).NextId().ToString();

    private static readonly int[] sourceArray = [0, 1, 2];
}


using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Snowflake;

namespace Blog.Fu.API.Services.API;
[NonController]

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
[Anonymity]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
public sealed partial class AccountService(BlogDBContext dBContext,
    JwtTokenIssuer jwtTokenIssuer,
    JWTTokenOptions jWTTokenOptions,
    RefreshTokenService refreshTokenService,
    IMemoryCache memoryCache,
    IHttpContextAccessor httpContextAccessor,
    ILogInterface logInterface
    ) : IAutoApi, IAccountInterface
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));

    private void SetRefreshCookie(string token, DateTime expiresAt)
    {
        HttpContext.Response.Cookies.Append("refresh_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = HttpContext.Request.IsHttps,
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
            Secure = HttpContext.Request.IsHttps,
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


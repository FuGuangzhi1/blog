using Blog.Fu.Common.Helper.JWT;

using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.Auth;

// 新增人：fgz
// 新增时间：2026-12-07 09:15
// 新增内容：把原来 CustomAuthonizationMiddleware 里的 token 解析迁移到 ASP.NET Core 标准
//           AuthenticationHandler。继续兼容 AccessToken 请求头与 SignalR 的 access_token
//           查询参数，claim 结构保持 "User" 不变，前端与现有业务代码无需改动。
internal sealed class AccessTokenAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    JWTTokenHelper jwtTokenHelper)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "AccessToken";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string token = Request.Headers["AccessToken"].ToString();

        // 新增人：fgz
        // 新增时间：2026-12-07 09:15
        // 新增内容：浏览器 WebSocket 握手无法携带自定义请求头，SignalR 通过 access_token
        //           查询参数传令牌，这里保留原中间件的兼容逻辑。
        if (string.IsNullOrWhiteSpace(token))
        {
            token = Request.Query["access_token"].ToString();
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        if (!jwtTokenHelper.ValidateToken(token, out IEnumerable<Claim>? claims, out _))
        {
            return Task.FromResult(AuthenticateResult.Fail("AccessToken 无效或已过期"));
        }

        ClaimsIdentity identity = new(claims, SchemeName);
        AuthenticationTicket ticket = new(new ClaimsPrincipal(identity), SchemeName);
        return Task.FromResult(AuthenticateResult.Success(ticket));
    }

    // 新增人：fgz
    // 新增时间：2026-12-07 09:15
    // 新增内容：保持原中间件的 401 响应约定，前端依赖 ExpireIn 头触发刷新令牌。
    protected override Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.StatusCode = StatusCodes.Status401Unauthorized;
        Response.Headers.Append("ExpireIn", "true");
        Response.Headers.Append("Access-Control-Expose-Headers", "ExpireIn");
        return Task.CompletedTask;
    }
}

using Blog.Fu.API.Config;
using Blog.Fu.Common.Helper.JWT;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.Middleware;

internal class CustomAuthonizationMiddleware
    (RequestDelegate next,
    JWTTokenHelper jWTHelper,
    Boss boss)
{
    public async Task Invoke(HttpContext httpContext)
    {

        if (httpContext.GetEndpoint() is { } endpoint && endpoint.Metadata.Any(item => item is AnonymityAttribute))
        {
            // 修改人：fgz
            // 修改时间：2026-12-04 10:30
            // 修改内容：匿名接口不再直接跳过 token 解析。携带有效 AccessToken 时仍填充用户身份，
            //           这样登录用户发评论能记录作者，未登录访问依旧放行。
            string anonymousToken = httpContext.Request.Headers["AccessToken"].ToString();
            if (!string.IsNullOrEmpty(anonymousToken)
                && jWTHelper.ValidateToken(anonymousToken, out IEnumerable<Claim>? anonymousClaims, out _))
            {
                ClaimsIdentity anonymousIdentity = new();
                anonymousClaims?.MyForEach(anonymousIdentity.AddClaim);
                httpContext.User.AddIdentity(anonymousIdentity);
            }
            await next(httpContext);
            return;
        }

        string token = httpContext.Request.Headers["AccessToken"].ToString();

        // 新增人：fgz
        // 新增时间：2026-12-04 12:55
        // 新增内容：SignalR 浏览器 WebSocket 握手无法携带自定义请求头，标准做法是通过 access_token 查询参数传令牌；
        //           请求头缺失时回退读取查询参数，聊天室/私聊才能建立实时连接。
        if (string.IsNullOrEmpty(token))
        {
            token = httpContext.Request.Query["access_token"].ToString();
        }

        if (boss.IsBoss(token))
        {
            await next(httpContext);
            return;
        }

        if (token.Equals(string.Empty))
        {
            httpContext.Response.StatusCode = 401;
            return;
        }
        // 修改人：fgz 修改时间：2026-12-04 19:40
        // 修改内容：移除“刷新令牌当访问令牌”的隐式续期。访问令牌失效时统一返回 401，
        //           由前端调用 /api/account/refreshToken 走数据库轮换，旧刷新令牌无法再被重复使用。
        if (!jWTHelper.ValidateToken(token, out IEnumerable<Claim>? claims, out TokenError? tokenInfo))
        {
            httpContext.Response.Headers.Append("ExpireIn", "true");
            httpContext.Response.Headers.Append("Access-Control-Expose-Headers", "ExpireIn");
            httpContext.Response.StatusCode = 401;
            return;
        }

        ClaimsIdentity identity = new();
        claims?.MyForEach(identity.AddClaim);
        httpContext.User.AddIdentity(identity);
        await next(httpContext);
    }
}


internal static partial class CustomMiddlewareExtensions
{
    /// <summary>
    /// 身份中间件
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseCustomAuthonizationMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CustomAuthonizationMiddleware>();
    }
}



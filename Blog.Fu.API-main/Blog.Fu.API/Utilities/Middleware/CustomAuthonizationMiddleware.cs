using Blog.Fu.API.Config;
using Blog.Fu.Common.Helper.JWT;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.Middleware;

internal class CustomAuthonizationMiddleware
    (RequestDelegate next,
    JWTTokenHelper jWTHelper,
    JWTTokenOptions jWTTokenOptions,
    Boss boss)
{
    public async Task Invoke(HttpContext httpContext)
    {

        if (httpContext.GetEndpoint() is { } endpoint && endpoint.Metadata.Any(item => item is AnonymityAttribute))
        {
            await next(httpContext);
            return;
        }

        string token = httpContext.Request.Headers["AccessToken"].ToString();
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
        bool verifyAccessTokenResult = jWTHelper.ValidateToken(token, out IEnumerable<Claim>? claims, out TokenError? tokenInfo);
        if (!verifyAccessTokenResult)
        {
            token = httpContext.Request.Headers["RefreshToken"].ToString();
            if (token.Equals(string.Empty))
            {
                httpContext.Response.Headers.Append("ExpireIn", "true");
                httpContext.Response.Headers.Append("Access-Control-Expose-Headers", "ExpireIn");
                httpContext.Response.StatusCode = 401;
                return;
            }
            verifyAccessTokenResult = jWTHelper.ValidateToken(token, out claims, out tokenInfo);
            if (!verifyAccessTokenResult)
            {
                httpContext.Response.StatusCode = 401;
                return;
            }
            else
            {
                httpContext.Response.Headers.Append("RefreshToken", "true");
                httpContext.Response.Headers.Append("Access-Control-Expose-Headers", "RefreshToken");
                httpContext.Response.Headers.Append("AccessToken", jWTHelper.GetJWTString(claims!, jWTTokenOptions.Expire));
                httpContext.Response.Headers.Append("Access-Control-Expose-Headers", "AccessToken");
            }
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



using Blog.Fu.API.Config;
using Blog.Fu.Common.Helper.JWT;

using System.Security.Claims;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 通过 Authonization Filter 可以实现复杂的权限角色认证、登陆授权等操作
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class CustomAuthonizationFilterAttribute(JWTTokenHelper jWTHelper,
                                          JWTTokenOptions jWTTokenOptions
        , Boss boss) : Attribute, IAuthorizationFilter
{

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.ActionDescriptor.EndpointMetadata.Any(item => item is AnonymityAttribute))
        {
            return;
        }
        string token = context.HttpContext.Request.Headers["AccessToken"].ToString();
        if (boss.IsBoss(token))
        {
            return;
        }

        if (token.Equals(string.Empty))
        {
            context.Result = NoIdentity();
            return;
        }
        bool verifyAccessTokenResult = jWTHelper.ValidateToken(token, out IEnumerable<Claim>? claims, out TokenError? tokenInfo);
        if (!verifyAccessTokenResult)
        {
            token = context.HttpContext.Request.Headers["RefreshToken"].ToString();
            if (token.Equals(string.Empty))
            {
                context.HttpContext.Response.Headers.Append("ExpireIn", "true");
                context.Result = NoIdentity();
                return;
            }
            verifyAccessTokenResult = jWTHelper.ValidateToken(token, out claims, out tokenInfo);
            if (!verifyAccessTokenResult)
            {
                context.Result = NoIdentity();
            }
            else
            {
                context.HttpContext.Response.Headers.Append("RefreshToken", "true");
                context.HttpContext.Response.Headers.Append("AccessToken", jWTHelper.GetJWTString(claims!, jWTTokenOptions.Expire));
            }
        };

        ClaimsIdentity identity = new();
        claims?.MyForEach(identity.AddClaim);
        context.HttpContext.User.AddIdentity(identity);
    }
}


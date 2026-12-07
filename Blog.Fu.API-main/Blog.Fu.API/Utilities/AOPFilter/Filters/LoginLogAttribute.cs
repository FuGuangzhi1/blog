using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.Common.Helper.JWT;

using IP2Region.Net.Abstractions;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// log login 
/// </summary>
internal class LoginLogAttribute(JWTTokenHelper jWTHelper,
                         ILogInterface logInterface,
                         ISearcher searcher) : ResultFilterAttribute
{
    public override async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult objectResult)
        {
            if (objectResult.StatusCode == 200)
            {
                _ = jWTHelper.ValidateToken(((objectResult.Value as AJAXResult)?.Data as TokenResult)?.AccessToken,
                                        out IEnumerable<System.Security.Claims.Claim>? user,
                                        out _);
                string? usreInfo = user?.FirstOrDefault(x => x.Type == JwtClaimNames.Account)?.Value
                    ?? user?.FirstOrDefault(x => x.Type == JwtClaimNames.Name)?.Value;
                string ip = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();
                string? address = searcher.Search(ip);
                _ = await logInterface.WriteLogAsync(ILogInterface.LogType.Info, $"登录IP:{ip}, 登录人信息：{usreInfo},登录人地址:{address}");
            }
        }
        await base.OnResultExecutionAsync(context, next);
    }
}

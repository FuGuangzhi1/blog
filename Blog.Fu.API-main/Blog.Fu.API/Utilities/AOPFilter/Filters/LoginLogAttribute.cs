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
                // 修改人：fgz
                // 修改时间：2026-12-10 18:45
                // 修改内容：IPv4-mapped IPv6（如 ::ffff:127.0.0.1）会让 IP2Region 抛“invalid IP address”，
                //           先转回 IPv4；IPv6 或解析失败时跳过归属地查询，不影响登录。
                string ip = context.HttpContext.Connection.RemoteIpAddress is { } remoteIp
                    ? (remoteIp.IsIPv4MappedToIPv6 ? remoteIp.MapToIPv4() : remoteIp).ToString()
                    : "unknown";
                string? address = null;
                if (System.Net.IPAddress.TryParse(ip, out System.Net.IPAddress? parsedIp)
                    && parsedIp.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    try
                    {
                        address = searcher.Search(ip);
                    }
                    catch (ArgumentException)
                    {
                        address = null;
                    }
                }
                _ = await logInterface.WriteLogAsync(ILogInterface.LogType.Info, $"登录IP:{ip}, 登录人信息：{usreInfo},登录人地址:{address}");
            }
        }
        await base.OnResultExecutionAsync(context, next);
    }
}

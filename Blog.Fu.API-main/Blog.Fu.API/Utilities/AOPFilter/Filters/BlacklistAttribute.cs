namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 
/// </summary>
/// <param name="dBContext"></param>
// 修改人：fgz
// 修改时间：2026-12-07 09:37
// 修改内容：移除 Boss 参数与万能 key 绕过；黑名单对所有身份一视同仁。
// 修改人：fgz
// 修改时间：2026-12-10 17:14
// 修改内容：移除“超过阈值就自动写库永久拉黑”的逻辑，避免共享 NAT/爬虫一次误伤后永久阻断；
//           自动限流由全局 RateLimiter 与 [Throttle] 负责，本过滤器只校验管理员手工维护的黑名单。
internal class BlacklistAttribute(BlogDBContext dBContext) : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();

        Guid? blackIPTypeID = await dBContext.DataDictionaries
              .Where(x => x.Value == "黑名单")
              .Select(x => (Guid?)x.ID).FirstOrDefaultAsync();

        // 修改人：fgz
        // 修改时间：2026-12-11 10:46
        // 修改内容：忽略旧版自动写入的“拉黑的IP”记录，只拦截管理员手工维护的黑名单。
        if (await dBContext.ManagementIPs.AnyAsync(x => x.IPAddress == remoteIp
                && x.ManagementIPTypeID == blackIPTypeID
                && (x.Remark == null || x.Remark != "拉黑的IP")))
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }

        await base.OnActionExecutionAsync(context, next);

    }
}

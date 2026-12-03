namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 限流 令牌桶
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
internal class ThrottleAttribute(int maxRequests, int intervalSeconds) : ActionFilterAttribute
{
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(intervalSeconds);

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        IMemoryCache cache = context.HttpContext.RequestServices.GetService<IMemoryCache>()!;
        string key = GetThrottleKey(context);
        if (cache.TryGetValue(key, out int count))
        {
            count++;
            if (count >= maxRequests)
            {
                context.HttpContext.Response.StatusCode = 429;
                return;
            }
            _ = cache.Set(key, count, _interval);
        }
        else
        {
            _ = cache.Set(key, 0, _interval);
        }


        _ = await next();
    }

    private static string GetThrottleKey(ActionExecutingContext context)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 19:15
        // 修改内容：原来只用 Action 名做 key，不分 IP/用户，攻击者刷 5 次登录就能让全站用户 429；
        //           改为 IP + Action 维度。
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"{remoteIp}:{context.ActionDescriptor.DisplayName}";
    }
}

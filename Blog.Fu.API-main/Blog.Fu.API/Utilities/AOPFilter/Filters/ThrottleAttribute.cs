namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 限流（IP + 方法维度）
/// </summary>
// 修改人：fgz
// 修改时间：2026-12-07 16:40
// 修改内容：从 ActionFilter 改为 TypeFilter，IMemoryCache 由 DI 构造注入，
//           去掉 RequestServices 服务定位器；[Throttle(max, seconds)] 用法保持不变。
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
internal sealed class ThrottleAttribute : TypeFilterAttribute
{
    public ThrottleAttribute(int maxRequests, int intervalSeconds)
        : base(typeof(ThrottleFilter))
    {
        Arguments = [maxRequests, intervalSeconds];
    }
}

internal sealed class ThrottleFilter(
    IMemoryCache cache,
    int maxRequests,
    int intervalSeconds) : ActionFilterAttribute
{
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(intervalSeconds);

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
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
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"{remoteIp}:{context.ActionDescriptor.DisplayName}";
    }
}

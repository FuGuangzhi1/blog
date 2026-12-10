namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// current-limiting 防菜逼
/// </summary>
internal sealed class CurrentLimitingAttribute(IMemoryCache cache) : ActionFilterAttribute
{
    private sealed class RequestCounter
    {
        public int Value;
    }

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:14
        // 修改内容：原实现用 MemoryCache 读改写计数，并发下会丢计数；且超过 100 次会写入永久黑名单。
        //           改为进程内原子计数，只在 2 小时窗口内临时限流，不再产生永久封禁。
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();
        RequestCounter counter = cache.GetOrCreate("限流IP" + remoteIp, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2);
            return new RequestCounter();
        })!;
        int current = Interlocked.Increment(ref counter.Value);
        if (current > 50)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            return;
        }

        await base.OnActionExecutionAsync(context, next);
    }
}

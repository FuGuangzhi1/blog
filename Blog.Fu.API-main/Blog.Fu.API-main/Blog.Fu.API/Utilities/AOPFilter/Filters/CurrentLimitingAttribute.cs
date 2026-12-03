namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// current-limiting 防菜逼
/// </summary>
internal sealed class CurrentLimitingAttribute(IMemoryCache cache) : ActionFilterAttribute
{

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();
        _ = cache.Set("限流IP" + remoteIp, cache.Get<int>("限流IP" + remoteIp) + 1, TimeSpan.FromHours(2));
        if (cache.Get<int>("限流IP" + remoteIp) > 50)
        {
            if (cache.Get<int>("限流IP" + remoteIp) > 100)
            {
                _ = cache.Set("黑名单IP" + remoteIp, remoteIp);
            }

            context.HttpContext.Response.StatusCode = 451;
            return;
        }
        await base.OnActionExecutionAsync(context, next);

    }
}

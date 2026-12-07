namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 白名单
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class WhiteListIPValidateAttribute(IMemoryCache cache, BlogDBContext dBContext) : ActionFilterAttribute
{
    public IMemoryCache Cache { get; } = cache;
    public BlogDBContext DBContext { get; } = dBContext;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();
        if (Cache.Get<int>(remoteIp) > 10)
        {
            context.Result = Error(message: "宝贝已被被拉黑啦");
            return;
        }
        Guid? whiteIP = await DBContext.DataDictionaries
            .Where(x => x.Value == "白名单")
            .Select(x => (Guid?)x.ID).FirstOrDefaultAsync();
        bool isWhiteList = await DBContext.ManagementIPs
            .AnyAsync(m => m.IPAddress == remoteIp && m.ManagementIPTypeID == whiteIP);
        if (!isWhiteList)
        {
            context.HttpContext.Response.StatusCode = 403;
            _ = Cache.Set(remoteIp, Cache.Get<int>(remoteIp) + 1, TimeSpan.FromHours(2));
            return;
        }
        await base.OnActionExecutionAsync(context: context, next: next);

    }

}


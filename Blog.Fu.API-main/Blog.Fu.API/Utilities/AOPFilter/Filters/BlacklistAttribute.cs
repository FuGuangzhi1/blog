using Blog.Fu.Entities.DomainModels.Ip;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 
/// </summary>
/// <param name="cache"></param>
/// <param name="dBContext"></param>
// 修改人：fgz
// 修改时间：2026-12-07 09:37
// 修改内容：移除 Boss 参数与万能 key 绕过；黑名单对所有身份一视同仁。
internal class BlacklistAttribute(IMemoryCache cache, BlogDBContext dBContext) : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();

        Guid? blackIPTypeID = await dBContext.DataDictionaries
              .Where(x => x.Value == "黑名单")
              .Select(x => (Guid?)x.ID).FirstOrDefaultAsync();

        if (await dBContext.ManagementIPs.AnyAsync(x => x.IPAddress == remoteIp && x.ManagementIPTypeID == blackIPTypeID))
        {
            context.HttpContext.Response.StatusCode = 451;
            return;
        }
        if (cache.Get("黑名单IP" + remoteIp).IsNotNullAndEmpty())
        {
            ManagementIP entity = new()
            {
                IPAddress = remoteIp,
                ManagementIPTypeID = blackIPTypeID,
                Remark = "拉黑的IP"

            };
            _ = await dBContext.AddAsync(entity);
            _ = await dBContext.SaveChangesAsync();
            context.HttpContext.Response.StatusCode = 451;
            return;
        }

        await base.OnActionExecutionAsync(context, next);

    }
}

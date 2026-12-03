using Blog.Fu.API.Config;
using Blog.Fu.Entities.DomainModels.Ip;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 
/// </summary>
/// <param name="cache"></param>
/// <param name="dBContext"></param>
/// <param name="boss"></param>
internal class BlacklistAttribute(IMemoryCache cache, BlogDBContext dBContext, Boss boss) : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string token = context.HttpContext.Request.Headers["AccessToken"].ToString();
        if (boss.IsBoss(token))//作者拥有最高权限
        {
            await base.OnActionExecutionAsync(context, next);
            return;
        }
        string remoteIp = context.HttpContext.Connection.RemoteIpAddress.ToStringTrim();

        Guid? blackIPTypeID = await dBContext.DataDictionaries
              .Where(x => x.Value == "黑名单")
              .Select(x => x.ID).FirstOrDefaultAsync();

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

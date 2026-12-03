using Blog.Fu.API.Config;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

internal class DynamicRoleAttribute(BlogDBContext dBContext, Boss boss) : ActionFilterAttribute
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string controllerName = context.Controller.GetType().Name;
        string? actionName = context.RouteData.Values["action"]?.ToStringTrim();

        string token = context.HttpContext.Request.Headers["AccessToken"].ToString();
        //判断是不是开发者
        if (boss.IsBoss(token))
        {
            await base.OnActionExecutionAsync(context, next);
            return;
        }
        Guid? userID = context.HttpContext.User.Claims.FirstOrDefault()?.Value?.ToGuidNull();
        if (userID != null)//有没有角色ID
        {
            IQueryable<Guid?> roleIDs = dBContext.UserRoles
                                        .Where(u => u.UserId == userID)
                                        .Select(u => u.RoleId);
            IQueryable<Guid?> AccessControlIDs = dBContext.RoleAccessControls
                                                 .Where(r => roleIDs.Contains(r.RoleID))
                                                 .Select(r => r.AccessControlID);

            bool isJurisdiction = await dBContext.AccessControls
                                       .Where(a => AccessControlIDs.Contains(a.ID))
                                       .AnyAsync(x => x.ActionName == actionName);
            if (isJurisdiction)
            {
                await base.OnActionExecutionAsync(context, next);
            }
            else
            {
                context.Result = NoRole();
            }
        }
        else
        {
            context.HttpContext.Response.StatusCode = 403;
        }
    }
}

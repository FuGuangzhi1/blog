using Blog.Fu.API.Config;
using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 角色验证过滤器
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class RoleAttribute(string? needRole = null) : ActionFilterAttribute
{
    private string NeedRole { get; set; } = needRole ?? "主角";

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        string token = context.HttpContext.Request.Headers["AccessToken"].ToString();
        Boss boss = context.HttpContext.RequestServices.GetService<Boss>()!;
        if (boss.IsBoss(token))//判断是不是开发者
        {
            await base.OnActionExecutionAsync(context, next);
            return;
        }
        else
        {
            BlogDBContext dBContext = context.HttpContext.RequestServices.GetService<BlogDBContext>()!;
            Guid? userID = context.HttpContext.User.Claims
                .FirstOrDefault(x => x.Type == "User")?
                .Value?.ToObject<User>()?.ID;
            if (userID != null)//有没有角色ID
            {
                IQueryable<Guid?> roleIDList = dBContext.UserRoles.Where(u => u.UserId == userID).Select(u => u.RoleId);
                List<string> roleList = await dBContext.Roles.Where(r => roleIDList.Contains(r.ID)).Select(r => r.RoleName).ToListAsync();
                if (roleList.Any(r => NeedRole.Split(",").Select(x => x.Trim()).Contains(r)))//权限是否满足
                {
                    await base.OnActionExecutionAsync(context, next);
                }
                else
                {
                    context.HttpContext.Response.StatusCode = 403;
                    return;
                }
            }
            else
            {
                context.HttpContext.Response.StatusCode = 403;
                return;
            }
        }

    }

}


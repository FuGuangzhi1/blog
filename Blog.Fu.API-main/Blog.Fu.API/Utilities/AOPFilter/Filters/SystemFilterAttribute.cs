using Blog.Fu.API.Config;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// Author access key is required
/// </summary>
internal sealed class SystemFilterAttribute(Boss boss) : ActionFilterAttribute
{
    public Boss Boss { get; } = boss;

    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        ControllerActionDescriptor? action = context.ActionDescriptor as ControllerActionDescriptor;
        AnonymityAttribute? permission = action!.MethodInfo.GetCustomAttribute<AnonymityAttribute>();
        //获取多个则用GetCustomAttributes

        if (permission is not null)
        {
            await base.OnActionExecutionAsync(context, next);
            return;
        }

        string token = context.HttpContext.Request.Headers["AccessToken"].ToString();
        if (Boss.IsBoss(token))
        {
            await base.OnActionExecutionAsync(context, next);
            return;
        }
        context.HttpContext.Response.StatusCode = 403;
    }
}


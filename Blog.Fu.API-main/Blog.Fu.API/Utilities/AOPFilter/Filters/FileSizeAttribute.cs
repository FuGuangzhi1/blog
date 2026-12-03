namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 文件大小限制
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal class FileSizeAttribute(ulong size) : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.ActionArguments.MyForEach(x =>
        {
            switch (x.Value)
            {
                case IFormFile file:
                    if (!file.Length.FileLength(size, false))
                    {
                        context.HttpContext.Response.StatusCode = 400;
                        return;
                    }
                    break;
            }
        });

        base.OnActionExecuting(context);
    }

}


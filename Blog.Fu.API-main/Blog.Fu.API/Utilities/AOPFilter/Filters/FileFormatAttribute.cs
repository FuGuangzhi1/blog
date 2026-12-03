namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 文件格式限制
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal class FileFormatAttribute(string strings) : ActionFilterAttribute
{
    public string Strings { get; } = strings;

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        context.ActionArguments.MyForEach(x =>
        {
            switch (x.Value)
            {
                case IFormFile file:
                    if (!Strings.Split(",")
                    .Select(x => $".{x.Trim()}")
                    .Contains(file.FileName.GetExtension()))
                    {
                        context.HttpContext.Response.StatusCode = 400;
                        context.Result = Warning(message: $"图片格式只能是{this.Strings}格式！！！");
                        return;
                    }
                    break;
            }
        });

        base.OnActionExecuting(context);
    }

}


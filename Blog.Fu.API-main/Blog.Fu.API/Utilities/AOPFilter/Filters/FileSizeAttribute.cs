namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 文件大小限制
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal class FileSizeAttribute(ulong size) : ActionFilterAttribute
{
    // 修改人：fgz
    // 修改时间：2026-12-05 15:35
    // 修改内容：原来只设置 400 状态码且不终止后续执行，接口仍会处理超大文件；
    //           改为设置 Result 并支持 IFormFile 数组，超限请求直接返回。
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        foreach (KeyValuePair<string, object?> argument in context.ActionArguments)
        {
            IEnumerable<IFormFile> files = argument.Value switch
            {
                IFormFile file => [file],
                IEnumerable<IFormFile> fileList => fileList,
                _ => []
            };

            if (files.Any(file => !file.Length.FileLength(size, false)))
            {
                context.Result = Warning(message: $"文件大小不能超过 {size}MB");
                return;
            }
        }

        base.OnActionExecuting(context);
    }
}

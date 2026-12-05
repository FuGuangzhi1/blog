namespace Blog.Fu.API.Utilities.AOPFilter.Filters;
/// <summary>
/// 文件格式限制
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal class FileFormatAttribute(string strings) : ActionFilterAttribute
{
    public string Strings { get; } = strings;

    // 修改人：fgz
    // 修改时间：2026-12-05 15:35
    // 修改内容：扩展名比较改为忽略大小写，并支持 IFormFile 数组；
    //           空文件名直接拒绝，避免 GetExtension 抛异常。
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        string[] allowedExtensions = Strings.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => $".{x.Trim()}")
            .ToArray();

        foreach (KeyValuePair<string, object?> argument in context.ActionArguments)
        {
            IEnumerable<IFormFile> files = argument.Value switch
            {
                IFormFile file => [file],
                IEnumerable<IFormFile> fileList => fileList,
                _ => []
            };

            foreach (IFormFile file in files)
            {
                string extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(extension)
                    || !allowedExtensions.Contains(extension, StringComparer.OrdinalIgnoreCase))
                {
                    context.Result = Warning(message: $"文件格式只能是{Strings}格式！");
                    return;
                }
            }
        }

        base.OnActionExecuting(context);
    }
}

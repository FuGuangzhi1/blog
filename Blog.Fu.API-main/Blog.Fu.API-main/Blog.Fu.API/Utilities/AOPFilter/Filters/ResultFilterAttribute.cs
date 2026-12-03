namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 结果过滤器，可以对结果进行格式化、大小写转换等一系列操作。
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class CustomResultFilterAttribute() : Attribute, IResultFilter
{
    public void OnResultExecuted(ResultExecutedContext context)
    {

    }
    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult objectResult)
        {
            if (objectResult.StatusCode.IsNull())
            {
                context.HttpContext.Response.StatusCode = 200;
                context.Result = Succee(data: objectResult.Value);
            }
        }
    }


}


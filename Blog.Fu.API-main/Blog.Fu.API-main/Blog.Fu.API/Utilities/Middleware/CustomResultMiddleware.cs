namespace Blog.Fu.API.Utilities.Middleware;

/// <summary>
/// Result middleware
/// </summary>
internal class CustomResultMiddleware(RequestDelegate next, IWebHostEnvironment hostingEnvironment)
{
    public async Task Invoke(HttpContext httpContext)
    {
        await next(httpContext);
        // 修改人：fgz
        // 修改时间：2026-12-03 18:58
        // 修改内容：响应已经开始（下载/流式输出）时不能再写 JSON，否则抛 InvalidOperationException。
        if (httpContext.Response.HasStarted || httpContext.Response.ContentType is not null)
        {
            return;
        }

        string statusCode = httpContext.Response.StatusCode.ToString();
        string? message = httpContext.GetHttpCodeMultilingualMessage(hostingEnvironment, statusCode);
        if (message is not null)
        {
            await HandleExceptionAsync(httpContext, message);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext httpContext, string message)
    {
        httpContext.Response.ContentType = "application/json;charset=utf-8";
        await httpContext.Response
            .WriteAsJsonAsync(new AJAXResult { Message = message });
    }


}

internal static partial class CustomMiddlewareExtensions
{
    /// <summary>
    /// Use custom api result 自定义超文本传输协议返回格式
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseCustomResultMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CustomResultMiddleware>();
    }
}



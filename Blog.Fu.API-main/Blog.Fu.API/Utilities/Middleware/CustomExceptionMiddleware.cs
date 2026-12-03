using Blog.Fu.API.Utilities.ExceptionClass;
using Blog.Fu.API.Utilities.Extensions;
using Blog.Fu.EFCore.Exceptions;

using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Utilities.Middleware;

/// <summary>
/// Exception middleware
/// </summary>
internal class CustomExceptionMiddleware(RequestDelegate next,
    ILogger<CustomExceptionMiddleware> logger
        , IWebHostEnvironment hostingEnvironment)
{
    public async Task Invoke(HttpContext httpContext)
    {
        string language = httpContext.Request.Headers["language"].ToString().IsNullOrEmptyToNewValue("zh_CN");
        var getMessage = (string name, string value) => string.Format(httpContext.GetErrorMultilingualMessage(hostingEnvironment, name), value);
        try
        {
            await next(httpContext);
        }
        catch (FileNotExistsException fileException)
        {
            await SetError(httpContext, getMessage(nameof(FileNotExistsException), fileException.Url)!);
        }
        catch (MyFormatException myFormatException)
        {
            await SetError(httpContext, getMessage(nameof(MyFormatException), myFormatException.Message));
        }
        catch (GuidException guidException)
        {
            await SetError(httpContext, getMessage(nameof(GuidException), guidException.Message));
        }
        catch (DeleteException deleteException)
        {
            await SetError(httpContext, getMessage(nameof(DeleteException), deleteException.Message));
        }
        catch (UpdateException updateException)
        {
            await SetError(httpContext, getMessage(nameof(UpdateException), updateException.Message));

        }
        catch (Exception exception)
        {
            string error = exception.Message;
            //var requset = httpContext.Request.Form;
            string requset = "";
            logger.LogError("错误：{error}，错误时间：{Now}，请求信息：{requset}", error, DateTime.Now, requset); // 日志记录

            _ = await httpContext.RequestServices
                 .GetService<ILogInterface>()!
                 .WriteLogAsync(LogType.Error, $"错误：{error}, 具体信息：{exception.StackTrace}，请求信息：{requset}");

            // 修改人：fgz
            // 修改时间：2026-12-03 19:11
            // 修改内容：1) 响应已开始（下载中途异常）时不再二次写响应，否则中间件自身抛异常；
            //           2) 生产环境不把 exception.Message 返回客户端，避免泄露数据库/路径细节。
            if (httpContext.Response.HasStarted)
            {
                return;
            }

            string clientMessage = hostingEnvironment.IsDevelopment()
                ? error
                : "服务器内部错误，请稍后重试";
            httpContext.Response.ContentType = "application/json;charset=utf-8";
            httpContext.Response.StatusCode = 500;

            await httpContext.Response
                 .WriteAsJsonAsync(new AJAXResult { Message = clientMessage });
        }
    }

    private static async Task SetError(HttpContext httpContext, string error)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 19:12
        // 修改内容：补 HasStarted 判断，避免流式响应已开始时二次写响应。
        if (httpContext.Response.HasStarted)
        {
            return;
        }

        httpContext.Response.StatusCode = 400;
        httpContext.Response.ContentType = "application/json;charset=utf-8";
        await httpContext.Response
             .WriteAsJsonAsync(new AJAXResult { Message = error });
    }

}


internal static partial class CustomMiddlewareExtensions
{
    /// <summary>
    /// Global exception middleware
    /// 全局异常中间件
    /// </summary>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IApplicationBuilder UseCustomExceptionMiddleware(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<CustomExceptionMiddleware>();
    }
}



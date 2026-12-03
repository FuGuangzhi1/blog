using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Utilities.AOPFilter.Filters;

/// <summary>
/// 全局错误配置
/// </summary>
[AttributeUsage(AttributeTargets.All)]
internal sealed class CustomExceptionFilterAttribute(ILogger<CustomExceptionFilterAttribute> logger,
    ILogInterface logInterface
        ) : ExceptionFilterAttribute
{
    public override async Task OnExceptionAsync(ExceptionContext context)
    {
        //日志收集
        if (!context.ExceptionHandled)
        {
            string? error = context.Exception.Message;
            logger.LogError("错误：{error}，错误时间：{DateTime.Now}", error, DateTime.Now);
            context.HttpContext.Response.StatusCode = 500;
            _ = await logInterface.WriteLogAsync(LogType.Error,
                $"错误：{error}, 具体信息：{context.Exception.StackTrace}");
        }
    }
}


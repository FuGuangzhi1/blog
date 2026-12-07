namespace Blog.Fu.API.Utilities.Middleware;

// 新增人：fgz
// 新增时间：2026-12-07 09:24
// 新增内容：统一给 API 响应补安全头，避免 JSON/文件/SSE 响应缺少浏览器侧的
//           防嗅探、防嵌套、来源与权限策略声明。HSTS 由外层 nginx 在 HTTPS 入口设置。
internal sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public Task Invoke(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Content-Type-Options"] = "nosniff";
            context.Response.Headers["X-Frame-Options"] = "DENY";
            context.Response.Headers["Referrer-Policy"] = "no-referrer";
            context.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            context.Response.Headers["Cross-Origin-Resource-Policy"] = "same-site";
            // 修改人：fgz 修改时间：2026-12-07 16:30 修改内容：API 默认禁止任何资源加载；Scalar 文档页单独放行自身脚本/样式。
            bool isDocs = context.Request.Path.StartsWithSegments("/scalar")
                || context.Request.Path.StartsWithSegments("/swagger");
            context.Response.Headers["Content-Security-Policy"] = isDocs
                ? "default-src 'self'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; img-src 'self' data:; frame-ancestors 'none'; base-uri 'self'"
                : "default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'";
            return Task.CompletedTask;
        });

        return next(context);
    }
}

internal static partial class SecurityHeadersMiddlewareExtensions
{
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}

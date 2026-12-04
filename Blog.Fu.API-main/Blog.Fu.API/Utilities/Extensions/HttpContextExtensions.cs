using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-04 23:10
// 新增内容：统一从 JWT 的 User Claim 解析当前用户 ID，替换各服务里重复的解析代码。
internal static class HttpContextExtensions
{
    /// <summary>
    /// 获取当前登录用户 ID，未登录返回 Guid.Empty
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static Guid GetUserId(this HttpContext context)
    {
        string? json = context.User.Claims.FirstOrDefault(x => x.Type == "User")?.Value;
        return json?.ToObject<User>()?.ID ?? Guid.Empty;
    }
}

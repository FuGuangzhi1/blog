using Blog.Fu.API.Utilities.Auth;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-04 23:10
// 新增内容：统一从 JWT 的 User Claim 解析当前用户 ID，替换各服务里重复的解析代码。
// 修改人：fgz
// 修改时间：2026-12-07 14:20
// 修改内容：改为标准 claim（sub/nameid）优先、旧 User JSON claim 回退，旧服务调用点无需改动。
internal static class HttpContextExtensions
{
    /// <summary>
    /// 获取当前登录用户 ID，未登录返回 Guid.Empty
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public static Guid GetUserId(this HttpContext context)
    {
        return context.User.GetUserId();
    }
}

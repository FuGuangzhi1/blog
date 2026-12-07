using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Utilities.AOPFilter.Attributes;

/// <summary>
///  Anonymous identification of a controller that can be authenticated without authentication
/// </summary>
// 修改人：fgz
// 修改时间：2026-12-07 09:18
// 修改内容：实现 IAllowAnonymous，接入 ASP.NET Core 标准授权 FallbackPolicy 后，
//           健康检查、登录、公开文章等匿名端点仍可正常访问。
[AttributeUsage(AttributeTargets.All)]
internal sealed class AnonymityAttribute : Attribute, IAllowAnonymous
{
}

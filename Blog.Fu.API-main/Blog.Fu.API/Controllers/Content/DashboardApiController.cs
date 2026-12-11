using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dashboard")]
// 修改人：fgz
// 修改时间：2026-12-08 11:00
// 修改内容：后台统计包含全站数据，原来任何登录用户都能看；补管理员角色限制。
[Role("主角")]
public sealed class DashboardApiController(DashboardService service) : ControllerBase
{
/// <summary>
/// 获取看板摘要
/// </summary>
[HttpGet("getSummary")]
public Task<IActionResult> GetSummaryAsync() => service.GetSummaryAsync();

}

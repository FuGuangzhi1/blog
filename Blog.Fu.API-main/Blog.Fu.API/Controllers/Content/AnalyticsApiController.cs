using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/analytics")]
[Role("主角")]
public sealed class AnalyticsApiController(AnalyticsService service) : ControllerBase
{
/// <summary>
/// 获取分析概览
/// </summary>
[HttpGet("getOverview")]
public Task<IActionResult> GetOverviewAsync(int days = 14) => service.GetOverviewAsync(days);

}

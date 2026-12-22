using Blog.Fu.API.Services;
using Blog.Fu.Entities.DtoModels.Blog;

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

/// <summary>
/// 记录前台访问
/// </summary>
[Anonymity]
[Throttle(60, 10)]
[HttpPost("track")]
public Task<IActionResult> TrackVisitAsync([FromBody] VisitTrackDto dto) => service.TrackVisitAsync(dto);

}

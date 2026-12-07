using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/analytics")]
[Role("主角")]
public sealed class AnalyticsApiController(AnalyticsService service) : ControllerBase
{
[HttpGet("getOverview")]
public Task<IActionResult> GetOverviewAsync(int days = 14) => service.GetOverviewAsync(days);

}
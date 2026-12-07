using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dashboard")]
public sealed class DashboardApiController(DashboardService service) : ControllerBase
{
[HttpGet("getSummary")]
public Task<IActionResult> GetSummaryAsync() => service.GetSummaryAsync();

}
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/search")]
public sealed class SearchApiController(SearchService service) : ControllerBase
{
[Anonymity]
[Throttle(20, 10)]
[HttpGet("queryGlobalSearch")]
public Task<IActionResult> QueryGlobalSearchAsync(string? keyword, int page = 1, int size = 10) => service.QueryGlobalSearchAsync(keyword, page, size);

}
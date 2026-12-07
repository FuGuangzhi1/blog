using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/site")]
public sealed class SiteApiController(SiteService service) : ControllerBase
{
[Anonymity]
[HttpGet("getSiteInfo")]
public Task<IActionResult> GetSiteInfoAsync() => service.GetSiteInfoAsync();

[Anonymity]
[HttpGet("getSiteStats")]
public Task<IActionResult> GetSiteStatsAsync() => service.GetSiteStatsAsync();

[Anonymity]
[HttpGet("getAnnouncements")]
public Task<IActionResult> GetAnnouncementsAsync() => service.GetAnnouncementsAsync();

[Anonymity]
[HttpGet("getRss")]
public Task<IActionResult> GetRssAsync() => service.GetRssAsync();

[Anonymity]
[HttpGet("getSitemap")]
public Task<IActionResult> GetSitemapAsync() => service.GetSitemapAsync();

}
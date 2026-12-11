using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/site")]
public sealed class SiteApiController(SiteService service) : ControllerBase
{
/// <summary>
/// 获取站点信息
/// </summary>
[Anonymity]
[HttpGet("getSiteInfo")]
public Task<IActionResult> GetSiteInfoAsync() => service.GetSiteInfoAsync();

/// <summary>
/// 获取站点统计
/// </summary>
[Anonymity]
[HttpGet("getSiteStats")]
public Task<IActionResult> GetSiteStatsAsync() => service.GetSiteStatsAsync();

/// <summary>
/// 获取公告
/// </summary>
[Anonymity]
[HttpGet("getAnnouncements")]
public Task<IActionResult> GetAnnouncementsAsync() => service.GetAnnouncementsAsync();

/// <summary>
/// 获取 RSS
/// </summary>
[Anonymity]
[HttpGet("getRss")]
public Task<IActionResult> GetRssAsync() => service.GetRssAsync();

/// <summary>
/// 获取站点地图
/// </summary>
[Anonymity]
[HttpGet("getSitemap")]
public Task<IActionResult> GetSitemapAsync() => service.GetSitemapAsync();

}

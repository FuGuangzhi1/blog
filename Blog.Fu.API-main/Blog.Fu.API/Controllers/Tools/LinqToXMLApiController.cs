using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/linqToXml")]
[Anonymity]
public sealed class LinqToXMLApiController(LinqToXMLController service) : ControllerBase
{
/// <summary>
/// 获取 XML 集合
/// </summary>
[HttpGet("getSet")]
public IActionResult GetSet() => service.GetSet();

/// <summary>
/// 获取 XML
/// </summary>
[HttpGet("getXml")]
public IActionResult GetXml() => service.GetXml();

}

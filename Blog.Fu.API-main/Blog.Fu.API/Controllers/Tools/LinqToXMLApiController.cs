using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/linqToXml")]
[Anonymity]
public sealed class LinqToXMLApiController(LinqToXMLController service) : ControllerBase
{
[HttpGet("getSet")]
public IActionResult GetSet() => service.GetSet();

[HttpGet("getXml")]
public IActionResult GetXml() => service.GetXml();

}
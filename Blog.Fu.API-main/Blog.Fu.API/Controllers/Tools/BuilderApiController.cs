using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/builder")]
[Role("主角")]
public sealed class BuilderApiController(BuilderController service) : ControllerBase
{
/// <summary>
/// 创建码
/// </summary>
[HttpPost("createCode")]
public IActionResult CreateCode([FromBody]IEnumerable<string> entityNames) => service.CreateCode(entityNames);

/// <summary>
/// 创建码2
/// </summary>
[HttpPost("createCodeV2")]
public IActionResult CreateCodeV2([FromBody]IEnumerable<string> entityNames) => service.CreateCodeV2(entityNames);

}

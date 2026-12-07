using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/builder")]
[Role("主角")]
public sealed class BuilderApiController(BuilderController service) : ControllerBase
{
[HttpPost("createCode")]
public IActionResult CreateCode([FromBody]IEnumerable<string> entityNames) => service.CreateCode(entityNames);

[HttpPost("createCodeV2")]
public IActionResult CreateCodeV2([FromBody]IEnumerable<string> entityNames) => service.CreateCodeV2(entityNames);

}
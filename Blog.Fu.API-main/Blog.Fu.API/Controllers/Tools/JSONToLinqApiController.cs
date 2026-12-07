using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/jSONToLinq")]
[Anonymity]
public sealed class JSONToLinqApiController(JSONToLinqController service) : ControllerBase
{
[HttpGet("getSQLWhere")]
public IActionResult GetSQLWhere() => service.GetSQLWhere();

}
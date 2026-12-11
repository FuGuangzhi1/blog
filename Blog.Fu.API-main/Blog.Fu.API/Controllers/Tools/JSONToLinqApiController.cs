using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/jsonToLinq")]
[Anonymity]
public sealed class JSONToLinqApiController(JSONToLinqController service) : ControllerBase
{
/// <summary>
/// 获取 SQL 条件
/// </summary>
[HttpGet("getSQLWhere")]
public IActionResult GetSQLWhere() => service.GetSQLWhere();

}

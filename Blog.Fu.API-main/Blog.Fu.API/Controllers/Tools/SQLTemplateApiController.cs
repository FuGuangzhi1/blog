using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/sQLTemplate")]
[Anonymity]
public sealed class SQLTemplateApiController(SQLTemplate service) : ControllerBase
{
[HttpGet("getSQL")]
public string GetSQL(string? storedProcedureName, string? option) => service.GetSQL(storedProcedureName, option);

}
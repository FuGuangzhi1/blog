using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/sqlTemplate")]
// 修改人：fgz
// 修改时间：2026-12-08 11:00
// 修改内容：SQL 模板生成器会拼接调用方传入的表名/选项，不应匿名开放；改为仅管理员可用。
[Role("主角")]
public sealed class SQLTemplateApiController(SQLTemplate service) : ControllerBase
{
/// <summary>
/// 获取SQL
/// </summary>
[HttpGet("getSQL")]
public string GetSQL(string? storedProcedureName, string? option) => service.GetSQL(storedProcedureName, option);

}

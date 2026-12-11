using Blog.Fu.Entities.DomainModels.Ip;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/managementIP")]
[Role("主角")]
public sealed class ManagementIPApiController(ManagementIPService service) : BaseAutoApiController<ManagementIP>(service)
{
/// <summary>
/// 查询管理IP
/// </summary>
[HttpGet("queryManagementIP")]
public Task<IActionResult> QueryManagementIPAsync(
        string? jsonWhere,
        Guid? managementIPTypeID
    ) => service.QueryManagementIPAsync(jsonWhere, managementIPTypeID);

}

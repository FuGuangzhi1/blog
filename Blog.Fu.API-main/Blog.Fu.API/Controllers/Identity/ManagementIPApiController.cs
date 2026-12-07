using Blog.Fu.Entities.DomainModels.Ip;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/managementIP")]
[Role("主角")]
public sealed class ManagementIPApiController(ManagementIPService service) : BaseAutoApiController<ManagementIP>(service)
{
[HttpGet("queryManagementIP")]
public Task<IActionResult> QueryManagementIPAsync(
        string? jsonWhere,
        Guid? managementIPTypeID
    ) => service.QueryManagementIPAsync(jsonWhere, managementIPTypeID);

}
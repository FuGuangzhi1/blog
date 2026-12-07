using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/roleResource")]
[Role("主角")]
public sealed class RoleResourceApiController(RoleResourceService service) : ControllerBase
{
[HttpGet("getRoleResourceIds")]
public Task<IActionResult> GetRoleResourceIdsAsync(Guid roleID) => service.GetRoleResourceIdsAsync(roleID);

[HttpPost("saveRoleResources")]
public Task<IActionResult> SaveRoleResourcesAsync([FromBody]RoleResourceSaveDto dto) => service.SaveRoleResourcesAsync(dto);

}
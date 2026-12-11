using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/roleResource")]
[Role("主角")]
public sealed class RoleResourceApiController(RoleResourceService service) : ControllerBase
{
/// <summary>
/// 获取角色资源 ID
/// </summary>
[HttpGet("getRoleResourceIds")]
public Task<IActionResult> GetRoleResourceIdsAsync(Guid roleID) => service.GetRoleResourceIdsAsync(roleID);

/// <summary>
/// 保存角色资源
/// </summary>
[HttpPost("saveRoleResources")]
public Task<IActionResult> SaveRoleResourcesAsync([FromBody]RoleResourceSaveDto dto) => service.SaveRoleResourcesAsync(dto);

}

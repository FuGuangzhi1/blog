using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Admin;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/role")]
[Role("主角")]
public sealed class RoleApiController(RoleService service) : BaseAutoApiController<Role>(service)
{
[HttpGet("getRoleUsers")]
public Task<IActionResult> GetRoleUsersAsync(Guid roleId) => service.GetRoleUsersAsync(roleId);

[HttpGet("getRoleAccessControls")]
public Task<IActionResult> GetRoleAccessControlsAsync(Guid roleId) => service.GetRoleAccessControlsAsync(roleId);

[HttpPut("updateRoleAccessControls")]
public Task<IActionResult> UpdateRoleAccessControlsAsync([FromBody]SetRoleAccessControlsDto dto) => service.UpdateRoleAccessControlsAsync(dto);

[HttpGet("getAccessControlList")]
public Task<IActionResult> GetAccessControlListAsync() => service.GetAccessControlListAsync();

}
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Admin;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/role")]
[Role("主角")]
public sealed class RoleApiController(RoleService service) : BaseAutoApiController<Role>(service)
{
/// <summary>
/// 获取角色Users
/// </summary>
[HttpGet("getRoleUsers")]
public Task<IActionResult> GetRoleUsersAsync(Guid roleId) => service.GetRoleUsersAsync(roleId);

/// <summary>
/// 获取角色访问控制
/// </summary>
[HttpGet("getRoleAccessControls")]
public Task<IActionResult> GetRoleAccessControlsAsync(Guid roleId) => service.GetRoleAccessControlsAsync(roleId);

/// <summary>
/// 更新角色访问控制
/// </summary>
[HttpPut("updateRoleAccessControls")]
public Task<IActionResult> UpdateRoleAccessControlsAsync([FromBody]SetRoleAccessControlsDto dto) => service.UpdateRoleAccessControlsAsync(dto);

/// <summary>
/// 获取访问控制列表
/// </summary>
[HttpGet("getAccessControlList")]
public Task<IActionResult> GetAccessControlListAsync() => service.GetAccessControlListAsync();

}

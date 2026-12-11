using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Account;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/user")]
[Role("主角")]
public sealed class UserApiController(UserService service) : BaseAutoApiController<User>(service)
{
/// <summary>
/// 获取用户列表
/// </summary>
[HttpGet("getUserList")]
public Task<IActionResult> GetUserListAsync(int page = 1, int size = 20, string? keyword = null) => service.GetUserListAsync(page, size, keyword);

/// <summary>
/// 获取用户详情
/// </summary>
[HttpGet("getUserDetail")]
public Task<IActionResult> GetUserDetailAsync(Guid id) => service.GetUserDetailAsync(id);

/// <summary>
/// 重置密码
/// </summary>
[HttpPost("resetPassword")]
public Task<IActionResult> ResetPasswordAsync(Guid id, [FromBody]ResetPasswordDto dto) => service.ResetPasswordAsync(id, dto);

/// <summary>
/// 更新用户验证状态
/// </summary>
[HttpPut("updateUserVerified")]
public Task<IActionResult> UpdateUserVerifiedAsync(Guid id, bool isVerified) => service.UpdateUserVerifiedAsync(id, isVerified);

/// <summary>
/// 获取用户角色
/// </summary>
[HttpGet("getUserRoles")]
public Task<IActionResult> GetUserRolesAsync(Guid id) => service.GetUserRolesAsync(id);

/// <summary>
/// 更新用户角色
/// </summary>
[HttpPut("updateUserRoles")]
public Task<IActionResult> UpdateUserRolesAsync([FromBody]SetUserRolesDto dto) => service.UpdateUserRolesAsync(dto);

}

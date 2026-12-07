using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Account;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/user")]
[Role("主角")]
public sealed class UserApiController(UserService service) : BaseAutoApiController<User>(service)
{
[HttpGet("getUserList")]
public Task<IActionResult> GetUserListAsync(int page = 1, int size = 20, string? keyword = null) => service.GetUserListAsync(page, size, keyword);

[HttpGet("getUserDetail")]
public Task<IActionResult> GetUserDetailAsync(Guid id) => service.GetUserDetailAsync(id);

[HttpPost("resetPassword")]
public Task<IActionResult> ResetPasswordAsync(Guid id, [FromBody]ResetPasswordDto dto) => service.ResetPasswordAsync(id, dto);

[HttpPut("updateUserVerified")]
public Task<IActionResult> UpdateUserVerifiedAsync(Guid id, bool isVerified) => service.UpdateUserVerifiedAsync(id, isVerified);

[HttpGet("getUserRoles")]
public Task<IActionResult> GetUserRolesAsync(Guid id) => service.GetUserRolesAsync(id);

[HttpPut("updateUserRoles")]
public Task<IActionResult> UpdateUserRolesAsync([FromBody]SetUserRolesDto dto) => service.UpdateUserRolesAsync(dto);

}
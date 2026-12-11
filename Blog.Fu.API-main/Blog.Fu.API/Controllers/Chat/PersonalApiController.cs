using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/personal")]
public sealed class PersonalApiController(PersonalService service) : ControllerBase
{
/// <summary>
/// 获取个人资料
/// </summary>
[HttpGet("getProfile")]
public Task<IActionResult> GetProfileAsync() => service.GetProfileAsync();

/// <summary>
/// 上传Avatar
/// </summary>
[HttpPost("uploadAvatar")]
public Task<IActionResult> UploadAvatarAsync(IFormFile file) => service.UploadAvatarAsync(file);

/// <summary>
/// 更新个人资料
/// </summary>
[HttpPut("updateProfile")]
public Task<IActionResult> UpdateProfileAsync([FromBody]UpdateProfileDto dto) => service.UpdateProfileAsync(dto);

/// <summary>
/// 修改密码
/// </summary>
[HttpPost("changePassword")]
public Task<IActionResult> ChangePasswordAsync([FromBody]ChangePasswordDto dto) => service.ChangePasswordAsync(dto);

}

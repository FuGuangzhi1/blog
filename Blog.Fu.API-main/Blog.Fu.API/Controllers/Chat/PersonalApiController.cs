using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/personal")]
public sealed class PersonalApiController(PersonalService service) : ControllerBase
{
[HttpGet("getProfile")]
public Task<IActionResult> GetProfileAsync() => service.GetProfileAsync();

[HttpPost("uploadAvatar")]
public Task<IActionResult> UploadAvatarAsync(IFormFile file) => service.UploadAvatarAsync(file);

[HttpPut("updateProfile")]
public Task<IActionResult> UpdateProfileAsync([FromBody]UpdateProfileDto dto) => service.UpdateProfileAsync(dto);

[HttpPost("changePassword")]
public Task<IActionResult> ChangePasswordAsync([FromBody]ChangePasswordDto dto) => service.ChangePasswordAsync(dto);

}
using Blog.Fu.Entities.DtoModels.Ai;
using Blog.Fu.API.Services.AI;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/aiSetting")]
[Role("主角")]
public sealed class AiSettingApiController(AiSettingService service) : ControllerBase
{
[HttpGet("getSetting")]
public Task<IActionResult> GetSettingAsync() => service.GetSettingAsync();

[HttpPost("saveSetting")]
public Task<IActionResult> SaveSettingAsync([FromBody]AiSettingDto dto) => service.SaveSettingAsync(dto);

[HttpPost("testConnection")]
public Task<IActionResult> TestConnectionAsync() => service.TestConnectionAsync();

}
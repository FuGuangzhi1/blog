using Blog.Fu.Entities.DtoModels.Ai;
using Blog.Fu.API.Services.AI;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/aiSetting")]
[Role("主角")]
public sealed class AiSettingApiController(AiSettingService service) : ControllerBase
{
/// <summary>
/// 获取 AI 设置
/// </summary>
[HttpGet("getSetting")]
public Task<IActionResult> GetSettingAsync() => service.GetSettingAsync();

/// <summary>
/// 保存 AI 设置
/// </summary>
[HttpPost("saveSetting")]
public Task<IActionResult> SaveSettingAsync([FromBody]AiSettingDto dto) => service.SaveSettingAsync(dto);

/// <summary>
/// 测试 AI 连接
/// </summary>
[HttpPost("testConnection")]
public Task<IActionResult> TestConnectionAsync() => service.TestConnectionAsync();

}

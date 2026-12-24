using Blog.Fu.API.Services.Infrastructure;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/systemStatus")]
[Role("主角")]
public sealed class SystemStatusApiController(SystemStatusService service) : ControllerBase
{
    /// <summary>
    /// 获取系统运行状态
    /// </summary>
    [HttpGet("getStatus")]
    public Task<IActionResult> GetStatusAsync() => service.GetStatusAsync();
}

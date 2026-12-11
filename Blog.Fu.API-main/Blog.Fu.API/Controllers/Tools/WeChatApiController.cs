using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/weChat")]
public sealed class WeChatApiController(WeChatService service) : ControllerBase
{
[Anonymity]
// 修改人：fgz
// 修改时间：2026-12-08 11:00
// 修改内容：匿名登录端点补 IP 限流，降低 code/secret 被批量尝试的风险。
/// <summary>
/// We聊天登录
/// </summary>
[Throttle(20, 60)]
[HttpPost("weChatLogin")]
public Task<IActionResult> WeChatLogin(string code) => service.WeChatLogin(code);

/// <summary>
/// 发送
/// </summary>
[Role("主角")]
[HttpPost("send")]
public void Send() => service.Send();

}

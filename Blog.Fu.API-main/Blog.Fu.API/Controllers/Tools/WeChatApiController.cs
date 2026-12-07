using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/weChat")]
public sealed class WeChatApiController(WeChatService service) : ControllerBase
{
[Anonymity]
[HttpPost("weChatLogin")]
public Task<IActionResult> WeChatLogin(string code) => service.WeChatLogin(code);

[Role("主角")]
[HttpPost("send")]
public void Send() => service.Send();

}
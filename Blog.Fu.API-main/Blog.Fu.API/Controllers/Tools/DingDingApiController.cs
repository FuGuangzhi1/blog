using Newtonsoft.Json.Linq;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/dingDing")]
[Role("主角")]
public sealed class DingDingApiController(DingDingService service) : ControllerBase
{
[Obsolete]
[HttpPost("callBack")]
public Task<dynamic> CallBackAsync([FromQuery(Name = "msg_signature")] string msgSignature,
        [FromQuery(Name = "timestamp")] string timeStamp,
        [FromQuery(Name = "nonce")] string nonce,
        [FromBody] JObject body) => service.CallBackAsync(msgSignature, timeStamp, nonce, body);

}
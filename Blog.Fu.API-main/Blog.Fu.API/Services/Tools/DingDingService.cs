using Blog.Fu.API.Utilities.DingDing;
using Blog.Fu.API.Utilities.ExceptionClass;
using Blog.Fu.EFCore.Repository;
using Newtonsoft.Json.Linq;
using static Blog.Fu.API.Interfaces.ILogInterface;
namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。


/// <summary>
/// 
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="logInterface"></param>
// <param name="configuration"></param>
// <param name="clientFactory"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:34
// 修改内容：该服务提供用户/角色/字典等管理能力，原来只要求登录即可调用，任何普通账号都能增删改；
//           补上“主角”角色校验。
public class DingDingService(BlogDBContext dBContext
      //,IConfiguration configuration,
      , IHttpContextAccessor httpContextAccessor
    , ILogInterface logInterface
    ) : EFCoreRepository(dBContext), IAutoApi
{
    private string _aeskey = "vayomaHxjilhbJpcJBhaoLmvGc2CoME99H84xK1rNtb";
    private string _token = "MpLLeaIF7ehsYD57LPGla8pI9SWlH";


    /// <summary>
    /// 钉钉注册的回调地址
    /// </summary>
    /// <param name="msgSignature"></param>
    /// <param name="timeStamp"></param>
    /// <param name="nonce"></param>
    /// <param name="body"></param>
    /// <returns></returns>
    [Obsolete]
    public async Task<dynamic> CallBackAsync([FromQuery(Name = "msg_signature")] string msgSignature,
        [FromQuery(Name = "timestamp")] string timeStamp,
        [FromQuery(Name = "nonce")] string nonce,
JObject body)
    {
        //接收encrypt参数
        string encrypt = body["encrypt"]?.ToString() ?? throw new MyFormatException("参数错误");
        //应用签名Token
        string corpId = "dingf9ef92d11a8e0c37";

        DingTalkEncryptor dingTalkEncryptor = new(_token, _aeskey, corpId);
        var json = dingTalkEncryptor.getDecryptMsg(msgSignature, timeStamp, nonce, encrypt);
        await logInterface.WriteLogAsync(LogType.Info, json);
        var http = httpContextAccessor.HttpContext ?? throw new MyFormatException("重试");
        http.Response.ContentType = "application/json;charset=utf-8";
        return json;
    }

}

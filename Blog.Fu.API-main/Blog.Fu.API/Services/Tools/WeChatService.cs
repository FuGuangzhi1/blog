using Blog.Fu.API.Utilities.WxWorkRobot;
using Blog.Fu.EFCore.Repository;

using System.Text.Json;

namespace Blog.Fu.API.Services;
[NonController]

/// <summary>
/// 
/// </summary>
/// <param name="dBContext"></param>
/// <param name="configuration"></param>
/// <param name="clientFactory"></param>
// 修改人：fgz
// 修改时间：2026-12-03 18:30
// 修改内容：原来整类 [Anonymity]，Send 也能被匿名调用向企业微信群发消息；
//           改为仅小程序登录方法匿名，消息发送需要“主角”角色，webhook key 改为读配置。
public sealed class WeChatService(BlogDBContext dBContext,
                           IConfiguration configuration,
                           IHttpClientFactory clientFactory) : EFCoreRepository(dBContext), IAutoApi
{

    /// <summary>
    /// Login 
    /// </summary>
    /// <returns></returns>
    // 修改人：fgz
    // 修改时间：2026-12-08 11:00
    // 修改内容：不再把微信原始响应（含 session_key）直接返回前端，只回传 openid/unionid；
    //           对 code/appid/secret 做 URL 编码，并处理 HTTP 失败与非 JSON 响应。
    //           注意：[Anonymity] 是 MVC 过滤器，标在服务方法上不生效，匿名声明保留在 WeChatApiController 上。
    public async Task<IActionResult> WeChatLogin(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Warning(message: "缺少微信登录 code", state: 400);
        }

        // 修改人：fgz
        // 修改时间：2026-12-10 17:25
        // 修改内容：修正历史拼写 HondsomeMiniProgram，优先读取 HandsomeMiniProgram，并兼容旧键。
        IConfigurationSection miniProgramConfig = configuration.GetSection("HandsomeMiniProgram");
        if (!miniProgramConfig.Exists())
        {
            miniProgramConfig = configuration.GetSection("HondsomeMiniProgram");
        }
        string appId = miniProgramConfig.GetSection("appid").Value ?? string.Empty;
        string secret = miniProgramConfig.GetSection("secret").Value ?? string.Empty;
        if (string.IsNullOrWhiteSpace(appId) || string.IsNullOrWhiteSpace(secret))
        {
            return Warning(message: "微信小程序登录未配置", state: 500);
        }

        string weChatLoginUrl =
            $"https://api.weixin.qq.com/sns/jscode2session?appid={Uri.EscapeDataString(appId)}&secret={Uri.EscapeDataString(secret)}&js_code={Uri.EscapeDataString(code)}&grant_type=authorization_code";
        HttpClient http = clientFactory.CreateClient();
        using HttpResponseMessage responseMessage = await http.GetAsync(weChatLoginUrl);
        if (!responseMessage.IsSuccessStatusCode)
        {
            return Warning(message: "微信登录服务暂不可用", state: 502);
        }

        string result = await responseMessage.Content.ReadAsStringAsync();
        try
        {
            using JsonDocument document = JsonDocument.Parse(result);
            JsonElement root = document.RootElement;
            int errorCode = root.TryGetProperty("errcode", out JsonElement errorCodeElement)
                ? errorCodeElement.GetInt32()
                : 0;
            string? errorMessage = root.TryGetProperty("errmsg", out JsonElement errorMessageElement)
                ? errorMessageElement.GetString()
                : null;
            string? openId = root.TryGetProperty("openid", out JsonElement openIdElement)
                ? openIdElement.GetString()
                : null;
            string? unionId = root.TryGetProperty("unionid", out JsonElement unionIdElement)
                ? unionIdElement.GetString()
                : null;

            if (errorCode != 0 || string.IsNullOrWhiteSpace(openId))
            {
                return Warning(message: string.IsNullOrWhiteSpace(errorMessage) ? "微信登录失败" : errorMessage, state: 400);
            }

            return Success(data: new { openId, unionId });
        }
        catch (JsonException)
        {
            return Warning(message: "微信登录服务返回异常", state: 502);
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public void Send()
    {
        string? key = configuration.GetSection("WeChat:WorkRobotKey").Value;
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        string url = $"https://qyapi.weixin.qq.com/cgi-bin/webhook/send?key={Uri.EscapeDataString(key)}";
        var wxWorkBotClient = WxWorkBotClient.WithUrl(url);
        wxWorkBotClient.SendText("测试");
    }
}

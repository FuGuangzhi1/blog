using Blog.Fu.API.Utilities.WxWorkRobot;
using Blog.Fu.EFCore.Repository;


namespace Blog.Fu.API.Services.API;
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
    [Anonymity]
    public async Task<IActionResult> WeChatLogin(string code)
    {
        IConfigurationSection hondsomeMiniProgramConfig = configuration.GetSection("HondsomeMiniProgram");
        string weChatLoginUrl = $"https://api.weixin.qq.com/sns/jscode2session?appid={hondsomeMiniProgramConfig.GetSection("appid").Value}&secret={hondsomeMiniProgramConfig.GetSection("secret").Value}&js_code={code}&grant_type=authorization_code";
        HttpClient http = clientFactory.CreateClient();
        HttpResponseMessage responseMessage = await http.GetAsync(weChatLoginUrl);
        string result = await responseMessage.Content.ReadAsStringAsync();
        return Succee(result);
    }
    /// <summary>
    /// 
    /// </summary>
    [Role("主角")]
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

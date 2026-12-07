using Newtonsoft.Json;

namespace Blog.Fu.API.Utilities.WxWorkRobot.Models;

/// <summary>
/// 综合消息体
/// </summary>
[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
internal class SendMsgDto
{
    /// <summary>
    /// 消息类型
    /// </summary>
    public string? Msgtype { get; set; }


    /// <summary>
    /// markdown类型消息
    /// </summary>
    public MarkdownMessage? Markdown { get; set; }

    /// <summary>
    /// 文本类型消息
    /// </summary>
    public TextMessage? Text { get; set; }
}

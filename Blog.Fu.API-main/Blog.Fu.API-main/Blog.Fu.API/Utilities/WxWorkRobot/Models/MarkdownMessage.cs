using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Blog.Fu.API.Utilities.WxWorkRobot.Models;

/// <summary>
/// Markdown消息
/// </summary>
[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
internal class MarkdownMessage
{
    /// <summary>
    /// 文本内容，最长不超过2048个字节，必须是utf8编码
    /// </summary>
    public string? Content { get; set; }
}

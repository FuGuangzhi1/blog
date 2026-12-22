using System.Security.Cryptography;

namespace Blog.Fu.API.Utilities;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：访客标识、来源与设备解析工具。只保存 IP/UA 哈希与来源主机名，不落地原始 IP。
/// <summary>
/// 访客与访问来源解析
/// </summary>
public static class VisitorKeyHelper
{
    /// <summary>
    /// 生成访客标识：登录用户固定为 u:用户ID，匿名访问为 IP + UA 的 SHA256 前缀
    /// </summary>
    /// <param name="context">当前 HTTP 上下文</param>
    public static string GetVisitorKey(HttpContext context)
    {
        Guid userId = context.GetUserId();
        if (userId != Guid.Empty)
        {
            return "u:" + userId.ToString("N");
        }

        string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        string userAgent = context.Request.Headers.UserAgent.ToString();
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(ip + "|" + userAgent));
        return "a:" + Convert.ToHexString(hash)[..32];
    }

    /// <summary>
    /// 根据 User-Agent 粗略识别设备类型
    /// </summary>
    public static string GetDevice(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
        {
            return "desktop";
        }

        string ua = userAgent.ToLowerInvariant();
        if (ua.Contains("bot") || ua.Contains("spider") || ua.Contains("crawler") || ua.Contains("slurp"))
        {
            return "bot";
        }
        if (ua.Contains("ipad") || ua.Contains("tablet"))
        {
            return "tablet";
        }
        if (ua.Contains("mobile") || ua.Contains("android") || ua.Contains("iphone"))
        {
            return "mobile";
        }
        return "desktop";
    }

    /// <summary>
    /// 解析来源站点：空来源或同站来源统一记为 direct
    /// </summary>
    public static string GetReferrerHost(string? referrer, string? currentHost)
    {
        if (string.IsNullOrWhiteSpace(referrer)
            || !Uri.TryCreate(referrer, UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return "direct";
        }

        if (!string.IsNullOrWhiteSpace(currentHost)
            && string.Equals(uri.Host, currentHost, StringComparison.OrdinalIgnoreCase))
        {
            return "direct";
        }

        string host = uri.Host.Length > 200 ? uri.Host[..200] : uri.Host;
        return string.IsNullOrWhiteSpace(host) ? "direct" : host;
    }
}

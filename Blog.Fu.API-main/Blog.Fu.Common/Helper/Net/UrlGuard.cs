using System.Net;
using System.Net.Sockets;

namespace Blog.Fu.Common.Helper.Net;

// 新增人：fgz
// 新增时间：2026-12-03 17:55
// 新增内容：新增出站 URL 校验，拒绝非 http/https 以及回环、内网、链路本地、云元数据地址，用于收敛 SSRF 风险。
/// <summary>
/// 出站请求地址校验
/// </summary>
public static class OutboundUrlGuard
{
    /// <summary>
    /// 判断 URL 是否允许服务端主动请求
    /// </summary>
    /// <param name="url"></param>
    /// <param name="reason"></param>
    /// <returns></returns>
    public static bool IsAllowed(string? url, out string reason)
    {
        reason = string.Empty;
        if (string.IsNullOrWhiteSpace(url)
            || !Uri.TryCreate(url, UriKind.Absolute, out Uri? uri))
        {
            reason = "URL 格式不正确";
            return false;
        }

        if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
        {
            reason = "只允许 http/https";
            return false;
        }

        if (uri.IsLoopback)
        {
            reason = "不允许访问回环地址";
            return false;
        }

        string host = uri.DnsSafeHost;
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".local", StringComparison.OrdinalIgnoreCase)
            || host.EndsWith(".internal", StringComparison.OrdinalIgnoreCase))
        {
            reason = "不允许访问本地域名";
            return false;
        }

        if (IPAddress.TryParse(host, out IPAddress? literal))
        {
            if (IsPrivate(literal))
            {
                reason = "不允许访问内网或保留地址";
                return false;
            }
            return true;
        }

        IPAddress[] addresses;
        try
        {
            addresses = Dns.GetHostAddresses(host);
        }
        catch (SocketException)
        {
            reason = "域名解析失败";
            return false;
        }

        if (addresses.Length == 0 || addresses.Any(IsPrivate))
        {
            reason = "不允许访问内网或保留地址";
            return false;
        }

        return true;
    }

    private static bool IsPrivate(IPAddress address)
    {
        if (address.IsIPv4MappedToIPv6)
        {
            address = address.MapToIPv4();
        }

        if (IPAddress.IsLoopback(address)
            || address.Equals(IPAddress.Any)
            || address.Equals(IPAddress.IPv6Any))
        {
            return true;
        }

        if (address.AddressFamily == AddressFamily.InterNetworkV6)
        {
            byte[] v6 = address.GetAddressBytes();
            // fc00::/7 唯一本地地址，fe80::/10 链路本地地址
            return (v6[0] & 0xFE) == 0xFC || (v6[0] == 0xFE && (v6[1] & 0xC0) == 0x80);
        }

        byte[] bytes = address.GetAddressBytes();
        return bytes[0] switch
        {
            0 => true,                              // 0.0.0.0/8
            10 => true,                             // 10.0.0.0/8
            127 => true,                            // 127.0.0.0/8
            169 when bytes[1] == 254 => true,       // 169.254.0.0/16 含云元数据 169.254.169.254
            172 when bytes[1] >= 16 && bytes[1] <= 31 => true, // 172.16.0.0/12
            192 when bytes[1] == 168 => true,       // 192.168.0.0/16
            100 when bytes[1] >= 64 && bytes[1] <= 127 => true, // 100.64.0.0/10 运营商级 NAT
            _ => false
        };
    }
}

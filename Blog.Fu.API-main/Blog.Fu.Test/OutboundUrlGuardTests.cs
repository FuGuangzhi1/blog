using Blog.Fu.Common.Helper.Net;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test;

// 新增人：fgz
// 新增时间：2026-12-03 19:24
// 新增内容：出站 URL 校验的回归测试，确保内网、回环、云元数据地址被拦截。
[TestClass]
public sealed class OutboundUrlGuardTests
{
    [DataTestMethod]
    [DataRow("https://8.8.8.8/dns-query")]
    [DataRow("http://1.1.1.1/")]
    public void IsAllowed_PublicIp_ReturnsTrue(string url)
    {
        Assert.IsTrue(OutboundUrlGuard.IsAllowed(url, out string reason), reason);
    }

    [DataTestMethod]
    [DataRow("http://127.0.0.1:8080/")]
    [DataRow("http://10.0.0.5/")]
    [DataRow("http://172.16.0.1/")]
    [DataRow("http://172.31.255.255/")]
    [DataRow("http://192.168.1.1/")]
    [DataRow("http://169.254.169.254/latest/meta-data/")]
    [DataRow("http://100.64.0.1/")]
    [DataRow("http://0.0.0.0/")]
    [DataRow("http://[::1]/")]
    [DataRow("http://localhost/")]
    [DataRow("http://foo.local/")]
    [DataRow("http://foo.internal/")]
    public void IsAllowed_PrivateAddress_ReturnsFalse(string url)
    {
        Assert.IsFalse(OutboundUrlGuard.IsAllowed(url, out string reason));
        Assert.IsFalse(string.IsNullOrWhiteSpace(reason));
    }

    [DataTestMethod]
    [DataRow("ftp://8.8.8.8/file")]
    [DataRow("file:///C:/Windows/win.ini")]
    [DataRow("javascript:alert(1)")]
    [DataRow("not-a-url")]
    [DataRow("")]
    [DataRow(null)]
    public void IsAllowed_NonHttpOrInvalid_ReturnsFalse(string? url)
    {
        Assert.IsFalse(OutboundUrlGuard.IsAllowed(url, out _));
    }
}

using System.Net;

using Blog.Fu.Test.Integration;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Integration;

// 新增人：fgz
// 新增时间：2026-12-25 09:30
// 新增内容：验证 SignalR 聊天 Hub 在 api/v1 版本路由下可正常协商，且旧 api 路径仍兼容、未登录拒绝连接。
[TestClass]
public sealed class ChatHubIntegrationTests
{
    [TestMethod]
    public async Task ChatHub_Negotiate_RequiresAuth_AndSupportsV1AndLegacyRoutes()
    {
        using ApiFactory factory = new();
        using HttpClient anonymous = factory.CreateClient();
        using HttpResponseMessage anonymousResponse = await anonymous.PostAsync(
            "/api/v1/hub/negotiate?negotiateVersion=1", null);
        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        using HttpClient admin = factory.CreateClientWithToken(factory.GetAdminId());
        using HttpResponseMessage v1Response = await admin.PostAsync(
            "/api/v1/hub/negotiate?negotiateVersion=1", null);
        Assert.AreEqual(HttpStatusCode.OK, v1Response.StatusCode, await v1Response.Content.ReadAsStringAsync());

        using HttpResponseMessage legacyResponse = await admin.PostAsync(
            "/api/hub/negotiate?negotiateVersion=1", null);
        Assert.AreEqual(HttpStatusCode.OK, legacyResponse.StatusCode, await legacyResponse.Content.ReadAsStringAsync());
    }
}

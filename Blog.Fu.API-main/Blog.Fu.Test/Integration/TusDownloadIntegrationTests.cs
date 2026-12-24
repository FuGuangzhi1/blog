using System.Net;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Integration;

// 新增人：fgz
// 新增时间：2026-12-24 18:20
// 新增内容：验证 Tus 文件下载接口需要登录，且非法（非 GUID）fileId 直接返回 404。
[TestClass]
public sealed class TusDownloadIntegrationTests
{
    [TestMethod]
    public async Task DownloadFile_RequiresAuth_AndRejectsMalformedFileId()
    {
        using ApiFactory factory = new();
        using HttpClient anonymous = factory.CreateClient();
        using HttpResponseMessage anonymousResponse = await anonymous.GetAsync("/files/not-a-guid");
        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);

        using HttpClient admin = factory.CreateClientWithToken(factory.GetAdminId());
        using HttpResponseMessage invalidResponse = await admin.GetAsync("/files/not-a-guid");
        Assert.AreEqual(HttpStatusCode.NotFound, invalidResponse.StatusCode);
    }
}

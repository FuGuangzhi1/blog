using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Blog.Fu.API.Services.Tool;
using Blog.Fu.EFCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Integration;

// 新增人：fgz
// 新增时间：2026-12-04 11:45
// 新增内容：API 集成测试，覆盖匿名访问、鉴权、角色、文章 CRUD 与匿名评论。
[TestClass]
public sealed class ApiIntegrationTests
{
    private static ApiFactory _factory = null!;
    private static HttpClient _anonymous = null!;

    [ClassInitialize]
    public static async Task ClassInitialize(TestContext context)
    {
        _ = context;
        _factory = new ApiFactory();
        _anonymous = _factory.CreateClient();
        // 初始化数据库并写入演示数据（Test 环境开放该端点）
        using HttpResponseMessage response = await _anonymous.PostAsync("/dev/database/init", null);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _anonymous.Dispose();
        _factory.Dispose();
    }

    [TestMethod]
    public async Task Health_ReturnsOk()
    {
        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Get, "/health");
        Assert.AreEqual(HttpStatusCode.OK, status);
    }

    [TestMethod]
    public async Task ArticleList_Anonymous_ReturnsSeededArticles()
    {
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/article/getArticleList?page=1&size=10");

        Assert.AreEqual(HttpStatusCode.OK, status);
        Assert.AreEqual(JsonValueKind.Array, root.GetProperty("data").GetProperty("items").ValueKind);
        Assert.IsTrue(root.GetProperty("data").GetProperty("total").GetInt32() >= 5);
    }

    [TestMethod]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    [TestMethod]
    public async Task ProtectedEndpoint_WithLegacyBossKey_ReturnsUnauthorized()
    {
        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("AccessToken", "fgz");

        (HttpStatusCode status, _) = await SendAsync(client, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    [TestMethod]
    public async Task UserList_WithAdminToken_ReturnsOk()
    {
        using HttpClient client = _factory.CreateClientWithToken(_factory.GetAdminId());

        (HttpStatusCode status, JsonElement root) = await SendAsync(client, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.OK, status);
        Assert.AreEqual(JsonValueKind.Array, root.GetProperty("data").ValueKind);
    }

    [TestMethod]
    public async Task UserList_WithGuestToken_ReturnsForbidden()
    {
        using HttpClient client = _factory.CreateClientWithToken(ApiFactory.GuestId);

        (HttpStatusCode status, _) = await SendAsync(client, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.Forbidden, status);
    }

    [TestMethod]
    public async Task Article_AddEditRemove_WithAdminToken()
    {
        using HttpClient client = _factory.CreateClientWithToken(_factory.GetAdminId());

        (HttpStatusCode addStatus, JsonElement addRoot) = await SendAsync(client, HttpMethod.Post, "/api/article/addArticle", new
        {
            title = "集成测试文章",
            coverImg = "",
            content = "# 集成测试\n\n由集成测试创建。",
            articleTypeID = Guid.Empty
        });
        Assert.AreEqual(HttpStatusCode.OK, addStatus, addRoot.ToString());
        Guid id = addRoot.GetProperty("data").GetProperty("id").GetGuid();
        Assert.AreNotEqual(Guid.Empty, id);

        (HttpStatusCode detailStatus, JsonElement detailRoot) = await SendAsync(
            _anonymous, HttpMethod.Get, $"/api/article/getArticleDetail?id={id}");
        Assert.AreEqual(HttpStatusCode.OK, detailStatus);
        Assert.AreEqual("集成测试文章", detailRoot.GetProperty("data").GetProperty("title").GetString());

        (HttpStatusCode editStatus, _) = await SendAsync(client, HttpMethod.Put, "/api/article/editArticle", new
        {
            id,
            title = "集成测试文章（已修改）",
            coverImg = "",
            content = "updated",
            articleTypeID = Guid.Empty
        });
        Assert.AreEqual(HttpStatusCode.OK, editStatus);

        (HttpStatusCode removeStatus, _) = await SendAsync(
            client, HttpMethod.Delete, $"/api/article/removeArticle?id={id}");
        Assert.AreEqual(HttpStatusCode.OK, removeStatus);

        (HttpStatusCode afterDeleteStatus, _) = await SendAsync(
            _anonymous, HttpMethod.Get, $"/api/article/getArticleDetail?id={id}");
        Assert.AreEqual(HttpStatusCode.NotFound, afterDeleteStatus);
    }

    [TestMethod]
    public async Task Comment_AddAnonymous_AppearsInList()
    {
        (_, JsonElement listRoot) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/article/getArticleList?page=1&size=1");
        Guid articleId = listRoot.GetProperty("data").GetProperty("items")[0].GetProperty("id").GetGuid();

        (HttpStatusCode addStatus, _) = await SendAsync(_anonymous, HttpMethod.Post, "/api/comment/addComment", new
        {
            articleID = articleId,
            commentContent = "集成测试评论"
        });
        Assert.AreEqual(HttpStatusCode.OK, addStatus);

        (HttpStatusCode listStatus, JsonElement comments) = await SendAsync(
            _anonymous, HttpMethod.Get, $"/api/comment/getCommentList?articleId={articleId}&page=1&size=20");
        Assert.AreEqual(HttpStatusCode.OK, listStatus);
        string json = comments.ToString();
        Assert.IsTrue(json.Contains("集成测试评论"), json);
    }


    [TestMethod]
    public async Task RefreshToken_RotatesAndRejectsReuse()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        RefreshTokenService service = scope.ServiceProvider.GetRequiredService<RefreshTokenService>();
        (string rawToken, _) = await service.CreateAsync(_factory.GetAdminId(), "127.0.0.1");

        using HttpClient client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions { HandleCookies = false });
        using HttpRequestMessage first = new(HttpMethod.Post, "/api/account/refreshToken");
        first.Headers.Add("Cookie", $"refresh_token={rawToken}");
        using HttpResponseMessage firstResponse = await client.SendAsync(first);
        Assert.AreEqual(HttpStatusCode.OK, firstResponse.StatusCode, await firstResponse.Content.ReadAsStringAsync());
        string body = await firstResponse.Content.ReadAsStringAsync();
        Assert.IsTrue(body.Contains("accessToken"), body);

        using HttpRequestMessage reuse = new(HttpMethod.Post, "/api/account/refreshToken");
        reuse.Headers.Add("Cookie", $"refresh_token={rawToken}");
        using HttpResponseMessage reuseResponse = await client.SendAsync(reuse);
        Assert.AreEqual(HttpStatusCode.Unauthorized, reuseResponse.StatusCode);
    }

    private static async Task<(HttpStatusCode Status, JsonElement Root)> SendAsync(
        HttpClient client,
        HttpMethod method,
        string url,
        object? body = null)
    {
        using HttpRequestMessage request = new(method, url);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using HttpResponseMessage response = await client.SendAsync(request);
        string text = await response.Content.ReadAsStringAsync();
        JsonElement root = string.IsNullOrWhiteSpace(text)
            ? default
            : JsonDocument.Parse(text).RootElement.Clone();
        return (response.StatusCode, root);
    }
}

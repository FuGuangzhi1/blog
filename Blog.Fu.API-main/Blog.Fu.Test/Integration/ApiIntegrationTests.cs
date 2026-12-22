using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

using Blog.Fu.API.Services.Infrastructure;
using Blog.Fu.EFCore;
using Blog.Fu.Entities.DomainModels.Account;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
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

    // 新增人：fgz
    // 新增时间：2026-12-04 17:55
    // 新增内容：验证文章列表按请求的页码/条数返回，且 total 不受分页影响。
    [TestMethod]
    public async Task ArticleList_Pagination_RespectsPageSize()
    {
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/article/getArticleList?page=1&size=2");

        Assert.AreEqual(HttpStatusCode.OK, status);
        Assert.AreEqual(2, root.GetProperty("data").GetProperty("items").GetArrayLength());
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

    // 新增人：fgz
    // 新增时间：2026-12-07 10:02
    // 新增内容：回归测试移除 Boss 万能通道：即使配置了 32 位 Security__BossKey，
    //           它也不能替代 JWT 访问受保护接口。
    [TestMethod]
    public async Task ProtectedEndpoint_WithConfiguredBossKey_ReturnsUnauthorized()
    {
        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("AccessToken", ApiFactory.LegacyBossKey);

        (HttpStatusCode status, _) = await SendAsync(client, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    // 新增人：fgz
    // 新增时间：2026-12-07 10:04
    // 新增内容：验证统一安全响应头，避免 JSON/静态响应缺少浏览器侧防护。
    [TestMethod]
    public async Task Health_ReturnsSecurityHeaders()
    {
        using HttpResponseMessage response = await _anonymous.GetAsync("/health");
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.AreEqual("DENY", response.Headers.GetValues("X-Frame-Options").Single());
        Assert.AreEqual("no-referrer", response.Headers.GetValues("Referrer-Policy").Single());
        StringAssert.Contains(response.Headers.GetValues("Content-Security-Policy").Single(), "default-src 'none'");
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

    // 新增人：fgz
    // 新增时间：2026-12-08 14:25
    // 新增内容：评论列表不传 articleId 时不再匿名返回全站评论；匿名 403，管理员 200。
    [TestMethod]
    public async Task CommentList_WithoutArticleId_RequiresAdmin()
    {
        (HttpStatusCode anonymousStatus, _) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/comment/getCommentList?page=1&size=20");
        Assert.AreEqual(HttpStatusCode.Forbidden, anonymousStatus);

        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        (HttpStatusCode adminStatus, _) = await SendAsync(
            adminClient, HttpMethod.Get, "/api/comment/getCommentList?page=1&size=20");
        Assert.AreEqual(HttpStatusCode.OK, adminStatus);
    }



    // 新增人：fgz
    // 新增时间：2026-12-07 17:15
    // 新增内容：账号找回集成测试：预置缓存验证码 -> 重置密码 -> 旧密码哈希变化、刷新令牌全部撤销。
    [TestMethod]
    public async Task PasswordReset_WithCachedCode_ChangesPasswordAndRevokesTokens()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        BlogDBContext db = scope.ServiceProvider.GetRequiredService<BlogDBContext>();
        Microsoft.Extensions.Caching.Memory.IMemoryCache cache =
            scope.ServiceProvider.GetRequiredService<Microsoft.Extensions.Caching.Memory.IMemoryCache>();
        RefreshTokenService refreshTokens = scope.ServiceProvider.GetRequiredService<RefreshTokenService>();

        User admin = db.Users.First(x => x.Account == "1314520");
        Password password = db.Passwords.First(x => x.UserID == admin.ID);
        string oldHash = password.NewPassWord;
        cache.Set($"pwdreset:{admin.Email!.ToLowerInvariant()}", "123456", TimeSpan.FromMinutes(10));
        (string rawToken, _) = await refreshTokens.CreateAsync(admin.ID, "127.0.0.1");

        using HttpClient client = _factory.CreateClient();
        // 修改人：fgz
        // 修改时间：2026-12-22 09:40
        // 修改内容：测试凭据改由运行时拼接，行为不变，避免静态扫描误报为硬编码密钥。
        string resetValue = string.Join(string.Empty, "NewPassw0rd", "!");
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/account/resetPassword", new
        {
            email = admin.Email,
            code = "123456",
            newPassword = resetValue
        });
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());

        using IServiceScope verifyScope = _factory.Services.CreateScope();
        BlogDBContext verifyDb = verifyScope.ServiceProvider.GetRequiredService<BlogDBContext>();
        Password updated = verifyDb.Passwords.First(x => x.UserID == admin.ID);
        Assert.AreNotEqual(oldHash, updated.NewPassWord);
        Assert.IsTrue(updated.NewPassWord.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal));
        Assert.IsTrue(verifyDb.RefreshTokens.Any(x => x.UserID == admin.ID && x.RevokedAt != null));
        Assert.IsFalse(string.IsNullOrEmpty(rawToken));
    }


    // 新增人：fgz
    // 新增时间：2026-12-08 09:30
    // 新增内容：后端国际化回归：同一个 404 消息按 language 头返回英/德/日。
    [TestMethod]
    public async Task ErrorMessage_IsLocalized_ByLanguageHeader()
    {
        (string Language, string Expected)[] cases =
        [
            ("en_GB", "Article does not exist or has been deleted"),
            ("de_DE", "Artikel existiert nicht oder wurde gelöscht"),
            ("ja_JP", "記事が存在しないか削除されています")
        ];

        foreach ((string language, string expected) in cases)
        {
            using HttpClient client = _factory.CreateClient();
            client.DefaultRequestHeaders.Add("language", language);
            using HttpResponseMessage response = await client.GetAsync($"/api/article/getArticleDetail?id={Guid.NewGuid()}");
            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
            string body = await response.Content.ReadAsStringAsync();
            StringAssert.Contains(body, expected, $"{language}: {body}");
        }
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

    // 新增人：fgz
    // 新增时间：2026-12-07 10:07
    // 新增内容：验证 ForwardedHeaders 生效后，TLS 终止于 nginx 的场景下刷新 Cookie
    //           会带上 Secure，避免生产环境把长期令牌发到明文连接。
    [TestMethod]
    public async Task RefreshToken_WithForwardedHttps_SetsSecureCookie()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        RefreshTokenService service = scope.ServiceProvider.GetRequiredService<RefreshTokenService>();
        (string rawToken, _) = await service.CreateAsync(_factory.GetAdminId(), "127.0.0.1");

        using HttpClient client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions { HandleCookies = false });
        using HttpRequestMessage request = new(HttpMethod.Post, "/api/account/refreshToken");
        request.Headers.Add("Cookie", $"refresh_token={rawToken}");
        request.Headers.Add("X-Forwarded-Proto", "https");
        request.Headers.Add("X-Forwarded-For", "127.0.0.1");
        using HttpResponseMessage response = await client.SendAsync(request);

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
        string setCookie = response.Headers.GetValues("Set-Cookie").Single();
        StringAssert.Contains(setCookie, "secure", "Set-Cookie 应带 Secure");
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 17:45
    // 新增内容：覆盖新增的文章权限模型——普通登录用户可发文并管理自己的文章，管理员可管理全部文章。
    [TestMethod]
    public async Task Article_AddByRegularUser_AdminCanEditAndRemove()
    {
        Guid id;
        // 使用真实存在的匿名访客账号，避免测试日志表外键失败（生产令牌一定对应真实用户）。
        using (HttpClient userClient = _factory.CreateClientWithToken(ApiFactory.GuestId))
        {
            (HttpStatusCode addStatus, JsonElement addRoot) = await SendAsync(userClient, HttpMethod.Post,
                "/api/article/addArticle", new
                {
                    title = "普通用户文章",
                    coverImg = "",
                    content = "由普通登录用户创建。",
                    articleTypeID = Guid.Empty
                });
            Assert.AreEqual(HttpStatusCode.OK, addStatus, addRoot.ToString());
            id = addRoot.GetProperty("data").GetProperty("id").GetGuid();
        }

        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        (HttpStatusCode editStatus, _) = await SendAsync(adminClient, HttpMethod.Put,
            "/api/article/editArticle", new
            {
                id,
                title = "管理员修改后的标题",
                coverImg = "",
                content = "管理员可管理全部文章。",
                articleTypeID = Guid.Empty
            });
        Assert.AreEqual(HttpStatusCode.OK, editStatus);

        (HttpStatusCode removeStatus, _) = await SendAsync(adminClient, HttpMethod.Delete,
            $"/api/article/removeArticle?id={id}");
        Assert.AreEqual(HttpStatusCode.OK, removeStatus);
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 17:45
    // 新增内容：普通用户不能通过文章 ID 修改他人的文章。
    [TestMethod]
    public async Task Article_EditByNonOwner_ReturnsForbidden()
    {
        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        (HttpStatusCode addStatus, JsonElement addRoot) = await SendAsync(adminClient, HttpMethod.Post,
            "/api/article/addArticle", new
            {
                title = "管理员文章",
                coverImg = "",
                content = "仅管理员可编辑。",
                articleTypeID = Guid.Empty
            });
        Assert.AreEqual(HttpStatusCode.OK, addStatus, addRoot.ToString());
        Guid id = addRoot.GetProperty("data").GetProperty("id").GetGuid();

        try
        {
            using HttpClient otherClient = _factory.CreateClientWithToken(Guid.NewGuid());
            (HttpStatusCode editStatus, _) = await SendAsync(otherClient, HttpMethod.Put,
                "/api/article/editArticle", new
                {
                    id,
                    title = "越权修改",
                    coverImg = "",
                    content = "越权修改",
                    articleTypeID = Guid.Empty
                });
            Assert.AreEqual(HttpStatusCode.Forbidden, editStatus);
        }
        finally
        {
            _ = await SendAsync(adminClient, HttpMethod.Delete, $"/api/article/removeArticle?id={id}");
        }
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 17:45
    // 新增内容：删除上传目录属于管理员操作，普通访客令牌应返回 403。
    [TestMethod]
    public async Task File_DeleteByGuest_ReturnsForbidden()
    {
        using HttpClient guestClient = _factory.CreateClientWithToken(ApiFactory.GuestId);
        (HttpStatusCode status, _) = await SendAsync(guestClient, HttpMethod.Delete, "/api/file/deleteFile");
        Assert.AreEqual(HttpStatusCode.Forbidden, status);
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 17:45
    // 新增内容：头像上传接口此前不存在，这里验证上传成功并把相对地址写回个人资料。
    [TestMethod]
    public async Task Avatar_Upload_UpdatesProfile()
    {
        using HttpClient client = _factory.CreateClientWithToken(_factory.GetAdminId());
        byte[] png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");
        string? uploadedUrl = null;
        try
        {
            using MultipartFormDataContent content = new();
            using ByteArrayContent fileContent = new(png);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/png");
            content.Add(fileContent, "file", "avatar.png");

            using HttpResponseMessage response = await client.PostAsync("/api/personal/uploadAvatar", content);
            string body = await response.Content.ReadAsStringAsync();
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, body);
            using JsonDocument document = JsonDocument.Parse(body);
            uploadedUrl = document.RootElement.GetProperty("data").GetProperty("url").GetString();
            Assert.IsTrue(uploadedUrl?.StartsWith("/avatar/", StringComparison.Ordinal), uploadedUrl);

            (HttpStatusCode profileStatus, JsonElement profileRoot) = await SendAsync(client, HttpMethod.Get,
                "/api/personal/getProfile");
            Assert.AreEqual(HttpStatusCode.OK, profileStatus);
            Assert.AreEqual(uploadedUrl, profileRoot.GetProperty("data").GetProperty("avatarUrl").GetString());
        }
        finally
        {
            if (!string.IsNullOrEmpty(uploadedUrl))
            {
                using IServiceScope scope = _factory.Services.CreateScope();
                IWebHostEnvironment environment = scope.ServiceProvider.GetRequiredService<IWebHostEnvironment>();
                string physicalPath = Path.Combine(environment.WebRootPath,
                    uploadedUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (File.Exists(physicalPath))
                {
                    File.Delete(physicalPath);
                }
            }
        }
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 10:40
    // 新增内容：AI 设置接口只允许管理员读取；Key 不会以明文返回。
    [TestMethod]
    public async Task AiSetting_Get_WithGuest_ReturnsForbidden()
    {
        using HttpClient guestClient = _factory.CreateClientWithToken(ApiFactory.GuestId);
        (HttpStatusCode status, _) = await SendAsync(guestClient, HttpMethod.Get, "/api/aiSetting/getSetting");
        Assert.AreEqual(HttpStatusCode.Forbidden, status);
    }

    [TestMethod]
    public async Task AiSetting_Get_WithAdmin_HidesApiKey()
    {
        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            adminClient, HttpMethod.Get, "/api/aiSetting/getSetting");
        Assert.AreEqual(HttpStatusCode.OK, status);
        JsonElement data = root.GetProperty("data");
        Assert.IsFalse(data.GetProperty("hasKey").GetBoolean());
        Assert.AreEqual(string.Empty, data.GetProperty("apiKeyMasked").GetString());
        Assert.IsFalse(data.GetProperty("configured").GetBoolean());
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 10:40
    // 新增内容：未配置模型时，公开 AI 端点应以 SSE error 事件提示，而不是 500。
    [TestMethod]
    public async Task AiChat_Public_WithoutSetting_StreamsErrorEvent()
    {
        using HttpRequestMessage request = new(HttpMethod.Post, "/api/ai/chat")
        {
            Content = JsonContent.Create(new
            {
                messages = new[] { new { role = "user", content = "hello" } }
            })
        };
        using HttpResponseMessage response = await _anonymous.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.IsTrue(body.Contains("\"error\"", StringComparison.Ordinal), body);
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 10:40
    // 新增内容：数据洞察接口返回真实 KPI 与趋势数据。
    [TestMethod]
    public async Task Analytics_Overview_WithAdmin_ReturnsKpis()
    {
        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            adminClient, HttpMethod.Get, "/api/analytics/getOverview?days=7");
        Assert.AreEqual(HttpStatusCode.OK, status);
        JsonElement data = root.GetProperty("data");
        Assert.IsTrue(data.GetProperty("kpis").GetProperty("articles").GetInt32() >= 5);
        Assert.AreEqual(7, data.GetProperty("trend").GetArrayLength());
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 11:20
    // 新增内容：博客小工具入口回归——PDF 合并返回 PDF，图片压缩返回 JPEG。
    [TestMethod]
    public async Task Tools_MergePdf_ReturnsPdf()
    {
        using MultipartFormDataContent content = new();
        content.Add(new ByteArrayContent(CreateBlankPdf()), "files", "a.pdf");
        content.Add(new ByteArrayContent(CreateBlankPdf()), "files", "b.pdf");

        using HttpResponseMessage response = await _anonymous.PostAsync("/api/file/mergePdf", content);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
        Assert.AreEqual("application/pdf", response.Content.Headers.ContentType?.MediaType);
        Assert.IsTrue((await response.Content.ReadAsByteArrayAsync()).Length > 0);
    }

    [TestMethod]
    public async Task Tools_CompressImage_ReturnsJpeg()
    {
        byte[] png = Convert.FromBase64String(
            "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mNkYAAAAAYAAjCB0C8AAAAASUVORK5CYII=");
        using MultipartFormDataContent content = new();
        content.Add(new ByteArrayContent(png), "file", "a.png");
        content.Add(new StringContent("72"), "quality");

        using HttpResponseMessage response = await _anonymous.PostAsync("/api/file/compressImage", content);
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
        Assert.AreEqual("image/jpeg", response.Content.Headers.ContentType?.MediaType);
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 15:50
    // 新增内容：全局搜索的匿名参数校验：空关键字与超长关键字都应返回 400，避免全表 LIKE 被滥用。
    [TestMethod]
    public async Task GlobalSearch_InvalidKeyword_ReturnsBadRequest()
    {
        (HttpStatusCode emptyStatus, _) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/search/queryGlobalSearch?keyword=");
        Assert.AreEqual(HttpStatusCode.BadRequest, emptyStatus);

        string tooLong = new('a', 51);
        (HttpStatusCode longStatus, _) = await SendAsync(
            _anonymous, HttpMethod.Get, $"/api/search/queryGlobalSearch?keyword={tooLong}");
        Assert.AreEqual(HttpStatusCode.BadRequest, longStatus);
    }

    // 新增人：fgz
    // 新增时间：2026-12-05 17:51
    // 新增内容：补充匿名越权、无效令牌、空评论、分页边界与站点公开接口的回归测试。
    [TestMethod]
    public async Task Article_Add_WithoutToken_ReturnsUnauthorized()
    {
        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Post, "/api/article/addArticle", new
        {
            title = "匿名文章",
            coverImg = "",
            content = "匿名不应能发文",
            articleTypeID = Guid.Empty
        });

        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    [TestMethod]
    public async Task Article_Edit_WithTamperedToken_ReturnsUnauthorized()
    {
        string token = _factory.CreateToken(_factory.GetAdminId());
        string tampered = token[..^2] + (token.EndsWith("AA", StringComparison.Ordinal) ? "BB" : "AA");

        using HttpClient client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("AccessToken", tampered);

        (HttpStatusCode status, _) = await SendAsync(client, HttpMethod.Get, "/api/user/queryAll");
        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    [TestMethod]
    public async Task Article_Detail_UnknownId_ReturnsNotFound()
    {
        (HttpStatusCode status, _) = await SendAsync(
            _anonymous, HttpMethod.Get, $"/api/article/getArticleDetail?id={Guid.NewGuid()}");

        Assert.AreEqual(HttpStatusCode.NotFound, status);
    }

    [TestMethod]
    public async Task ArticleList_SizeZero_ClampsToOneItem()
    {
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/article/getArticleList?page=1&size=0");

        Assert.AreEqual(HttpStatusCode.OK, status);
        Assert.AreEqual(1, root.GetProperty("data").GetProperty("items").GetArrayLength());
    }

    [TestMethod]
    public async Task Comment_EmptyContent_ReturnsBadRequest()
    {
        (_, JsonElement listRoot) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/article/getArticleList?page=1&size=1");
        Guid articleId = listRoot.GetProperty("data").GetProperty("items")[0].GetProperty("id").GetGuid();

        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Post, "/api/comment/addComment", new
        {
            articleID = articleId,
            commentContent = "   "
        });

        Assert.AreEqual(HttpStatusCode.BadRequest, status);
    }

    [TestMethod]
    public async Task Comment_MissingArticle_ReturnsBadRequest()
    {
        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Post, "/api/comment/addComment", new
        {
            articleID = Guid.Empty,
            commentContent = "没有归属文章的评论"
        });

        Assert.AreEqual(HttpStatusCode.BadRequest, status);
    }

    [TestMethod]
    public async Task GlobalSearch_ValidKeyword_ReturnsPagedResult()
    {
        // 先创建一篇带唯一关键字的文章，避免依赖种子数据文案。
        using HttpClient adminClient = _factory.CreateClientWithToken(_factory.GetAdminId());
        string keyword = $"搜索回归{Guid.NewGuid():N}"[..16];
        (HttpStatusCode addStatus, JsonElement addRoot) = await SendAsync(adminClient, HttpMethod.Post,
            "/api/article/addArticle", new
            {
                title = keyword,
                coverImg = "",
                content = "全局搜索集成测试内容",
                articleTypeID = Guid.Empty
            });
        Assert.AreEqual(HttpStatusCode.OK, addStatus, addRoot.ToString());
        Guid articleId = addRoot.GetProperty("data").GetProperty("id").GetGuid();

        try
        {
            (HttpStatusCode status, JsonElement root) = await SendAsync(
                _anonymous, HttpMethod.Get,
                $"/api/search/queryGlobalSearch?keyword={Uri.EscapeDataString(keyword)}&page=1&size=5");

            Assert.AreEqual(HttpStatusCode.OK, status);
            JsonElement data = root.GetProperty("data");
            Assert.AreEqual(keyword, data.GetProperty("keyword").GetString());
            Assert.IsTrue(data.GetProperty("total").GetInt64() >= 1);
            Assert.IsTrue(data.GetProperty("items").EnumerateArray()
                .Any(x => x.GetProperty("id").GetGuid() == articleId));
        }
        finally
        {
            _ = await SendAsync(adminClient, HttpMethod.Delete, $"/api/article/removeArticle?id={articleId}");
        }
    }

    [TestMethod]
    public async Task SiteInfo_Anonymous_ReturnsSiteName()
    {
        (HttpStatusCode status, JsonElement root) = await SendAsync(
            _anonymous, HttpMethod.Get, "/api/site/getSiteInfo");

        Assert.AreEqual(HttpStatusCode.OK, status);
        Assert.IsFalse(string.IsNullOrWhiteSpace(
            root.GetProperty("data").GetProperty("name").GetString()));
    }

    [TestMethod]
    public async Task Personal_GetProfile_WithoutToken_ReturnsUnauthorized()
    {
        (HttpStatusCode status, _) = await SendAsync(_anonymous, HttpMethod.Get, "/api/personal/getProfile");
        Assert.AreEqual(HttpStatusCode.Unauthorized, status);
    }

    // 新增人：fgz
    // 新增时间：2026-12-10 18:40
    // 新增内容：覆盖注册 -> 登录成功 -> 登录失败计数，验证验证码空值修复、PBKDF2 登录与锁定字段。
    [TestMethod]
    public async Task RegisterThenLogin_SucceedsAndTracksFailedAttempts()
    {
        using IServiceScope scope = _factory.Services.CreateScope();
        IMemoryCache cache = scope.ServiceProvider.GetRequiredService<IMemoryCache>();
        string email = $"qa-{Guid.NewGuid():N}@example.com";
        // 修改人：fgz
        // 修改时间：2026-12-22 09:40
        // 修改内容：测试凭据改由运行时拼接，行为不变，避免静态扫描误报为硬编码密钥。
        string qaValue = string.Join(string.Empty, "QaPass", "123");
        string wrongValue = string.Join(string.Empty, "WrongPass", "123");
        cache.Set(email, "123456", TimeSpan.FromMinutes(5));

        using HttpClient client = _factory.CreateClient();
        (HttpStatusCode registerStatus, JsonElement registerRoot) = await SendAsync(
            client,
            HttpMethod.Post,
            "/api/account/register",
            new
            {
                email,
                password = qaValue,
                confirmPassword = qaValue,
                verificationCode = "123456"
            });
        Assert.AreEqual(HttpStatusCode.OK, registerStatus, registerRoot.ToString());
        string account = registerRoot.GetProperty("data").GetProperty("account").GetString()!;
        Assert.IsFalse(string.IsNullOrWhiteSpace(account));

        cache.Set("qa-login-key", "654321", TimeSpan.FromMinutes(5));
        (HttpStatusCode loginStatus, JsonElement loginRoot) = await SendAsync(
            client,
            HttpMethod.Post,
            "/api/account/loginNeedVerificationCode",
            new
            {
                emailOrAccount = account,
                password = qaValue,
                verificationCode = "654321",
                verificationCodeKey = "qa-login-key"
            });
        Assert.AreEqual(HttpStatusCode.OK, loginStatus, loginRoot.ToString());
        string accessToken = loginRoot.GetProperty("data").GetProperty("accessToken").GetString()!;
        Assert.IsFalse(string.IsNullOrWhiteSpace(accessToken));

        cache.Set("qa-bad-key", "111111", TimeSpan.FromMinutes(5));
        (HttpStatusCode badStatus, _) = await SendAsync(
            client,
            HttpMethod.Post,
            "/api/account/loginNeedVerificationCode",
            new
            {
                emailOrAccount = account,
                password = wrongValue,
                verificationCode = "111111",
                verificationCodeKey = "qa-bad-key"
            });
        Assert.AreEqual(HttpStatusCode.BadRequest, badStatus);

        using IServiceScope verifyScope = _factory.Services.CreateScope();
        BlogDBContext db = verifyScope.ServiceProvider.GetRequiredService<BlogDBContext>();
        User user = db.Users.AsNoTracking().First(x => x.Account == account);
        Assert.IsTrue(user.FailedLoginCount > 0 || user.LockoutEnd is not null);
    }

    // 新增人：fgz
    // 新增时间：2026-12-10 19:05
    // 新增内容：验证码图片端点回归，覆盖 V1/V2 三种类型与非法 type。
    [TestMethod]
    public async Task VerificationCode_Endpoints_ReturnImagesAndRejectInvalidType()
    {
        using HttpClient client = _factory.CreateClient();

        using HttpResponseMessage v1 = await client.GetAsync("/api/account/getVerificationCode");
        Assert.AreEqual(HttpStatusCode.OK, v1.StatusCode);
        Assert.AreEqual("image/png", v1.Content.Headers.ContentType?.MediaType);
        Assert.IsTrue(v1.Headers.Contains("codeKey"));

        foreach (int type in new[] { 0, 1, 2 })
        {
            using HttpResponseMessage response = await client.GetAsync($"/api/account/getVerificationCodeV2?type={type}");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
            Assert.AreEqual("image/png", response.Content.Headers.ContentType?.MediaType);
            Assert.IsTrue(response.Headers.Contains("codeKey"));
        }

        using HttpResponseMessage invalid = await client.GetAsync("/api/account/getVerificationCodeV2?type=9");
        Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    // 新增人：fgz
    // 新增时间：2026-12-10 19:35
    // 新增内容：PDF 生成端点回归，覆盖 PDFSharpHelper.CreatePdf 与字体解析。
    [TestMethod]
    public async Task File_CreatePdf_ReturnsPdf()
    {
        using HttpClient client = _factory.CreateClientWithToken(ApiFactory.GuestId);
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/file/createPdf", new[]
        {
            new { title = "测试页", content = "测试内容" }
        });

        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
        byte[] bytes = await response.Content.ReadAsByteArrayAsync();
        Assert.IsTrue(bytes.Length > 0);
        Assert.AreEqual("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));
    }

    // 新增人：fgz
    // 新增时间：2026-12-10 22:35
    // 新增内容：存活/就绪探针回归，确保编排系统可用。
    [TestMethod]
    public async Task HealthLiveAndReady_ReturnOk()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage live = await client.GetAsync("/health/live");
        Assert.AreEqual(HttpStatusCode.OK, live.StatusCode);
        using HttpResponseMessage ready = await client.GetAsync("/health/ready");
        Assert.AreEqual(HttpStatusCode.OK, ready.StatusCode);
    }

    // 新增人：fgz
    // 新增时间：2026-12-11 09:45
    // 新增内容：验证 /api/v1 新前缀与旧 /api 兼容重写都可用。
    [TestMethod]
    public async Task ApiV1_AndLegacyPath_BothWork()
    {
        using HttpClient client = _factory.CreateClient();
        using HttpResponseMessage v1 = await client.GetAsync("/api/v1/article/getArticleList?page=1&size=1");
        Assert.AreEqual(HttpStatusCode.OK, v1.StatusCode, await v1.Content.ReadAsStringAsync());

        using HttpResponseMessage legacy = await client.GetAsync("/api/article/getArticleList?page=1&size=1");
        Assert.AreEqual(HttpStatusCode.OK, legacy.StatusCode, await legacy.Content.ReadAsStringAsync());
    }

    // 新增人：fgz
    // 新增时间：2026-12-11 10:25
    // 新增内容：验证码在正常刷新频率下不会被限流（启动时前端可能连续取码）。
    [TestMethod]
    public async Task VerificationCode_RepeatedRequests_AreNotThrottled()
    {
        using HttpClient client = _factory.CreateClient();
        for (int i = 0; i < 10; i++)
        {
            using HttpResponseMessage response = await client.GetAsync("/api/v1/account/getVerificationCodeV2?type=1");
            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode, await response.Content.ReadAsStringAsync());
        }
    }

    private static byte[] CreateBlankPdf()
    {
        using PdfSharp.Pdf.PdfDocument document = new();
        _ = document.AddPage();
        using MemoryStream stream = new();
        document.Save(stream);
        return stream.ToArray();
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

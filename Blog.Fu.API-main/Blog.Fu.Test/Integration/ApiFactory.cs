using System.Security.Claims;
using System.Text.Json;

using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.EFCore;
using Blog.Fu.Entities;
using Blog.Fu.Entities.DomainModels.Account;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Blog.Fu.Test.Integration;

// 新增人：fgz
// 新增时间：2026-12-04 11:40
// 新增内容：集成测试宿主。使用 Test 环境 + 临时 SQLite 文件，启动时自动迁移并写入种子数据。
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    /// <summary>
    /// 集成测试使用的 JWT 密钥
    /// </summary>
    public const string JwtSecret = "integration-test-secret-0123456789abcdef";

    // 新增人：fgz
    // 新增时间：2026-12-07 10:00
    // 新增内容：即使显式配置了 32 位 BossKey，标准认证也不应再把它当成登录凭据；
    //           保留该常量供回归测试使用。
    public const string LegacyBossKey = "legacy-boss-key-should-never-authenticate-32";

    private readonly string _dbPath = Path.Combine(
        Path.GetTempPath(),
        $"blog-integration-{Guid.NewGuid():N}.db");

    private readonly bool _enableSwagger;

    private static readonly string ApiProjectPath = Path.GetFullPath(
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Blog.Fu.API"));

    /// <summary>
    /// 初始化测试宿主，切换到 API 项目目录以加载 wwwroot / Config 等相对路径资源
    /// </summary>
    /// <param name="enableSwagger">是否启用 Swagger，供路由契约测试使用</param>
    public ApiFactory(bool enableSwagger = false)
    {
        _enableSwagger = enableSwagger;
        if (Directory.Exists(ApiProjectPath))
        {
            Directory.SetCurrentDirectory(ApiProjectPath);
        }
    }

    /// <summary>
    /// 创建带指定用户身份令牌的客户端
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public HttpClient CreateClientWithToken(Guid userId)
    {
        HttpClient client = this.CreateClient();
        client.DefaultRequestHeaders.Add("AccessToken", this.CreateToken(userId));
        return client;
    }

    /// <summary>
    /// 生成测试 JWT
    /// </summary>
    /// <param name="userId"></param>
    /// <returns></returns>
    public string CreateToken(Guid userId)
    {
        User user = new() { ID = userId };
        IEnumerable<Claim> claims =
        [
            new Claim("sub", userId.ToString()),
            new Claim("unique_name", "test-user"),
            new Claim("name", "测试用户"),
            new Claim("User", JsonSerializer.Serialize(user))
        ];
        // 使用宿主实际生效的 JWT 配置签名，避免配置文件覆盖顺序导致密钥不一致
        JWTTokenOptions options = this.Services.GetRequiredService<JWTTokenOptions>();
        JWTTokenHelper helper = new(options);
        return helper.GetJWTString(claims, options.Expire > 0 ? options.Expire : 3600);
    }

    /// <summary>
    /// 种子管理员 ID
    /// </summary>
    /// <returns></returns>
    public Guid GetAdminId()
    {
        using IServiceScope scope = this.Services.CreateScope();
        BlogDBContext db = scope.ServiceProvider.GetRequiredService<BlogDBContext>();
        return db.Users
            .Where(x => x.Account == "1314520")
            .Select(x => x.ID)
            .First();
    }

    /// <summary>
    /// 内置匿名访客 ID
    /// </summary>
    public static Guid GuestId => SystemUsers.GuestId;

    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _ = builder.UseEnvironment("Test");
        if (Directory.Exists(ApiProjectPath))
        {
            _ = builder.UseContentRoot(ApiProjectPath);
        }
        _ = builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["UseSQL"] = "SQLite",
                ["ConnectionStrings:SQLite"] = $"Data Source={this._dbPath}",
                ["ConnectionStrings:Default"] = $"Data Source={this._dbPath}",
                ["JWTToken:Secret"] = JwtSecret,
                ["Security:BossKey"] = LegacyBossKey,
                ["IsCors"] = "false",
                ["Swagger:Enabled"] = this._enableSwagger ? "true" : "false",
                ["IsRedisRun"] = "false"
            });
        });
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        foreach (string file in new[] { this._dbPath, this._dbPath + "-shm", this._dbPath + "-wal" })
        {
            try
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
            catch (IOException)
            {
                // 测试清理失败不影响结果
            }
        }
    }
}

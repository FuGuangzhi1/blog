using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Test.Infrastructure;

using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

using System.IdentityModel.Tokens.Jwt;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-07 14:55
// 新增内容：JWT 签发契约测试。新 token 必须使用标准 claim，且默认不再携带完整 User JSON/PII。
[TestClass]
public sealed class JwtTokenIssuerTests
{
    private ServiceTestDb _db = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new ServiceTestDb();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _db.Dispose();
    }

    private JwtTokenIssuer CreateIssuer(bool legacyUserClaim)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:LegacyUserClaim"] = legacyUserClaim.ToString()
            })
            .Build();
        JWTTokenOptions options = new()
        {
            Secret = "unit-test-secret-0123456789abcdef",
            Issuer = "Blog.Fu.Test",
            Audience = "Blog.Fu.Test",
            Expire = 1200
        };
        return new JwtTokenIssuer(_db.Context, new JWTTokenHelper(options), configuration);
    }

    [TestMethod]
    public async Task IssueAsync_Default_OnlyStandardClaimsAndNoPii()
    {
        User user = _db.AddUser("签发测试");
        _db.GrantGodRole(user.ID);

        string token = await CreateIssuer(legacyUserClaim: false).IssueAsync(user, 1200);
        JwtSecurityToken parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.AreEqual(user.ID.ToString(), parsed.Payload["sub"]?.ToString());
        Assert.AreEqual(user.Account, parsed.Payload["unique_name"]?.ToString());
        Assert.AreEqual("签发测试", parsed.Payload["name"]?.ToString());
        Assert.IsFalse(parsed.Payload.ContainsKey("User"), "默认 token 不应再包含完整 User JSON");
        Assert.IsFalse(parsed.Payload.ContainsKey("email"), "token 不应包含邮箱");
        Assert.IsFalse(parsed.Payload.ContainsKey("phone"), "token 不应包含电话");
        Assert.IsFalse(parsed.Payload.ContainsKey("address"), "token 不应包含地址");
        Assert.IsTrue(parsed.Claims.Any(x => x.Type == "role" && x.Value == "主角"));
    }

    [TestMethod]
    public async Task IssueAsync_LegacySwitchOn_AddsUserClaimForOldClients()
    {
        User user = _db.AddUser("兼容测试");

        string token = await CreateIssuer(legacyUserClaim: true).IssueAsync(user, 1200);
        JwtSecurityToken parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.IsTrue(parsed.Payload.ContainsKey("User"));
        Assert.AreEqual(user.ID.ToString(), parsed.Payload["sub"]?.ToString());
    }
}

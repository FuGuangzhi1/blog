using System.Security.Claims;

using Blog.Fu.Common.Helper.JWT;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test;

// 新增人：fgz
// 新增时间：2026-12-03 19:26
// 新增内容：JWT 签发/验签回归测试，确保签发与校验使用同一编码，且过期/串改 token 会被拒绝。
[TestClass]
public sealed class JwtTokenHelperTests
{
    private static JWTTokenHelper CreateHelper(string secret = "unit-test-secret-must-be-at-least-32-bytes")
    {
        return new JWTTokenHelper(new JWTTokenOptions
        {
            Audience = "test-audience",
            Issuer = "test-issuer",
            Expire = 1200,
            LongExpire = 6000,
            Secret = secret
        });
    }

    [TestMethod]
    public void GetJWTString_ThenValidateToken_ReturnsClaims()
    {
        JWTTokenHelper helper = CreateHelper();
        IEnumerable<Claim> claims = [new Claim("User", "{\"ID\":\"1\"}")];

        string token = helper.GetJWTString(claims, 60);

        Assert.IsTrue(helper.ValidateToken(token, out IEnumerable<Claim>? parsed, out _));
        Assert.IsNotNull(parsed);
        Assert.AreEqual("{\"ID\":\"1\"}", parsed!.First(x => x.Type == "User").Value);
    }

    [TestMethod]
    public void ValidateToken_TamperedToken_ReturnsFalse()
    {
        JWTTokenHelper helper = CreateHelper();
        string token = helper.GetJWTString([new Claim("User", "x")], 60);
        string tampered = token[..^2] + (token.EndsWith("AA", StringComparison.Ordinal) ? "BB" : "AA");

        Assert.IsFalse(helper.ValidateToken(tampered, out _, out _));
    }

    [TestMethod]
    public void ValidateToken_ExpiredToken_ReturnsFalse()
    {
        JWTTokenHelper helper = CreateHelper();
        string token = helper.GetJWTString([new Claim("User", "x")], -10);

        Assert.IsFalse(helper.ValidateToken(token, out _, out _));
    }

    [TestMethod]
    public void ValidateToken_TokenSignedWithAnotherSecret_ReturnsFalse()
    {
        string token = CreateHelper("another-secret-that-is-long-enough-123456").GetJWTString([new Claim("User", "x")], 60);

        Assert.IsFalse(CreateHelper().ValidateToken(token, out _, out _));
    }
}

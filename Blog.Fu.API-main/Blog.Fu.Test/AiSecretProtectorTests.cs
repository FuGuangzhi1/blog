using Blog.Fu.API.Services.AI;

using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test;

// 新增人：fgz
// 新增时间：2026-12-05 10:40
// 新增内容：AI Key 加密回归测试：可逆、密文不含明文、换密钥后无法解密。
[TestClass]
public sealed class AiSecretProtectorTests
{
    private static AiSecretProtector CreateProtector(string secret)
    {
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWTToken:Secret"] = secret
            })
            .Build();
        return new AiSecretProtector(configuration);
    }

    [TestMethod]
    public void ProtectAndUnprotect_RoundTrips()
    {
        AiSecretProtector protector = CreateProtector("unit-test-secret-0123456789abcdef");
        string cipher = protector.Protect("sk-test-1234567890");

        Assert.AreNotEqual("sk-test-1234567890", cipher);
        Assert.IsFalse(cipher.Contains("sk-test", StringComparison.Ordinal));
        Assert.AreEqual("sk-test-1234567890", protector.Unprotect(cipher));
    }

    [TestMethod]
    public void Unprotect_WithDifferentSecret_ReturnsEmpty()
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:29
        // 修改内容：AiSecretProtector 现在要求密钥至少 32 位，测试密钥补足长度。
        AiSecretProtector first = CreateProtector("unit-test-secret-0123456789abcdef");
        AiSecretProtector second = CreateProtector("another-secret-0123456789abcdef-x");
        string cipher = first.Protect("sk-secret");

        Assert.AreEqual(string.Empty, second.Unprotect(cipher));
    }

    [TestMethod]
    public void Unprotect_InvalidData_ReturnsEmpty()
    {
        AiSecretProtector protector = CreateProtector("unit-test-secret-0123456789abcdef");
        Assert.AreEqual(string.Empty, protector.Unprotect("not-base64"));
        Assert.AreEqual(string.Empty, protector.Unprotect(string.Empty));
        Assert.AreEqual(string.Empty, protector.Unprotect(null));
    }
}

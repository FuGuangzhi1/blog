using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.Security;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test;

// 新增人：fgz
// 新增时间：2026-12-03 19:22
// 新增内容：密码哈希的回归测试，覆盖 PBKDF2 往返、错误密码、历史 MD5 兼容与升级标记。
[TestClass]
public sealed class PasswordHasherTests
{
    [TestMethod]
    public void Hash_ThenVerify_ReturnsTrue()
    {
        string hash = PasswordHasher.Hash("Fgz123456!");

        Assert.IsTrue(hash.StartsWith("PBKDF2-SHA256$", StringComparison.Ordinal));
        Assert.IsTrue(PasswordHasher.Verify("Fgz123456!", hash, out bool needsUpgrade));
        Assert.IsFalse(needsUpgrade);
    }

    [TestMethod]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        string hash = PasswordHasher.Hash("correct-password");

        Assert.IsFalse(PasswordHasher.Verify("wrong-password", hash, out _));
    }

    [TestMethod]
    public void Verify_SamePassword_ProducesDifferentHash()
    {
        string first = PasswordHasher.Hash("same-password");
        string second = PasswordHasher.Hash("same-password");

        Assert.AreNotEqual(first, second, "随机盐应保证同一密码每次哈希结果不同");
    }

    [TestMethod]
    public void Verify_LegacyMd5_ReturnsTrueAndNeedsUpgrade()
    {
        string legacyHash = "Fgz123456".ToMD5();

        Assert.IsTrue(PasswordHasher.Verify("Fgz123456", legacyHash, out bool needsUpgrade));
        Assert.IsTrue(needsUpgrade, "历史 MD5 校验通过后应提示升级为 PBKDF2");
    }

    [TestMethod]
    public void Verify_LegacyMd5WrongPassword_ReturnsFalse()
    {
        string legacyHash = "Fgz123456".ToMD5();

        Assert.IsFalse(PasswordHasher.Verify("other", legacyHash, out bool needsUpgrade));
        Assert.IsFalse(needsUpgrade);
    }

    [TestMethod]
    public void Verify_EmptyOrMalformed_ReturnsFalse()
    {
        Assert.IsFalse(PasswordHasher.Verify(string.Empty, PasswordHasher.Hash("x"), out _));
        Assert.IsFalse(PasswordHasher.Verify("x", string.Empty, out _));
        Assert.IsFalse(PasswordHasher.Verify("x", "PBKDF2-SHA256$not-a-number$bad$bad", out _));
        Assert.IsFalse(PasswordHasher.Verify("x", "PBKDF2-SHA256$1000$%%%$%%%", out _));
    }
}

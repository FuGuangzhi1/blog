using System.Security.Cryptography;
using System.Text;

using Blog.Fu.Common.Extensions;

namespace Blog.Fu.Common.Helper.Security;

// 新增人：fgz
// 新增时间：2026-12-03 17:36
// 新增内容：新增 PBKDF2-SHA256 密码哈希，替代无盐 MD5；同时兼容历史 MD5 数据，校验成功后由调用方升级。
/// <summary>
/// 密码哈希与校验
/// </summary>
public static class PasswordHasher
{
    private const string Prefix = "PBKDF2-SHA256";
    private const int Iterations = 210_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    /// <summary>
    /// 生成 PBKDF2 哈希，格式：PBKDF2-SHA256$迭代次数$盐$哈希
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    public static string Hash(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);

        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// 校验密码。历史 MD5 数据也能通过，并通过 needsUpgrade 提示调用方在登录成功后重新哈希。
    /// </summary>
    /// <param name="password">用户输入的明文密码</param>
    /// <param name="storedHash">数据库中保存的哈希</param>
    /// <param name="needsUpgrade">是否需要把历史 MD5 升级为 PBKDF2</param>
    /// <returns></returns>
    public static bool Verify(string password, string storedHash, out bool needsUpgrade)
    {
        needsUpgrade = false;
        if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
        {
            return false;
        }

        if (!storedHash.StartsWith(Prefix + "$", StringComparison.Ordinal))
        {
            // 兼容历史无盐 MD5，校验通过后建议升级
            bool legacyMatched = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(password.ToMD5()),
                Encoding.UTF8.GetBytes(storedHash.ToUpperInvariant()));
            needsUpgrade = legacyMatched;
            return legacyMatched;
        }

        string[] parts = storedHash.Split('$');
        if (parts.Length != 4
            || !int.TryParse(parts[1], out int iterations)
            || iterations <= 0)
        {
            return false;
        }

        byte[] salt;
        byte[] expected;
        try
        {
            salt = Convert.FromBase64String(parts[2]);
            expected = Convert.FromBase64String(parts[3]);
        }
        catch (FormatException)
        {
            return false;
        }

        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}

using System.Security.Cryptography;

namespace Blog.Fu.API.Services.AI;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI Key 加密存储。使用 JWT 密钥派生 32 字节 AES-GCM 密钥，
//           数据库只保存 nonce + 密文 + tag 的 Base64，接口永远不会回传明文 Key。
/// <summary>
/// AI API Key 加密器
/// </summary>
/// <param name="configuration"></param>
public sealed class AiSecretProtector(IConfiguration configuration)
{
    private readonly byte[] _key = BuildKey(configuration);

    private static byte[] BuildKey(IConfiguration configuration)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:18
        // 修改内容：移除公开的 fallback 密钥；JWT 密钥缺失时直接失败，避免 AI Key 用可预测密钥加密。
        string secret = configuration["JWTToken:Secret"] ?? string.Empty;
        if (secret.Length < 32)
        {
            throw new InvalidOperationException("JWTToken:Secret 缺失或长度不足 32，无法安全加密 AI Key");
        }

        return SHA256.HashData(Encoding.UTF8.GetBytes(secret));
    }

    /// <summary>
    /// 加密 API Key
    /// </summary>
    public string Protect(string? plainText)
    {
        if (string.IsNullOrEmpty(plainText))
        {
            return string.Empty;
        }

        byte[] nonce = RandomNumberGenerator.GetBytes(12);
        byte[] plain = Encoding.UTF8.GetBytes(plainText);
        byte[] cipher = new byte[plain.Length];
        byte[] tag = new byte[16];
        using (AesGcm aes = new(_key, 16))
        {
            aes.Encrypt(nonce, plain, cipher, tag);
        }

        byte[] result = new byte[nonce.Length + cipher.Length + tag.Length];
        Buffer.BlockCopy(nonce, 0, result, 0, nonce.Length);
        Buffer.BlockCopy(cipher, 0, result, nonce.Length, cipher.Length);
        Buffer.BlockCopy(tag, 0, result, nonce.Length + cipher.Length, tag.Length);
        return Convert.ToBase64String(result);
    }

    /// <summary>
    /// 解密 API Key；密钥变化或数据损坏时返回空字符串，由上层提示重新配置。
    /// </summary>
    public string Unprotect(string? cipherText)
    {
        if (string.IsNullOrWhiteSpace(cipherText))
        {
            return string.Empty;
        }

        try
        {
            byte[] data = Convert.FromBase64String(cipherText);
            if (data.Length < 28)
            {
                return string.Empty;
            }

            ReadOnlySpan<byte> nonce = data.AsSpan(0, 12);
            ReadOnlySpan<byte> cipher = data.AsSpan(12, data.Length - 28);
            ReadOnlySpan<byte> tag = data.AsSpan(data.Length - 16, 16);
            byte[] plain = new byte[cipher.Length];
            using AesGcm aes = new(_key, 16);
            aes.Decrypt(nonce, cipher, tag, plain);
            return Encoding.UTF8.GetString(plain);
        }
        catch (Exception)
        {
            return string.Empty;
        }
    }
}

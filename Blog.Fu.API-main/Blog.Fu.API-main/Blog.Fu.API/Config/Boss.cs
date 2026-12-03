using System.Security.Cryptography;
using System.Text;

namespace Blog.Fu.API.Config;

// 修改人：fgz
// 修改时间：2026-12-03 17:25
// 修改内容：移除写死在 appsettings.json 里的 TheKey 后门，改为只读取环境变量 Security__BossKey，
//           要求长度不小于 32 位并使用固定时间比较；未配置时视为禁用，不再存在默认万能钥匙。
internal sealed class Boss(IConfiguration configuration, ILogger<Boss> logger)
{
    private const int MinKeyLength = 32;

    private readonly string _bossKey = configuration.GetSection("Security:BossKey").Value ?? string.Empty;

    /// <summary>
    /// 开发者应急通道，仅当 Security:BossKey 显式配置了足够长的随机密钥时可用
    /// </summary>
    /// <param name="string"></param>
    /// <returns></returns>
    public bool IsBoss(string @string)
    {
        if (this._bossKey.Length < MinKeyLength)
        {
            if (this._bossKey.Length > 0)
            {
                logger.LogWarning("Security:BossKey 长度不足 {MinKeyLength} 位，应急通道已禁用", MinKeyLength);
            }

            return false;
        }

        if (string.IsNullOrEmpty(@string))
        {
            return false;
        }

        byte[] expected = Encoding.UTF8.GetBytes(this._bossKey);
        byte[] actual = Encoding.UTF8.GetBytes(@string);

        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }
}

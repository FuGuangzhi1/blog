using System.Security.Cryptography;
using System.Text;

using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Services.Tool;

// 新增人：fgz
// 新增时间：2026-12-04 19:20
// 新增内容：刷新令牌服务。令牌只存 SHA256 哈希，支持创建、校验、轮换与撤销，
//           解决原先 RefreshToken 是无状态 JWT、泄露后无法失效的问题。
/// <summary>
/// 刷新令牌服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="tokenOptions"></param>
public sealed class RefreshTokenService(BlogDBContext dBContext, JWTTokenOptions tokenOptions)
{
    /// <summary>
    /// 创建刷新令牌
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="ip"></param>
    /// <returns></returns>
    public async Task<(string Token, DateTime ExpiresAt)> CreateAsync(Guid userId, string? ip)
    {
        string rawToken = Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        string hash = Hash(rawToken);
        DateTime expiresAt = DateTime.Now.AddSeconds(tokenOptions.LongExpire > 0 ? tokenOptions.LongExpire : 604_800);

        RefreshToken entity = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = userId,
            TokenHash = hash,
            ExpiresAt = expiresAt,
            CreatedByIp = ip
        };
        entity.InitDomainEntity();
        _ = await dBContext.RefreshTokens.AddAsync(entity);
        _ = await dBContext.SaveChangesAsync();
        return (rawToken, expiresAt);
    }

    /// <summary>
    /// 校验并轮换刷新令牌（旧的立即撤销）
    /// </summary>
    /// <param name="rawToken"></param>
    /// <param name="ip"></param>
    /// <returns></returns>
    public async Task<RefreshRotationResult?> RotateAsync(string rawToken, string? ip)
    {
        string hash = Hash(rawToken);
        RefreshToken? entity = await dBContext.RefreshTokens
            .AsTracking()
            .FirstOrDefaultAsync(x => x.TokenHash == hash && !x.IsDeleted);
        if (entity is null
            || entity.RevokedAt is not null
            || entity.ExpiresAt <= DateTime.Now)
        {
            return null;
        }

        entity.RevokedAt = DateTime.Now;

        string newRawToken = Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        DateTime expiresAt = DateTime.Now.AddSeconds(tokenOptions.LongExpire > 0 ? tokenOptions.LongExpire : 604_800);
        RefreshToken newEntity = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = entity.UserID,
            TokenHash = Hash(newRawToken),
            ExpiresAt = expiresAt,
            CreatedByIp = ip
        };
        newEntity.InitDomainEntity();
        _ = await dBContext.RefreshTokens.AddAsync(newEntity);

        entity.ReplacedByHash = newEntity.TokenHash;
        _ = await dBContext.SaveChangesAsync();

        return new RefreshRotationResult(entity.UserID, newRawToken, expiresAt);
    }

    /// <summary>
    /// 撤销刷新令牌
    /// </summary>
    /// <param name="rawToken"></param>
    /// <returns></returns>
    public async Task<bool> RevokeAsync(string rawToken)
    {
        string hash = Hash(rawToken);
        RefreshToken? entity = await dBContext.RefreshTokens
            .AsTracking()
            .FirstOrDefaultAsync(x => x.TokenHash == hash && !x.IsDeleted && x.RevokedAt == null);
        if (entity is null)
        {
            return false;
        }

        entity.RevokedAt = DateTime.Now;
        entity.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return true;
    }

    /// <summary>
    /// 计算令牌哈希
    /// </summary>
    /// <param name="rawToken"></param>
    /// <returns></returns>
    public static string Hash(string rawToken)
    {
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));
    }

    private static string Base64UrlEncode(byte[] bytes)
    {
        return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }
}

/// <summary>
/// 刷新令牌轮换结果
/// </summary>
/// <param name="UserId"></param>
/// <param name="RefreshToken"></param>
/// <param name="ExpiresAt"></param>
public sealed record RefreshRotationResult(Guid UserId, string RefreshToken, DateTime ExpiresAt);

using System.Security.Cryptography;

using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Account;

namespace Blog.Fu.API.Services.Infrastructure;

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
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.TokenHash == hash && !x.IsDeleted);
        if (entity is null)
        {
            return null;
        }

        // 修改人：fgz
        // 修改时间：2026-12-10 16:52
        // 修改内容：检测已撤销令牌被再次使用（重放）；一旦发现，撤销该用户全部存活令牌。
        //           原实现直接返回 null，攻击者仍可继续使用同一链条上的其它令牌。
        if (entity.RevokedAt is not null)
        {
            await RevokeAllActiveAsync(entity.UserID);
            return null;
        }

        if (entity.ExpiresAt <= DateTime.Now)
        {
            return null;
        }

        // 修改人：fgz
        // 修改时间：2026-12-10 16:52
        // 修改内容：轮换改为事务 + 条件更新，保证同一个刷新令牌只能成功轮换一次，
        //           避免并发请求拿到两个有效的新令牌。
        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction =
            await dBContext.Database.BeginTransactionAsync();

        string newRawToken = Base64UrlEncode(RandomNumberGenerator.GetBytes(64));
        string newHash = Hash(newRawToken);
        DateTime now = DateTime.Now;
        DateTime expiresAt = now.AddSeconds(tokenOptions.LongExpire > 0 ? tokenOptions.LongExpire : 604_800);

        int affected = await dBContext.RefreshTokens
            .Where(x => x.ID == entity.ID && x.RevokedAt == null)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now)
                .SetProperty(x => x.ReplacedByHash, newHash)
                .SetProperty(x => x.UpdateTime, now));
        if (affected == 0)
        {
            await transaction.RollbackAsync();
            await RevokeAllActiveAsync(entity.UserID);
            return null;
        }

        RefreshToken newEntity = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = entity.UserID,
            TokenHash = newHash,
            ExpiresAt = expiresAt,
            CreatedByIp = ip
        };
        newEntity.InitDomainEntity();
        _ = await dBContext.RefreshTokens.AddAsync(newEntity);
        _ = await dBContext.SaveChangesAsync();
        await transaction.CommitAsync();

        return new RefreshRotationResult(entity.UserID, newRawToken, expiresAt);
    }

    /// <summary>
    /// 撤销某个用户的全部存活刷新令牌
    /// </summary>
    private async Task RevokeAllActiveAsync(Guid userId)
    {
        DateTime now = DateTime.Now;
        _ = await dBContext.RefreshTokens
            .Where(x => x.UserID == userId && x.RevokedAt == null && !x.IsDeleted)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(x => x.RevokedAt, now)
                .SetProperty(x => x.UpdateTime, now));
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

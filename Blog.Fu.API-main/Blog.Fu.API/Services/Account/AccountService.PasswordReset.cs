using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Common.Helper.VerificationCode;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Account;

using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-07 17:02
// 新增内容：账号找回。邮箱验证码 10 分钟有效，重置成功后撤销该用户所有未撤销的刷新令牌，
//           并要求新密码至少 8 位；发送接口不区分邮箱是否存在，避免账号枚举。
public sealed partial class AccountService
{
    /// <summary>
    /// 发送密码重置验证码
    /// </summary>
    /// <param name="email">邮箱</param>
    /// <param name="mailboxService">邮件服务</param>
    /// <returns></returns>
    [Anonymity]
    [Throttle(5, 5)]
    public async Task<IActionResult> SendPasswordResetCodeAsync(string email, MailboxService mailboxService)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Warning(message: "邮箱不能为空");
        }

        User? user = await dBContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email == email && !x.IsDeleted);

        string code = string.Empty;
        for (int i = 0; i < 6; i++)
        {
            code += VerificationCodeHelper.RandCode();
        }

        if (user is not null)
        {
            IActionResult sendResult = mailboxService.SendMail(
                email,
                "小付同学",
                "密码重置验证码",
                $"<h1>{code}</h1><p>验证码 10 分钟内有效，如非本人操作请忽略。</p>",
                true);
            if (sendResult is ObjectResult { StatusCode: >= 200 and < 300 })
            {
                _ = memoryCache.Set(ResetCodeKey(email), code, TimeSpan.FromMinutes(10));
                _ = await logInterface.WriteLogAsync(LogType.Info, $"发送密码重置验证码到 {email}");
            }
            else
            {
                return sendResult;
            }
        }

        return Succee(message: "如果邮箱已注册，验证码已发送");
    }

    /// <summary>
    /// 重置密码
    /// </summary>
    /// <param name="dto">邮箱、验证码、新密码</param>
    /// <returns></returns>
    [Anonymity]
    [Throttle(10, 10)]
    public async Task<IActionResult> ResetPasswordAsync(ResetPasswordByEmailDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email)
            || string.IsNullOrWhiteSpace(dto.Code)
            || string.IsNullOrWhiteSpace(dto.NewPassword))
        {
            return Warning(message: "邮箱、验证码和新密码不能为空");
        }
        if (dto.NewPassword.Length < 8)
        {
            return Warning(message: "新密码至少 8 位");
        }

        string? cachedCode = memoryCache.Get<string>(ResetCodeKey(dto.Email));
        if (string.IsNullOrEmpty(cachedCode)
            || !string.Equals(cachedCode, dto.Code.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return Warning(message: "验证码错误或已过期");
        }

        User? user = await dBContext.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Email == dto.Email && !x.IsDeleted);
        PassWord? password = user is null
            ? null
            : await dBContext.PassWords
                .AsTracking()
                .FirstOrDefaultAsync(x => x.UserID == user.ID && !x.IsDeleted);
        if (user is null || password is null)
        {
            return Warning(message: "账号不存在");
        }

        password.NewPassWord = PasswordHasher.Hash(dto.NewPassword);
        password.UpdateTime = DateTime.Now;

        List<RefreshToken> activeTokens = await dBContext.RefreshTokens
            .AsTracking()
            .Where(x => x.UserID == user.ID && !x.IsDeleted && x.RevokedAt == null)
            .ToListAsync();
        activeTokens.ForEach(token => token.RevokedAt = DateTime.Now);

        _ = await dBContext.SaveChangesAsync();
        memoryCache.Remove(ResetCodeKey(dto.Email));
        _ = await logInterface.WriteLogAsync(LogType.Info, $"账号 {user.Account} 已通过邮箱重置密码");
        return Succee(message: "密码已重置，请使用新密码登录");
    }

    private static string ResetCodeKey(string email) => $"pwdreset:{email.Trim().ToLowerInvariant()}";
}

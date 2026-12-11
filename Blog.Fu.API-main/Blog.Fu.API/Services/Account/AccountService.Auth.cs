using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Common.Helper.VerificationCode;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Account;
using System.ComponentModel.DataAnnotations;
using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Services;

public sealed partial class AccountService
{

    /// <summary>
    /// registered the email address and password are mandatory
    /// 账号注册 邮箱 和 密码必填
    /// </summary>
    /// <param name="registerDto"></param>
    /// <returns></returns>
    public async Task<IActionResult> RegisterAsync(RegisterDto registerDto)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:55
        // 修改内容：验证码比较改为静态 string.Equals 并先判空，避免 VerificationCode 为 null 时 500。
        string? cachedRegisterCode = string.IsNullOrWhiteSpace(registerDto.Email)
            ? null
            : memoryCache.Get<string>(registerDto.Email);
        if (string.IsNullOrWhiteSpace(registerDto.VerificationCode)
            || string.IsNullOrWhiteSpace(cachedRegisterCode)
            || !string.Equals(registerDto.VerificationCode, cachedRegisterCode, StringComparison.OrdinalIgnoreCase))
        {
            return Warning(message: "邮箱验证码错误");
        }

        memoryCache.Remove(registerDto.Email);

        await using Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction = await dBContext.Database.BeginTransactionAsync();
        try
        {
            if (await EmailAddressExistAsync(registerDto.Email))
            {
                return Error(message: "亲的邮箱已被使用了呢", state: 403);
            }

            User user = new()
            {
                Email = registerDto.Email,
                Account = NewId,
            };
            _ = await dBContext.AddAsync(user);
            _ = await dBContext.SaveChangesAsync();
            Password passWord = new()
            {
                UserID = user.ID,
                // 修改人：fgz
                // 修改时间：2026-12-03 17:40
                // 修改内容：密码由无盐 MD5 改为 PBKDF2-SHA256 加盐哈希，旧数据由登录逻辑兼容升级。
                NewPassWord = PasswordHasher.Hash(registerDto.Password!),
            };
            UserRole userRole = new()
            {
                UserId = user.ID,
                RoleId = await dBContext.Roles.Where(x => x.RoleName == "平民")
                                    ?.Select(x => x.ID)
                                    .FirstAsync()!
            };
            _ = await dBContext.AddAsync(passWord);
            _ = await dBContext.AddAsync(userRole);
            _ = await dBContext.SaveChangesAsync();
            await transaction.CommitAsync();
            return Success(message: $"宝贝你生成的账号成功", data: new { user.Account });
        }
        catch (Exception ex)
        {
            if (transaction != null)
            {
                await transaction.RollbackAsync();
            }

            // 修改人：fgz
            // 修改时间：2026-12-03 17:41
            // 修改内容：不再把数据库异常原文拼进响应（原来会把表名、SQL 等细节泄露给前端），改为记录日志 + 通用提示。
            _ = await logInterface.WriteLogAsync(LogType.Error, $"注册失败:{ex}");
            return Error(message: "注册失败，请稍后重试", state: 500);
        }
    }

    /// <summary>
    /// Login that requires a verification code
    /// 登录 需要验证码
    /// </summary>
    /// <param name="loginDto"></param>
    /// <returns></returns>
    [TypeFilter(type: typeof(LoginLogAttribute))]
    public async Task<IActionResult> LoginNeedVerificationCodeAsync
        (LoginDto loginDto)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 16:55
        // 修改内容：验证码比较改为静态 string.Equals 并先判空，避免 key/验证码缺失时抛异常。
        string? cachedLoginCode = string.IsNullOrWhiteSpace(loginDto.VerificationCodeKey)
            ? null
            : memoryCache.Get<string>(loginDto.VerificationCodeKey);
        if (string.IsNullOrWhiteSpace(loginDto.VerificationCode)
            || string.IsNullOrWhiteSpace(cachedLoginCode)
            || !string.Equals(loginDto.VerificationCode, cachedLoginCode, StringComparison.OrdinalIgnoreCase))
        {
            return Warning(message: "验证码错误,或者已过期");
        }

        memoryCache.Remove(loginDto.VerificationCodeKey);

        // 修改人：fgz
        // 修改时间：2026-12-03 17:44
        // 修改内容：1) 位或 | 改为逻辑或 ||；2) 不再在 SQL 里直接比较 MD5，改为取出密码哈希后用 PBKDF2 校验；
        //           3) 历史 MD5 校验通过后自动升级为 PBKDF2，避免老账号无法登录。
        // 修改人：fgz
        // 修改时间：2026-12-10 18:50
        // 修改内容：全局查询默认 NoTracking，登录失败计数与密码哈希升级不会落库；这里显式 AsTracking。
        var account = await dBContext.Users
           .AsTracking()
           .Join(dBContext.Passwords.AsTracking(),
           a => a.ID,
           b => b.UserID,
           (a, b) => new { a, b })
           .Where(c => c.a.Account == loginDto.EmailOrAccount || c.a.Email == loginDto.EmailOrAccount)
           .Select(c => new { c.a, c.b })
           .FirstOrDefaultAsync();

        if (account is null)
        {
            return Warning(message: "账号密码错误,登录失败");
        }

        User userInfo = account.a;

        // 新增人：fgz
        // 新增时间：2026-12-10 16:55
        // 新增内容：连续 5 次密码错误锁定 15 分钟；成功登录清零并记录最后登录时间。
        if (userInfo.LockoutEnd is DateTime lockoutEnd && lockoutEnd > DateTime.Now)
        {
            return Error(message: "账号已锁定，请稍后再试", state: 423);
        }

        if (!PasswordHasher.Verify(loginDto.Password, account.b.NewPassWord, out bool needsUpgrade))
        {
            userInfo.FailedLoginCount += 1;
            if (userInfo.FailedLoginCount >= 5)
            {
                userInfo.LockoutEnd = DateTime.Now.AddMinutes(15);
                userInfo.FailedLoginCount = 0;
            }

            _ = await dBContext.SaveChangesAsync();
            return Warning(message: "账号密码错误,登录失败");
        }

        if (needsUpgrade)
        {
            account.b.NewPassWord = PasswordHasher.Hash(loginDto.Password);
        }

        userInfo.FailedLoginCount = 0;
        userInfo.LockoutEnd = null;
        userInfo.LastLoginDate = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();

        string accessToken = await jwtTokenIssuer.IssueAsync(userInfo, jWTTokenOptions.Expire);

        // 修改人：fgz 修改时间：2026-12-04 19:30
        // 修改内容：刷新令牌改为数据库持久化 + HttpOnly Cookie，不再把长期 JWT 返回给前端。
        (string refreshToken, DateTime refreshExpiresAt) = await refreshTokenService.CreateAsync(
            userInfo.ID,
            HttpContext.Connection.RemoteIpAddress?.ToString());
        this.SetRefreshCookie(refreshToken, refreshExpiresAt);

        return Success(
              message: "登录成功",
          data: new TokenResult
          {
              AccessToken = accessToken,
              RefreshToken = string.Empty,
              ExpiresIn = jWTTokenOptions.Expire,
              LongExpiresIn = jWTTokenOptions.LongExpire
          }
         );
    }

    /// <summary>
    /// 刷新访问令牌（读取 HttpOnly Cookie，轮换刷新令牌）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> RefreshTokenAsync()
    {
        string? rawToken = HttpContext.Request.Cookies["refresh_token"];
        if (string.IsNullOrWhiteSpace(rawToken))
        {
            return Error(message: "登录已过期，请重新登录", state: 401);
        }

        RefreshRotationResult? result = await refreshTokenService.RotateAsync(
            rawToken,
            HttpContext.Connection.RemoteIpAddress?.ToString());
        if (result is null)
        {
            this.DeleteRefreshCookie();
            return Error(message: "登录已过期，请重新登录", state: 401);
        }

        User? user = await dBContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == result.UserId && !x.IsDeleted);
        if (user is null)
        {
            this.DeleteRefreshCookie();
            return Error(message: "用户不存在", state: 401);
        }

        this.SetRefreshCookie(result.RefreshToken, result.ExpiresAt);
        string accessToken = await jwtTokenIssuer.IssueAsync(user, jWTTokenOptions.Expire);
        return Success(data: new
        {
            accessToken,
            expiresIn = jWTTokenOptions.Expire
        });
    }


    /// <summary>
    /// 退出登录（撤销刷新令牌并清除 Cookie）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> LogoutAsync()
    {
        string? rawToken = HttpContext.Request.Cookies["refresh_token"];
        if (!string.IsNullOrWhiteSpace(rawToken))
        {
            _ = await refreshTokenService.RevokeAsync(rawToken);
        }

        this.DeleteRefreshCookie();
        return Success(message: "已退出登录");
    }

    /// <summary>
    /// Send email verification code
    /// 发送邮箱验证码
    /// </summary>
    public async Task<IActionResult> SendEmailVerificationCodeAsync
        ([EmailAddress(ErrorMessage = "邮箱格式不正确")] string email, MailboxService mailboxService)
    {
        if (memoryCache.Get(email) != null)
        {
            return Error(message: "已经发送", state: 406);
        }

        if (await EmailAddressExistAsync(email))
        {
            return Error(message: "亲的邮箱已被使用了呢", state: 409);
        }

        string code = string.Empty;
        for (int i = 0; i < 6; i++)
        {
            code += VerificationCodeHelper.RandCode();
        }
        IActionResult result = mailboxService.SendMail(
            email,
            "小付同学",
            "注册验证码",
            $"<h1>{code}</h1>",
            true);
        if (result is ObjectResult @object && @object is { StatusCode: >= 200 and < 300 })
        {
            // 修改人：fgz
            // 修改时间：2026-12-03 17:47
            // 修改内容：日志不再记录验证码明文，避免日志泄露即可登录/注册。
            _ = await logInterface.WriteLogAsync(LogType.Info, $"发送邮箱是{email}");
            _ = memoryCache.Set(email, code, TimeSpan.FromMinutes(1));
        }
        return result;
    }

}
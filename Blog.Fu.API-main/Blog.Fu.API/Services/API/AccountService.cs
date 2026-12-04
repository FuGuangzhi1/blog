using Blog.Fu.API.Utilities.ExceptionClass;
using Blog.Fu.API.Utilities.Validations;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Common.Helper.Snowflake;
using Blog.Fu.Common.Helper.VerificationCode;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DtoModels.Account;

using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

using static Blog.Fu.API.Interfaces.ILogInterface;

namespace Blog.Fu.API.Services.API;

/// <summary>
/// login and Register
/// </summary>
/// <param name="dBContext"></param>
/// <param name="jwtTokenHelper"></param>
/// <param name="jWTTokenOptions"></param>
/// <param name="refreshTokenService"></param>
/// <param name="memoryCache"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="logInterface"></param>
/// <param name="webHostEnvironment"></param>
[Anonymity]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
public sealed partial class AccountService(BlogDBContext dBContext,
    JWTTokenHelper jwtTokenHelper,
    JWTTokenOptions jWTTokenOptions,
    RefreshTokenService refreshTokenService,
    IMemoryCache memoryCache,
    IHttpContextAccessor httpContextAccessor,
    ILogInterface logInterface,
    IWebHostEnvironment webHostEnvironment
    ) : IAutoApi, IAccountInterface
{
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? throw new ArgumentNullException(nameof(httpContextAccessor));
    private string GetMeaasge(string key) => HttpContext.GetServiceMultilingualMessage(webHostEnvironment, nameof(AccountService), key);

    /// <summary>
    /// registered the email address and password are mandatory
    /// 账号注册 邮箱 和 密码必填
    /// </summary>
    /// <param name="registerDto"></param>
    /// <returns></returns>
    public async Task<IActionResult> RegisterAsync(RegisterDto registerDto)
    {
        if (!registerDto.VerificationCode.Equals(memoryCache.Get<string>(registerDto.Email), StringComparison.InvariantCultureIgnoreCase))
        {
            return Warning(message: "邮箱验证码错误");
        }

        else
        {
            memoryCache.Remove(registerDto.Email);
        }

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
            PassWord passWord = new()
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
            return Succee(message: $"宝贝你生成的账号成功", data: new { user.Account });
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
        if (!loginDto.VerificationCode.Equals(memoryCache.Get<string>(loginDto.VerificationCodeKey), StringComparison.InvariantCultureIgnoreCase))
        {
            return Warning(message: "验证码错误,或者已过期");
        }
        else
        {
            memoryCache.Remove(loginDto.VerificationCodeKey);
        }

        // 修改人：fgz
        // 修改时间：2026-12-03 17:44
        // 修改内容：1) 位或 | 改为逻辑或 ||；2) 不再在 SQL 里直接比较 MD5，改为取出密码哈希后用 PBKDF2 校验；
        //           3) 历史 MD5 校验通过后自动升级为 PBKDF2，避免老账号无法登录。
        var account = await dBContext.Users
           .Join(dBContext.PassWords,
           a => a.ID,
           b => b.UserID,
           (a, b) => new { a, b })
           .Where(c => c.a.Account == loginDto.EmailOrAccount || c.a.Email == loginDto.EmailOrAccount)
           .Select(c => new { c.a, c.b })
           .FirstOrDefaultAsync();

        if (account is null || !PasswordHasher.Verify(loginDto.Password, account.b.NewPassWord, out bool needsUpgrade))
        {
            return Warning(message: "账号密码错误,登录失败");
        }

        if (needsUpgrade)
        {
            account.b.NewPassWord = PasswordHasher.Hash(loginDto.Password);
            _ = await dBContext.SaveChangesAsync();
        }

        User userInfo = account.a;
        IEnumerable<Claim> claims = Enumerable.Empty<Claim>().Append(new Claim("User", userInfo.ToJSONNoHtml()));

        // 修改人：fgz 修改时间：2026-12-04 19:30
        // 修改内容：刷新令牌改为数据库持久化 + HttpOnly Cookie，不再把长期 JWT 返回给前端。
        (string refreshToken, DateTime refreshExpiresAt) = await refreshTokenService.CreateAsync(
            userInfo.ID!.Value,
            HttpContext.Connection.RemoteIpAddress?.ToString());
        this.SetRefreshCookie(refreshToken, refreshExpiresAt);

        return Succee(
              message: "登录成功",
          data: new TokenResult
          {
              AccessToken = jwtTokenHelper.GetJWTString(claims, jWTTokenOptions.Expire),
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
        IEnumerable<Claim> claims = Enumerable.Empty<Claim>().Append(new Claim("User", user.ToJSONNoHtml()));
        return Succee(data: new
        {
            accessToken = jwtTokenHelper.GetJWTString(claims, jWTTokenOptions.Expire),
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
        return Succee(message: "已退出登录");
    }

    private void SetRefreshCookie(string token, DateTime expiresAt)
    {
        HttpContext.Response.Cookies.Append("refresh_token", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = HttpContext.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/api/account",
            Expires = expiresAt
        });
    }

    private void DeleteRefreshCookie()
    {
        HttpContext.Response.Cookies.Delete("refresh_token", new CookieOptions
        {
            Path = "/api/account",
            Secure = HttpContext.Request.IsHttps,
            SameSite = SameSiteMode.Lax
        });
    }

    /// <summary>
    /// Gets the captcha picture and response header
    /// 获取图片验证码 键在响应头里面
    /// </summary>
    /// <returns></returns>
    public IActionResult GetVerificationCode()
    {
        using MemoryStream memoryStream = new();
        string code = VerificationCodeHelper.Generate(memoryStream);
        string codeKey = GuidHelper.GetNewSqlGuid().ToString()!;
        _ = memoryCache.Set(codeKey, code, TimeSpan.FromMinutes(1));
        HttpContext.Response.Headers.Append("codeKey", codeKey);
        HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "codeKey");

        return FileSuccee(memoryStream.GetBuffer(), "png");
    }

    /// <summary>
    /// Gets the captcha picture and response header
    /// 获取图片验证码 键在响应头里面
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public IActionResult GetVerificationCodeV2(int type = 1)
    {
        if (!sourceArray.Any(x => x == type))
        {
            throw new MyFormatException("参数Type只能是0,1,2");
        }
        IHeaderDictionary headers = HttpContext!.Response.Headers;
        using MemoryStream memoryStream = new();
        VerifyCode verifyCode = new() { VerifyType = (VerifyType)type };
        verifyCode.GetVerifyCodeImage(memoryStream);
        string code = verifyCode.VerifyCodeResult;
        string codeKey = GuidHelper.GetNewSqlGuid().ToString()!;
        string result = string.Empty;
        if (type == 2)
        {
            for (int i = 0; i < code.Length; i++)
            {
                result += verifyCode.KeyValuePairs[code[i].ToString()] + " ";
            }
            _ = memoryCache.Set(codeKey, result, TimeSpan.FromMinutes(1));
            // 修改人：fgz
            // 修改时间：2026-12-03 17:46
            // 修改内容：删除把验证码答案通过 codeText 响应头 / 控制台回传给客户端的调试后门，否则验证码形同虚设。
        }
        else
        {
            _ = memoryCache.Set(codeKey, code, TimeSpan.FromMinutes(1));
        }
        headers.Append("codeKey", codeKey);
        headers.Append("Access-Control-Expose-Headers", "codeKey");
        return FileSuccee(memoryStream.GetBuffer(), "png");
    }
    /// <summary>
    /// Send email verification code
    /// 发送邮箱验证码
    /// </summary>
    public async Task<IActionResult> SendEmailVerificationCodeAsync
        ([EmailAddress(ErrorMessage = "邮箱格式不正确")] string email, [FromServices] MailboxService mailboxService)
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

    private async Task<bool> EmailAddressExistAsync(string? email)
    {
        return await dBContext.Users.AnyAsync(x => x.Email == email);
    }

    private static string NewId
       => new SnowflakeHelper(1).NextId().ToString();

    private static readonly int[] sourceArray = [0, 1, 2];
}


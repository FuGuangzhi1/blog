using Blog.Fu.Entities.DtoModels.Account;
using System.ComponentModel.DataAnnotations;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/account")]
[Anonymity]
// 修改人：fgz 修改时间：2026-12-11 10:15 修改内容：移除类级 50 次/2 小时与 5 次/5 秒限流，
// 避免正常开发/启动时验证码、刷新令牌请求被误伤；敏感动作单独限流。
public sealed class AccountApiController(AccountService service) : ControllerBase
{
/// <summary>
/// 注册
/// </summary>
[Throttle(5, 5)]
[HttpPost("register")]
public Task<IActionResult> RegisterAsync([FromBody]RegisterDto registerDto) => service.RegisterAsync(registerDto);

/// <summary>
/// 登录（需要验证码）
/// </summary>
[Throttle(5, 5)]
[TypeFilter(type: typeof(LoginLogAttribute))]
[HttpPost("loginNeedVerificationCode")]
public Task<IActionResult> LoginNeedVerificationCodeAsync([FromBody]LoginDto loginDto) => service.LoginNeedVerificationCodeAsync(loginDto);

/// <summary>
/// 刷新令牌
/// </summary>
[Anonymity]
[HttpPost("refreshToken")]
public Task<IActionResult> RefreshTokenAsync() => service.RefreshTokenAsync();

/// <summary>
/// 退出
/// </summary>
[Anonymity]
[HttpPost("logout")]
public Task<IActionResult> LogoutAsync() => service.LogoutAsync();

/// <summary>
/// 获取图形验证码
/// </summary>
[HttpGet("getVerificationCode")]
public IActionResult GetVerificationCode() => service.GetVerificationCode();

/// <summary>
/// 获取图形验证码 V2
/// </summary>
[Anonymity]
[HttpGet("getVerificationCodeV2")]
public IActionResult GetVerificationCodeV2(int type = 1) => service.GetVerificationCodeV2(type);

/// <summary>
/// 发送邮箱验证码
/// </summary>
[Throttle(5, 5)]
[HttpPost("sendEmailVerificationCode")]
public Task<IActionResult> SendEmailVerificationCodeAsync([EmailAddress(ErrorMessage = "邮箱格式不正确")] string email, [FromServices] MailboxService mailboxService) => service.SendEmailVerificationCodeAsync(email, mailboxService);


/// <summary>
/// 发送密码重置码
/// </summary>
[Throttle(5, 5)]
[Anonymity]
[HttpPost("sendPasswordResetCode")]
public Task<IActionResult> SendPasswordResetCodeAsync(string email, [FromServices] MailboxService mailboxService) => service.SendPasswordResetCodeAsync(email, mailboxService);

/// <summary>
/// 重置密码
/// </summary>
[Throttle(10, 10)]
[Anonymity]
[HttpPost("resetPassword")]
public Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordByEmailDto dto) => service.ResetPasswordAsync(dto);

}

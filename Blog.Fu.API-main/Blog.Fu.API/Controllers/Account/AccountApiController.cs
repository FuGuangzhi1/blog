using Blog.Fu.Entities.DtoModels.Account;
using System.ComponentModel.DataAnnotations;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/account")]
[Anonymity]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
public sealed class AccountApiController(AccountService service) : ControllerBase
{
[HttpPost("register")]
public Task<IActionResult> RegisterAsync([FromBody]RegisterDto registerDto) => service.RegisterAsync(registerDto);

[TypeFilter(type: typeof(LoginLogAttribute))]
[HttpPost("loginNeedVerificationCode")]
public Task<IActionResult> LoginNeedVerificationCodeAsync([FromBody]LoginDto loginDto) => service.LoginNeedVerificationCodeAsync(loginDto);

[Anonymity]
[HttpPost("refreshToken")]
public Task<IActionResult> RefreshTokenAsync() => service.RefreshTokenAsync();

[Anonymity]
[HttpPost("logout")]
public Task<IActionResult> LogoutAsync() => service.LogoutAsync();

[HttpGet("getVerificationCode")]
public IActionResult GetVerificationCode() => service.GetVerificationCode();

[Anonymity]
[HttpGet("getVerificationCodeV2")]
public IActionResult GetVerificationCodeV2(int type = 1) => service.GetVerificationCodeV2(type);

[HttpPost("sendEmailVerificationCode")]
public Task<IActionResult> SendEmailVerificationCodeAsync([EmailAddress(ErrorMessage = "邮箱格式不正确")] string email, [FromServices] MailboxService mailboxService) => service.SendEmailVerificationCodeAsync(email, mailboxService);


[Anonymity]
[HttpPost("sendPasswordResetCode")]
public Task<IActionResult> SendPasswordResetCodeAsync(string email, [FromServices] MailboxService mailboxService) => service.SendPasswordResetCodeAsync(email, mailboxService);

[Anonymity]
[HttpPost("resetPassword")]
public Task<IActionResult> ResetPasswordAsync([FromBody] ResetPasswordByEmailDto dto) => service.ResetPasswordAsync(dto);

}

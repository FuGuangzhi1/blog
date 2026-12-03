using Blog.Fu.Entities.DtoModels.Account;
namespace Blog.Fu.API.Interfaces;

/// <summary>
/// 
/// </summary>
public interface IAccountInterface
{
    /// <summary>
    /// Get verificationCode
    /// </summary>
    /// <returns></returns>
    public IActionResult GetVerificationCode();
    /// <summary>
    /// Log-in
    /// </summary>
    /// <param name="loginDto"></param>
    /// <returns></returns>
    public Task<IActionResult> LoginNeedVerificationCodeAsync(LoginDto loginDto);

    /// <summary>
    /// Register
    /// </summary>
    /// <param name="registerDto"></param>
    /// <returns></returns>
    public Task<IActionResult> RegisterAsync(RegisterDto registerDto);
    /// <summary>
    /// Send email verification code
    /// </summary>
    public Task<IActionResult> SendEmailVerificationCodeAsync(string email, MailboxService mailboxService);
}


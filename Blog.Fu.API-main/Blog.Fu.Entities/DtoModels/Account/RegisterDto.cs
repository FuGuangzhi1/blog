namespace Blog.Fu.Entities.DtoModels.Account;

public class RegisterDto
{

    [Required(ErrorMessage = "请输入邮箱")]
    [EmailAddress(ErrorMessage = "输入邮箱格式不对")]
    public virtual string Email { get; set; } = default!;
    [Required(ErrorMessage = "请输入密码")]
    [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,18}$", ErrorMessage = "密码格式错误(必须包含大小写字母和数字的组合，可以使用特殊字符，长度在6-18之间)")]
    public string Password { get; set; } = null!;
    [Required(ErrorMessage = "请再次输入 新密码。")]
    [Compare("Password", ErrorMessage = "两次密码不一致,请重新输入")]
    public string ConfirmPassword { get; set; } = null!;

    [StringLength(6, ErrorMessage = "验证码长度限制在6个字符")]
    [Required(ErrorMessage = "验证码必填")]
    public string VerificationCode { get; set; } = null!;
}

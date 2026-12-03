namespace Blog.Fu.Entities.DtoModels.Account;

public class LoginDto
{
    public string EmailOrAccount { get; set; } = null!;
    [Required(ErrorMessage = "请输入密码")]
    [RegularExpression(@"^(?=.*\d)(?=.*[a-z])(?=.*[A-Z]).{6,18}$", ErrorMessage = "密码格式错误(必须包含大小写字母和数字的组合，可以使用特殊字符，长度在6-18之间)")]
    public string Password { get; set; } = null!;
    [Required(ErrorMessage = "验证码必填")]
    public string VerificationCode { get; set; } = null!;
    public string VerificationCodeKey { get; set; } = null!;
}

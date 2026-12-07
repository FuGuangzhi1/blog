namespace Blog.Fu.Entities.DtoModels.Account;

// 新增人：fgz
// 新增时间：2026-12-07 17:00
// 新增内容：账号找回入参，供忘记密码/重置密码接口使用。
/// <summary>
/// 重置密码
/// </summary>
public sealed class ResetPasswordByEmailDto
{
    public string? Email { get; set; }

    public string? Code { get; set; }

    public string? NewPassword { get; set; }
}

namespace Blog.Fu.Common.Helper.JWT;

public class TokenResult
{
    /// <summary>
    /// token字符串
    /// </summary>
    public string? AccessToken { get; set; }
    /// <summary>
    /// 刷新Token
    /// </summary>
    public string? RefreshToken { get; set; }
    /// <summary>
    /// 过期时间 短Token时间
    /// </summary>
    public long ExpiresIn { get; set; }
    /// <summary>
    /// 过期时间 长Token时间
    /// </summary>
    public long LongExpiresIn { get; set; }
}


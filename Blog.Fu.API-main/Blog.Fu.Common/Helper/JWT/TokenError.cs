using System.ComponentModel;

namespace Blog.Fu.Common.Helper.JWT;

public enum TokenError
{
    [Description("Token超时")]
    ExpiresIn,
    [Description("Token格式不对")]
    TokenError,
    [Description("Token为空")]
    NoToken
}

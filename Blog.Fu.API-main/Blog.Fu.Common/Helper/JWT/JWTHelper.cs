
using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Blog.Fu.Common.Helper.JWT;

public sealed class JWTTokenHelper(JWTTokenOptions tokenOptions)
{
    /// <summary>
    /// 将信息加密成JWT字符串
    /// </summary>
    /// <param name="userID"></param>
    /// <param name="expireTime"></param>
    /// <returns></returns>
    public string GetJWTString(IEnumerable<Claim> claims, double expireTime)
    {
        //秘钥 转化成UTF8编码的字节数组
        SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(tokenOptions.Secret ?? ""));
        SigningCredentials credentials = new(key, SecurityAlgorithms.HmacSha256);//资格证书 秘钥加密
        JwtSecurityToken jwtToken = new(tokenOptions.Issuer,//发起人
            tokenOptions.Audience, //订阅者
            claims,//身份
            expires: DateTime.Now.AddSeconds(expireTime),//过期时间
            signingCredentials: credentials);//秘钥
        string securityToken = new JwtSecurityTokenHandler().WriteToken(jwtToken);//序列化jwt格式
        return securityToken;
    }
    /// <summary>
    /// 解密JWT 
    /// </summary>
    /// <param name="token"></param>
    /// <param name="userID"></param>
    /// <param name="tokenError"></param>
    /// <returns>true 为解密成功</returns>
    public bool ValidateToken(string? token, out IEnumerable<Claim>? claims, out TokenError? tokenError)
    {
        token = token ?? throw new ArgumentNullException(nameof(token));
        tokenError = null;
        TokenValidationParameters tokenValidationParameter = new()
        {
            ValidateIssuerSigningKey = true,
            //获取或设置要使用的Microsoft.IdentityModel.Tokens.SecurityKey用于签名验证。
            // 修改人：fgz
            // 修改时间：2026-12-03 18:43
            // 修改内容：签发用 UTF8、验签用 ASCII，密钥含非 ASCII 字符时会全部验签失败；统一为 UTF8。
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenOptions.Secret ?? "")),
            //获取或设置一个System.String，它表示将使用的有效发行者检查代币的发行者。 
            // 修改人：fgz
            // 修改时间：2026-12-10 17:26
            // 修改内容：Issuer/Audience 修正拼写后，仍接受历史值 FuGaungZhi，避免升级瞬间所有旧 token 失效。
            ValidIssuers = new[] { tokenOptions.Issuer, "FuGaungZhi" }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct(StringComparer.Ordinal)
                .ToArray(),
            //获取或设置一个字符串，该字符串表示将用于检查的有效受众反对令牌的观众。
            ValidAudiences = new[] { tokenOptions.Audience, "FuGaungZhi" }
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => x!)
                .Distinct(StringComparer.Ordinal)
                .ToArray(),
            // 修改人：fgz
            // 修改时间：2026-12-05 15:10
            // 修改内容：签发时已写入 Issuer/Audience，这里改为开启校验，防止其他系统签发的同密钥 token 被误用。
            //是否验证发起人
            ValidateIssuer = true,
            //是否验证订阅者
            ValidateAudience = true,
            //允许的服务器时间偏移量
            ClockSkew = TimeSpan.Zero,
            //是否验证Token有效期，使用当前时间与Token的Claims中的NotBefore和Expires对比
            ValidateLifetime = true
        };
        ClaimsPrincipal? jwtSecurityToken = default;
        try
        {
            jwtSecurityToken = new JwtSecurityTokenHandler()
                .ValidateToken(token, tokenValidationParameter, out SecurityToken? info);
        }
        //令牌必须由3个由点部分分隔的部分组成。 (参数“令牌”)  
        catch (ArgumentOutOfRangeException)
        {
            tokenError = TokenError.TokenError;
        }
        catch (ArgumentException)
        {
            tokenError = TokenError.NoToken;
        }
        // 修改人：fgz
        // 修改时间：2026-12-08 12:05
        // 修改内容：用 Microsoft.IdentityModel.Tokens 的标准异常替换 JWT 预览包的
        //           TokenExpiredException / SignatureVerificationException，移除 11.0.0-beta3 依赖。
        catch (SecurityTokenExpiredException)
        {
            tokenError = TokenError.ExpiresIn;
        }
        catch (SecurityTokenInvalidSignatureException)
        {
            tokenError = TokenError.TokenError;
        }
        catch (Exception)
        {
            tokenError = TokenError.TokenError;
        }
        claims = jwtSecurityToken?.Claims;
        return tokenError == null;
    }

}





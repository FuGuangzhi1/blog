using System.Security.Cryptography;
using System.Text;

namespace Blog.Fu.Common.Extensions;
/// <summary>
/// 加密解密扩展
/// </summary>
public static partial class Extensions
{
    public static string ToMD5(this string @string)
    {
        byte[] data = MD5.HashData(Encoding.UTF8.GetBytes(@string));
        StringBuilder builder = new();
        // 循环遍历哈希数据的每一个字节并格式化为十六进制字符串 
        for (int i = 0; i < data.Length; i++)
        {
            _ = builder.Append(data[i].ToString("X2"));
        }
        return builder.ToString();
    }
    public static string? Md5ToString(this string @string)
    {
        var array = Enumerable.Range(0, int.MaxValue)
               .Select(x => new { value = x.ToString().ToMD5(), key = x });
        return array
              ?.FirstOrDefault(x => x.value.Equals(@string))
              ?.key.ToString();
    }
    /// <summary>
    /// Base64加密，采用utf8编码方式加密
    /// </summary>
    /// <param name="source">待加密的明文</param>
    /// <returns>加密后的字符串</returns>
    public static string Base64Encode(this string source)
    {
        return Base64Encode(source, Encoding.UTF8);
    }

    /// <summary>
    /// Base64加密
    /// </summary>
    /// <param name="encodeType">加密采用的编码方式</param>
    /// <param name="source">待加密的明文</param>
    /// <returns></returns>
    public static string Base64Encode(this string source, Encoding encodeType)
    {
        byte[] bytes = encodeType.GetBytes(source);
        string? encode;
        try
        {
            encode = Convert.ToBase64String(bytes);
        }
        catch
        {
            encode = source;
        }
        return encode;
    }

    /// <summary>
    /// Base64解密，采用utf8编码方式解密
    /// </summary>
    /// <param name="result">待解密的密文</param>
    /// <returns>解密后的字符串</returns>
    public static string Base64Decode(this string result)
    {
        return Base64Decode(result, Encoding.UTF8);
    }

    /// <summary>
    /// Base64解密
    /// </summary>
    /// <param name="encodeType">解密采用的编码方式，注意和加密时采用的方式一致</param>
    /// <param name="result">待解密的密文</param>
    /// <returns>解密后的字符串</returns>
    public static string Base64Decode(this string result, Encoding encodeType)
    {
        byte[] bytes = Convert.FromBase64String(result);
        string? decode;
        try
        {
            decode = encodeType.GetString(bytes);
        }
        catch
        {
            decode = result;
        }
        return decode;
    }

}


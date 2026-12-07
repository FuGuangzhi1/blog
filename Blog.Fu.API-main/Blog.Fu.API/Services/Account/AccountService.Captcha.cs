using Blog.Fu.API.Utilities.ExceptionClass;
using Blog.Fu.Common.Helper.VerificationCode;

namespace Blog.Fu.API.Services.API;

public sealed partial class AccountService
{

    /// <summary>
    /// Gets the captcha picture and response header
    /// 获取图片验证码 键在响应头里面
    /// </summary>
    /// <returns></returns>
    public IActionResult GetVerificationCode()
    {
        using MemoryStream memoryStream = new();
        string code = VerificationCodeHelper.Generate(memoryStream);
        string codeKey = GuidHelper.GetNewSqlGuid().ToString()!;
        _ = memoryCache.Set(codeKey, code, TimeSpan.FromMinutes(1));
        HttpContext.Response.Headers.Append("codeKey", codeKey);
        HttpContext.Response.Headers.Append("Access-Control-Expose-Headers", "codeKey");

        return FileSuccee(memoryStream.GetBuffer(), "png");
    }


    /// <summary>
    /// Gets the captcha picture and response header
    /// 获取图片验证码 键在响应头里面
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public IActionResult GetVerificationCodeV2(int type = 1)
    {
        if (!sourceArray.Any(x => x == type))
        {
            throw new MyFormatException("参数Type只能是0,1,2");
        }
        IHeaderDictionary headers = HttpContext!.Response.Headers;
        using MemoryStream memoryStream = new();
        VerifyCode verifyCode = new() { VerifyType = (VerifyType)type };
        verifyCode.GetVerifyCodeImage(memoryStream);
        string code = verifyCode.VerifyCodeResult;
        string codeKey = GuidHelper.GetNewSqlGuid().ToString()!;
        string result = string.Empty;
        if (type == 2)
        {
            for (int i = 0; i < code.Length; i++)
            {
                result += verifyCode.KeyValuePairs[code[i].ToString()] + " ";
            }
            _ = memoryCache.Set(codeKey, result, TimeSpan.FromMinutes(1));
            // 修改人：fgz
            // 修改时间：2026-12-03 17:46
            // 修改内容：删除把验证码答案通过 codeText 响应头 / 控制台回传给客户端的调试后门，否则验证码形同虚设。
        }
        else
        {
            _ = memoryCache.Set(codeKey, code, TimeSpan.FromMinutes(1));
        }
        headers.Append("codeKey", codeKey);
        headers.Append("Access-Control-Expose-Headers", "codeKey");
        return FileSuccee(memoryStream.GetBuffer(), "png");
    }

}
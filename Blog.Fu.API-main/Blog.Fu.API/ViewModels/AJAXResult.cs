using Blog.Fu.Common.Extensions;

using Microsoft.AspNetCore.Mvc;


// 修改人：fgz
// 修改时间：2026-12-08 12:35
// 修改内容：AJAXResult 依赖 ASP.NET Core 的 IActionResult/ObjectResult，从 Entities 领域层移到 API 层，
//           使 Entities/Common 不再引用 Microsoft.AspNetCore.App。
namespace Blog.Fu.API.ViewModels;
public class AJAXResult
{
    public string? Message { get; set; }
    public dynamic? Data { get; set; }
    public long Total { get; set; }

    public static IActionResult Success
      (dynamic? data = null,
        int state = 200,
        string message = "操作成功",
        long total = 0)
    {
        return new ObjectResult(new AJAXResult
        {
            Message = message,
            Data = data,
            Total = total
        })
        { StatusCode = state };
    }

    public static IActionResult Warning
          (dynamic? data = null,
         int state = 400,
         string message = "操作失败",
         long total = 0)
    {
        return new ObjectResult(new AJAXResult
        {
            Message = message,

            Data = data,
            Total = total
        })
        { StatusCode = state };
    }

    public static IActionResult NoIdentity
          (dynamic? data = null,
           int state = 401,
           string message = "没有身份，请登录",
           long total = 0)
    {
        return new ObjectResult(new AJAXResult
        {
            Message = message,

            Data = data,
            Total = total
        })
        { StatusCode = state };
    }

    public static IActionResult NoRole
          (dynamic? data = null,
           int state = 403,
           string message = "权限不足",
           long total = 0)
    {
        return new ObjectResult(new AJAXResult
        {
            Message = message,

            Data = data,
            Total = total
        })
        { StatusCode = state };
    }

    public static IActionResult Error
          (dynamic? data = null,
           int state = 500,
           string message = "服务器错误",
           long total = 0)
    {
        return new ObjectResult(new AJAXResult
        {
            Message = message,

            Data = data,
            Total = total
        })
        { StatusCode = state };
    }

    public static IActionResult FileSuccee(byte[] bytes, string suffixContentType, bool enableRangeProcessing = false)
    {
        return new FileContentResult(bytes, suffixContentType.FindContentTypeBySuffix()) { EnableRangeProcessing = enableRangeProcessing };
    }

    public static IActionResult FileSuccee(byte[] bytes, string suffixContentType, string fileDownloadName, bool enableRangeProcessing = false)
    {
        return new FileContentResult(bytes, suffixContentType.FindContentTypeBySuffix()) { FileDownloadName = fileDownloadName, EnableRangeProcessing = enableRangeProcessing };
    }

    public static IActionResult FileSuccee(Stream stream, string suffixContentType, bool enableRangeProcessing = false)
    {
        return new FileStreamResult(stream, suffixContentType.FindContentTypeBySuffix()) { EnableRangeProcessing = enableRangeProcessing };
    }
}

public static class AJAXResultExtension
{
    /// <summary>
    /// 返回文件
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="suffixContentType">文件后缀</param>
    /// <param name="enableRangeProcessing"></param>
    /// <returns></returns>
    public static IActionResult FileSuccee(this byte[] bytes, string suffixContentType, bool enableRangeProcessing = false)
    {
        return new FileContentResult(bytes, suffixContentType.FindContentTypeBySuffix()) { EnableRangeProcessing = enableRangeProcessing };
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="bytes"></param>
    /// <param name="suffixContentType"></param>
    /// <param name="fileDownloadName">下载文件名字</param>
    /// <param name="enableRangeProcessing"></param>
    /// <returns></returns>
    public static IActionResult FileSuccee(this byte[] bytes, string suffixContentType, string fileDownloadName, bool enableRangeProcessing = false)
    {
        return new FileContentResult(bytes, suffixContentType.FindContentTypeBySuffix()) { FileDownloadName = fileDownloadName, EnableRangeProcessing = enableRangeProcessing };
    }

    public static IActionResult FileSuccee(this Stream stream, string suffixContentType, bool enableRangeProcessing = false)
    {
        return new FileStreamResult(stream, suffixContentType.FindContentTypeBySuffix()) { EnableRangeProcessing = enableRangeProcessing };
    }

    public static IActionResult FileSuccee(this Stream stream, string suffixContentType, string fileDownloadName, bool enableRangeProcessing = false)
    {
        return new FileStreamResult(stream, suffixContentType.FindContentTypeBySuffix()) { FileDownloadName = fileDownloadName, EnableRangeProcessing = enableRangeProcessing };
    }
}
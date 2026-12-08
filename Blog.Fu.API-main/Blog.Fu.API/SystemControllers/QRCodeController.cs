using Blog.Fu.Common.Helper.Barcode;

namespace Blog.Fu.API.SystemControllers;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

/// <summary>
/// QR code Controller
/// </summary>
[TypeFilter(typeof(CurrentLimitingAttribute))]
public sealed class QRCodeController : IAutoApi
{
    /// <summary>
    ///  Get ordinary QR code 
    /// </summary>
    /// <returns>File</returns>
    public IActionResult GetQRCode(string content, int width, int high)
    {
        return FileSuccee(BarcodeHelper.CreateQRCode(content, width, high), "png");
    }

    /// <summary>
    ///  Get with the logo QR code
    /// </summary>
    /// <returns>File</returns>
    public IActionResult PostLogoGetQRCode(string content, int width, int hight, IFormFile file)
    {
        return FileSuccee(BarcodeHelper.CreateLogoQRCode(new BarcodeHelper.QRCodeConfig
        {
            Text = content,
            Width = width,
            Height = hight,
            LogoImgae = file.FileToBytes()
        }), "png");
    }

    /// <summary>
    ///  Get ordinary QR code 
    /// </summary>
    /// <returns>File</returns>
    public IActionResult PostQRCodeTwoPointFive(IFormFile file, string content = "我是帅哥", int width = 200, int hight = 200)
    {
        byte[] bytes = BarcodeHelper.CreateLogoQRCode(new BarcodeHelper.QRCodeConfig
        {
            Text = content,
            Width = width,
            Height = hight,
            LogoImgae = file.FileToBytes()
        });

        return FileSuccee(bytes.To25D(), "png");
    }

    //public IActionResult TwoDimensionalCodeAnalysis(IFormFile file)
    //{

    //}

}

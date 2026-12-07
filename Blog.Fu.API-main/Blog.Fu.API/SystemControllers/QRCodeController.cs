using Blog.Fu.Common.Helper.Barcode;

namespace Blog.Fu.API.SystemControllers;
[NonController]

/// <summary>
/// QR code Controller
/// </summary>
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
[Anonymity]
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

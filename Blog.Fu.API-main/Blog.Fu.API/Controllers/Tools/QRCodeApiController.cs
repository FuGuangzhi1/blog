using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/qrCode")]
[Throttle(5, 5)]
[Anonymity]
public sealed class QRCodeApiController(QRCodeController service) : ControllerBase
{
/// <summary>
/// 生成二维码
/// </summary>
[HttpGet("getQRCode")]
public IActionResult GetQRCode(string content, int width, int high) => service.GetQRCode(content, width, high);

/// <summary>
/// 生成带 Logo 二维码
/// </summary>
[HttpPost("postLogoGetQRCode")]
public IActionResult PostLogoGetQRCode(string content, int width, int hight, IFormFile file) => service.PostLogoGetQRCode(content, width, hight, file);

/// <summary>
/// 生成 2.5D 二维码
/// </summary>
[HttpPost("postQRCodeTwoPointFive")]
public IActionResult PostQRCodeTwoPointFive(IFormFile file, string content = "我是帅哥", int width = 200, int hight = 200) => service.PostQRCodeTwoPointFive(file, content, width, hight);

}

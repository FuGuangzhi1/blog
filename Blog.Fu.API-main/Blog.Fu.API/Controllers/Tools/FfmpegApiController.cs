using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/ffmpeg")]
[Role("主角")]
[Throttle(5, 5)]
public sealed class FfmpegApiController(FfmpegController service) : ControllerBase
{
/// <summary>
/// MP4 转 GIF（流）
/// </summary>
[FileFormat("mp4")]
[FileSize(18)]
[HttpPost("mp4ToGifResponseStream")]
public Task MP4ToGifResponseStream(IFormFile file) => service.MP4ToGifResponseStream(file);

/// <summary>
/// MP4 转 GIF（Base64）
/// </summary>
[FileFormat("mp4")]
[FileSize(18)]
[HttpPost("mp4ToGifResponseBase64")]
public Task<IActionResult> MP4ToGifResponseBase64(IFormFile file) => service.MP4ToGifResponseBase64(file);

/// <summary>
/// 文件格式转换
/// </summary>
[HttpPost("fileFormatConversion")]
public Task FileFormatConversion(IFormFile file, string newFileSuffix) => service.FileFormatConversion(file, newFileSuffix);

}

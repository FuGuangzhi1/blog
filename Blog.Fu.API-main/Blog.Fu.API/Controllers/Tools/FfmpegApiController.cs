using Blog.Fu.API.SystemControllers;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/ffmpeg")]
[Role("主角")]
[TypeFilter(typeof(CurrentLimitingAttribute))]
[Throttle(5, 5)]
public sealed class FfmpegApiController(FfmpegController service) : ControllerBase
{
[FileFormat("mp4")]
[FileSize(18)]
[HttpPost("mp4ToGifResponseStream")]
public Task MP4ToGifResponseStream(IFormFile file) => service.MP4ToGifResponseStream(file);

[FileFormat("mp4")]
[FileSize(18)]
[HttpPost("mp4ToGifResponseBase64")]
public Task<IActionResult> MP4ToGifResponseBase64(IFormFile file) => service.MP4ToGifResponseBase64(file);

[HttpPost("fileFormatConversion")]
public Task FileFormatConversion(IFormFile file, string newFileSuffix) => service.FileFormatConversion(file, newFileSuffix);

}
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/video")]
[Role("主角")]
[TypeFilter(type: typeof(WhiteListIPValidateAttribute))]
public sealed class VideoApiController(VideoService service) : ControllerBase
{
/// <summary>
/// 获取视频列表
/// </summary>
[HttpGet("getVideoUrl")]
public Task<dynamic> GetVideoUrl() => service.GetVideoUrl();

/// <summary>
/// 下载视频
/// </summary>
[HttpGet("getVideoDownload")]
public Task<IActionResult> GetVideoDownloadAsync(Guid id) => service.GetVideoDownloadAsync(id);

/// <summary>
/// 删除视频
/// </summary>
[HttpDelete("removeVideo")]
public Task<IActionResult> RemoveVideoAsync(Guid id) => service.RemoveVideoAsync(id);

/// <summary>
/// 新增视频
/// </summary>
[FileFormat("mp4")]
[HttpPost("addVideo")]
public Task<IActionResult> AddVideoAsync(IFormFile file) => service.AddVideoAsync(file);

/// <summary>
/// 新增视频列表
/// </summary>
[FileFormat("mp4")]
[HttpPost("addVideoList")]
public Task<IActionResult> AddVideoList(IEnumerable<IFormFile> files) => service.AddVideoList(files);

/// <summary>
/// 新增视频基础64
/// </summary>
[HttpPost("addVideoBase64")]
public IActionResult AddVideoBase64(string formFile, string fileName) => service.AddVideoBase64(formFile, fileName);

}

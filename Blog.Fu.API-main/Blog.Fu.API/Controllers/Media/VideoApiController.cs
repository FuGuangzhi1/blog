using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/video")]
[Role("主角")]
[TypeFilter(type: typeof(WhiteListIPValidateAttribute))]
public sealed class VideoApiController(VideoService service) : ControllerBase
{
[HttpGet("getVideoUrl")]
public Task<dynamic> GetVideoUrl() => service.GetVideoUrl();

[HttpGet("getVideoDownload")]
public Task<IActionResult> GetVideoDownloadAsync(Guid id) => service.GetVideoDownloadAsync(id);

[HttpDelete("removeVideo")]
public Task<IActionResult> RemoveVideoAsync(Guid id) => service.RemoveVideoAsync(id);

[FileFormat("mp4")]
[HttpPost("addVideo")]
public Task<IActionResult> AddVideoAsync(IFormFile file) => service.AddVideoAsync(file);

[FileFormat("mp4")]
[HttpPost("addVideoList")]
public Task<IActionResult> AddVideoList(IEnumerable<IFormFile> files) => service.AddVideoList(files);

[HttpPost("addVideoBase64")]
public IActionResult AddVideoBase64(string formFile, string fileName) => service.AddVideoBase64(formFile, fileName);

}
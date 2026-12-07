using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/picture")]
public sealed class PictureApiController(PictureService service) : ControllerBase
{
[HttpGet("getPictureList")]
public Task<IActionResult> GetPictureListAsync(int page = 1, int size = 24, string? keyword = null) => service.GetPictureListAsync(page, size, keyword);

[Anonymity]
[HttpGet("getPublicPictureList")]
public Task<IActionResult> GetPublicPictureListAsync(int page = 1, int size = 24, string? keyword = null) => service.GetPublicPictureListAsync(page, size, keyword);

[Role("主角")]
[FileFormat("png,jpeg,jpg,gif,webp,bmp")]
[HttpPost("uploadPicture")]
public Task<IActionResult> UploadPictureAsync(IFormFile file) => service.UploadPictureAsync(file);

[HttpGet("getPictureDownload")]
public Task<IActionResult> GetPictureDownloadAsync(Guid id) => service.GetPictureDownloadAsync(id);

[Role("主角")]
[HttpDelete("removePicture")]
public Task<IActionResult> RemovePictureAsync(Guid id) => service.RemovePictureAsync(id);

}
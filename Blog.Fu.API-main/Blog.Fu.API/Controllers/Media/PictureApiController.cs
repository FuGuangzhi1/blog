using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/picture")]
public sealed class PictureApiController(PictureService service) : ControllerBase
{
/// <summary>
/// 获取图片列表
/// </summary>
[HttpGet("getPictureList")]
public Task<IActionResult> GetPictureListAsync(int page = 1, int size = 24, string? keyword = null) => service.GetPictureListAsync(page, size, keyword);

/// <summary>
/// 获取公开图库
/// </summary>
[Anonymity]
[HttpGet("getPublicPictureList")]
public Task<IActionResult> GetPublicPictureListAsync(int page = 1, int size = 24, string? keyword = null) => service.GetPublicPictureListAsync(page, size, keyword);

/// <summary>
/// 上传图片
/// </summary>
[Role("主角")]
[FileFormat("png,jpeg,jpg,gif,webp,bmp")]
[HttpPost("uploadPicture")]
public Task<IActionResult> UploadPictureAsync(IFormFile file) => service.UploadPictureAsync(file);

/// <summary>
/// 下载图片
/// </summary>
[HttpGet("getPictureDownload")]
public Task<IActionResult> GetPictureDownloadAsync(Guid id) => service.GetPictureDownloadAsync(id);

/// <summary>
/// 删除图片
/// </summary>
[Role("主角")]
[HttpDelete("removePicture")]
public Task<IActionResult> RemovePictureAsync(Guid id) => service.RemovePictureAsync(id);

}

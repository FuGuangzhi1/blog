using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/author")]
public sealed class AuthorApiController(AuthorService service) : ControllerBase
{
/// <summary>
/// 获取作者资料
/// </summary>
[Anonymity]
[HttpGet("getAuthorProfile")]
public Task<IActionResult> GetAuthorProfileAsync(Guid id) => service.GetAuthorProfileAsync(id);

/// <summary>
/// 获取作者列表
/// </summary>
[Anonymity]
[HttpGet("getAuthorList")]
public Task<IActionResult> GetAuthorListAsync(int size = 20) => service.GetAuthorListAsync(size);

}

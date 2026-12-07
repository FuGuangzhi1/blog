using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/author")]
public sealed class AuthorApiController(AuthorService service) : ControllerBase
{
[Anonymity]
[HttpGet("getAuthorProfile")]
public Task<IActionResult> GetAuthorProfileAsync(Guid id) => service.GetAuthorProfileAsync(id);

[Anonymity]
[HttpGet("getAuthorList")]
public Task<IActionResult> GetAuthorListAsync(int size = 20) => service.GetAuthorListAsync(size);

}
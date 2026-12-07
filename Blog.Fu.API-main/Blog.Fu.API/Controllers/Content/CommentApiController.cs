using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/comment")]
public sealed class CommentApiController(CommentService service) : ControllerBase
{
[Anonymity]
[HttpGet("getCommentList")]
public Task<IActionResult> GetCommentListAsync(Guid? articleId = null, int page = 1, int size = 20) => service.GetCommentListAsync(articleId, page, size);

[Anonymity]
[HttpPost("addComment")]
public Task<IActionResult> AddCommentAsync([FromBody]CommentSaveDto dto) => service.AddCommentAsync(dto);

[Role("主角")]
[HttpDelete("removeComment")]
public Task<IActionResult> RemoveCommentAsync(Guid id) => service.RemoveCommentAsync(id);

[Anonymity]
[HttpGet("getLatestCommentList")]
public Task<IActionResult> GetLatestCommentListAsync(int size = 10) => service.GetLatestCommentListAsync(size);

[Role("主角")]
[HttpGet("getDeletedCommentList")]
public Task<IActionResult> GetDeletedCommentListAsync(int page = 1, int size = 20) => service.GetDeletedCommentListAsync(page, size);

[Role("主角")]
[HttpPut("restoreComment")]
public Task<IActionResult> RestoreCommentAsync(Guid id) => service.RestoreCommentAsync(id);

[Anonymity]
[HttpGet("getCommentTree")]
public Task<IActionResult> GetCommentTreeAsync(Guid articleId) => service.GetCommentTreeAsync(articleId);

[Anonymity]
[HttpGet("getCommentCount")]
public Task<IActionResult> GetCommentCountAsync(Guid articleId) => service.GetCommentCountAsync(articleId);

}
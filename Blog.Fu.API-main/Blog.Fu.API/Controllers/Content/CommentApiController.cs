using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;
using Blog.Fu.API.Utilities.Auth;

using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/comment")]
public sealed class CommentApiController(
    CommentService service,
    IAuthorizationService authorizationService) : ControllerBase
{
[Anonymity]
[HttpGet("getCommentList")]
public async Task<IActionResult> GetCommentListAsync(Guid? articleId = null, int page = 1, int size = 20)
{
    // 修改人：fgz
    // 修改时间：2026-12-08 14:20
    // 修改内容：articleId 为空时原来匿名返回全站评论（含草稿文章评论）；改为仅管理员可用，
    //           公开页面必须按文章 ID 查询。这里走 Admin 策略，保留旧 token 的数据库角色回退。
    if (!articleId.HasValue || articleId == Guid.Empty)
    {
        AuthorizationResult authorization = await authorizationService.AuthorizeAsync(User, AuthPolicies.Admin);
        if (!authorization.Succeeded)
        {
            return NoRole();
        }
    }

    return await service.GetCommentListAsync(articleId, page, size);
}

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
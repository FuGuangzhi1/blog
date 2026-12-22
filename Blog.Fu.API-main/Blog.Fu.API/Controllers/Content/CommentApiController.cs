using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;
using Blog.Fu.API.Utilities.Auth;

using Microsoft.AspNetCore.Authorization;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/comment")]
public sealed class CommentApiController(
    CommentService service,
    IAuthorizationService authorizationService) : ControllerBase
{
/// <summary>
/// 获取评论列表
/// </summary>
[Anonymity]
[HttpGet("getCommentList")]
public async Task<IActionResult> GetCommentListAsync(Guid? articleId = null, int page = 1, int size = 20, int? status = null)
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

    return await service.GetCommentListAsync(articleId, page, size, status);
}

/// <summary>
/// 新增评论
/// </summary>
[Anonymity]
[HttpPost("addComment")]
public Task<IActionResult> AddCommentAsync([FromBody]CommentSaveDto dto) => service.AddCommentAsync(dto);

/// <summary>
/// 删除评论
/// </summary>
[Role("主角")]
[HttpDelete("removeComment")]
public Task<IActionResult> RemoveCommentAsync(Guid id) => service.RemoveCommentAsync(id);

/// <summary>
/// 获取最新评论
/// </summary>
[Anonymity]
[HttpGet("getLatestCommentList")]
public Task<IActionResult> GetLatestCommentListAsync(int size = 10) => service.GetLatestCommentListAsync(size);

/// <summary>
/// 获取已删除评论
/// </summary>
[Role("主角")]
[HttpGet("getDeletedCommentList")]
public Task<IActionResult> GetDeletedCommentListAsync(int page = 1, int size = 20) => service.GetDeletedCommentListAsync(page, size);

/// <summary>
/// 恢复评论
/// </summary>
[Role("主角")]
[HttpPut("restoreComment")]
public Task<IActionResult> RestoreCommentAsync(Guid id) => service.RestoreCommentAsync(id);

/// <summary>
/// 获取评论树
/// </summary>
[Anonymity]
[HttpGet("getCommentTree")]
public Task<IActionResult> GetCommentTreeAsync(Guid articleId) => service.GetCommentTreeAsync(articleId);

/// <summary>
/// 获取评论数量
/// </summary>
[Anonymity]
[HttpGet("getCommentCount")]
public Task<IActionResult> GetCommentCountAsync(Guid articleId) => service.GetCommentCountAsync(articleId);

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：评论审核接口：待审核列表、审核通过、审核拒绝。
/// <summary>
/// 获取待审核评论列表
/// </summary>
[Role("主角")]
[HttpGet("getPendingCommentList")]
public Task<IActionResult> GetPendingCommentListAsync(int page = 1, int size = 20) => service.GetPendingCommentListAsync(page, size);

/// <summary>
/// 审核通过评论
/// </summary>
[Role("主角")]
[HttpPut("approveComment")]
public Task<IActionResult> ApproveCommentAsync(Guid id) => service.ApproveCommentAsync(id);

/// <summary>
/// 审核拒绝评论
/// </summary>
[Role("主角")]
[HttpPut("rejectComment")]
public Task<IActionResult> RejectCommentAsync(Guid id) => service.RejectCommentAsync(id);

}

using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/userRelationship")]
public sealed class UserRelationshipApiController(UserRelationshipService service) : ControllerBase
{
/// <summary>
/// 关注
/// </summary>
[HttpPost("follow")]
public Task<IActionResult> FollowAsync(Guid userId) => service.FollowAsync(userId);

/// <summary>
/// 删除关注
/// </summary>
[HttpDelete("removeFollow")]
public Task<IActionResult> RemoveFollowAsync(Guid userId) => service.RemoveFollowAsync(userId);

/// <summary>
/// 获取关注列表
/// </summary>
[HttpGet("getFollowingList")]
public Task<IActionResult> GetFollowingListAsync(int page = 1, int size = 20) => service.GetFollowingListAsync(page, size);

/// <summary>
/// 获取粉丝列表
/// </summary>
[HttpGet("getFollowerList")]
public Task<IActionResult> GetFollowerListAsync(int page = 1, int size = 20) => service.GetFollowerListAsync(page, size);

/// <summary>
/// 获取关注状态
/// </summary>
[HttpGet("getFollowStatus")]
public Task<IActionResult> GetFollowStatusAsync(Guid userId) => service.GetFollowStatusAsync(userId);

}

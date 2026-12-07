using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/userRelationship")]
public sealed class UserRelationshipApiController(UserRelationshipService service) : ControllerBase
{
[HttpPost("follow")]
public Task<IActionResult> FollowAsync(Guid userId) => service.FollowAsync(userId);

[HttpDelete("removeFollow")]
public Task<IActionResult> RemoveFollowAsync(Guid userId) => service.RemoveFollowAsync(userId);

[HttpGet("getFollowingList")]
public Task<IActionResult> GetFollowingListAsync(int page = 1, int size = 20) => service.GetFollowingListAsync(page, size);

[HttpGet("getFollowerList")]
public Task<IActionResult> GetFollowerListAsync(int page = 1, int size = 20) => service.GetFollowerListAsync(page, size);

[HttpGet("getFollowStatus")]
public Task<IActionResult> GetFollowStatusAsync(Guid userId) => service.GetFollowStatusAsync(userId);

}
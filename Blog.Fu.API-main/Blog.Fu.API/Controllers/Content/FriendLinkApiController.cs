using Blog.Fu.API.Services;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/friendLink")]
public sealed class FriendLinkApiController(FriendLinkService service) : ControllerBase
{
    /// <summary>
    /// 获取公开友情链接列表
    /// </summary>
    [Anonymity]
    [HttpGet("getFriendLinkList")]
    public Task<IActionResult> GetFriendLinkListAsync() => service.GetFriendLinkListAsync();

    /// <summary>
    /// 获取后台友情链接列表
    /// </summary>
    [Role("主角")]
    [HttpGet("getAllFriendLinkList")]
    public Task<IActionResult> GetAllFriendLinkListAsync() => service.GetAllFriendLinkListAsync();

    /// <summary>
    /// 新增友情链接
    /// </summary>
    [Role("主角")]
    [HttpPost("addFriendLink")]
    public Task<IActionResult> AddFriendLinkAsync([FromBody] FriendLinkDto dto) => service.AddFriendLinkAsync(dto);

    /// <summary>
    /// 修改友情链接
    /// </summary>
    [Role("主角")]
    [HttpPut("editFriendLink")]
    public Task<IActionResult> EditFriendLinkAsync([FromBody] FriendLinkDto dto) => service.EditFriendLinkAsync(dto);

    /// <summary>
    /// 删除友情链接
    /// </summary>
    [Role("主角")]
    [HttpDelete("removeFriendLink")]
    public Task<IActionResult> RemoveFriendLinkAsync(Guid id) => service.RemoveFriendLinkAsync(id);
}

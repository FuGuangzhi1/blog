using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/chat")]
public sealed class ChatApiController(ChatService service) : ControllerBase
{
/// <summary>
/// 获取聊天室列表
/// </summary>
[HttpGet("getRooms")]
public Task<IActionResult> GetRoomsAsync() => service.GetRoomsAsync();

/// <summary>
/// 获取聊天室消息
/// </summary>
[HttpGet("getRoomMessages")]
public Task<IActionResult> GetRoomMessagesAsync(Guid roomID, int page = 1, int size = 50) => service.GetRoomMessagesAsync(roomID, page, size);

/// <summary>
/// 发送聊天室消息
/// </summary>
[HttpPost("sendRoomMessage")]
public Task<IActionResult> SendRoomMessageAsync([FromBody]ChatMessageSaveDto dto) => service.SendRoomMessageAsync(dto);

/// <summary>
/// 获取聊天用户
/// </summary>
[HttpGet("getUsers")]
public Task<IActionResult> GetUsersAsync(string? keyword = null) => service.GetUsersAsync(keyword);

/// <summary>
/// 获取私聊消息
/// </summary>
[HttpGet("getPrivateMessages")]
public Task<IActionResult> GetPrivateMessagesAsync(Guid userID, int page = 1, int size = 50) => service.GetPrivateMessagesAsync(userID, page, size);

/// <summary>
/// 发送私聊消息
/// </summary>
[HttpPost("sendPrivateMessage")]
public Task<IActionResult> SendPrivateMessageAsync([FromBody]PrivateMessageSaveDto dto) => service.SendPrivateMessageAsync(dto);

/// <summary>
/// 标记私聊消息已读
/// </summary>
[HttpPost("markPrivateMessagesRead")]
public Task<IActionResult> MarkPrivateMessagesReadAsync(Guid userID) => service.MarkPrivateMessagesReadAsync(userID);

/// <summary>
/// 获取未读数量
/// </summary>
[HttpGet("getUnreadCounts")]
public Task<IActionResult> GetUnreadCountsAsync() => service.GetUnreadCountsAsync();

}

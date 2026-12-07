using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/chat")]
public sealed class ChatApiController(ChatService service) : ControllerBase
{
[HttpGet("getRooms")]
public Task<IActionResult> GetRoomsAsync() => service.GetRoomsAsync();

[HttpGet("getRoomMessages")]
public Task<IActionResult> GetRoomMessagesAsync(Guid roomID, int page = 1, int size = 50) => service.GetRoomMessagesAsync(roomID, page, size);

[HttpPost("sendRoomMessage")]
public Task<IActionResult> SendRoomMessageAsync([FromBody]ChatMessageSaveDto dto) => service.SendRoomMessageAsync(dto);

[HttpGet("getUsers")]
public Task<IActionResult> GetUsersAsync(string? keyword = null) => service.GetUsersAsync(keyword);

[HttpGet("getPrivateMessages")]
public Task<IActionResult> GetPrivateMessagesAsync(Guid userID, int page = 1, int size = 50) => service.GetPrivateMessagesAsync(userID, page, size);

[HttpPost("sendPrivateMessage")]
public Task<IActionResult> SendPrivateMessageAsync([FromBody]PrivateMessageSaveDto dto) => service.SendPrivateMessageAsync(dto);

[HttpPost("markPrivateMessagesRead")]
public Task<IActionResult> MarkPrivateMessagesReadAsync(Guid userID) => service.MarkPrivateMessagesReadAsync(userID);

[HttpGet("getUnreadCounts")]
public Task<IActionResult> GetUnreadCountsAsync() => service.GetUnreadCountsAsync();

}
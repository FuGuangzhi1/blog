using Blog.Fu.API.Utilities.Hubs;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

using Microsoft.AspNetCore.SignalR;

namespace Blog.Fu.API.Services;
[NonController]

// 新增人：fgz
// 新增时间：2026-12-04 11:05
// 新增内容：聊天服务。补齐“实时技术 - 聊天室 / 好友聊天”两个菜单：
//           聊天室消息落库并通过 SignalR 分组广播；私聊使用 Chat 表保存，通过用户分组推送。
/// <summary>
/// 聊天服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
/// <param name="hubContext"></param>
public sealed partial class ChatService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IHubContext<ChatHub, IChatClient>? hubContext = null) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private static readonly JsonSerializerOptions webJsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// 消息实体转 DTO
    /// </summary>
    /// <param name="message"></param>
    /// <param name="userNames"></param>
    /// <returns></returns>
    private static ChatMessageDto ToChatMessageDto(ChatRoomMessage message,
        Dictionary<Guid, string> userNames) => new()
        {
            ID = message.ID,
            RoomID = message.ChatRoomID,
            SendUserID = message.SendUserID,
            SendUserName = userNames.GetValueOrDefault(message.SendUserID),
            Content = message.Content,
            FileURL = message.FileURL,
            ContentType = message.ContentType,
            CreateTime = message.CreateTime
        };

    /// <summary>
    /// 批量获取用户显示名
    /// </summary>
    /// <param name="userIDs"></param>
    /// <returns></returns>
    private async Task<Dictionary<Guid, string>> GetUserNamesAsync(List<Guid> userIDs)
    {
        if (userIDs.Count == 0)
        {
            return [];
        }

        List<Guid?> queryIDs = userIDs.Distinct().Select(x => (Guid?)x).ToList();
        List<User> users = await dBContext.Users.AsNoTracking()
            .Where(x => queryIDs.Contains(x.ID))
            .ToListAsync();

        return users.ToDictionary(
            x => x.ID,
            x => x.NickName ?? x.Name ?? x.Account ?? "未知用户");
    }

    /// <summary>
    /// 从 JWT 的 User 声明中解析当前用户 ID
    /// </summary>
    /// <returns></returns>
    private Guid GetCurrentUserID() => HttpContext.GetUserId();
}

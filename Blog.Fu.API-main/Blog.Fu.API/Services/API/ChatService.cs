using Blog.Fu.API.Utilities.Hubs;
using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

using Microsoft.AspNetCore.SignalR;

namespace Blog.Fu.API.Services.API;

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
public sealed class ChatService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    IHubContext<ChatHub, IChatClient> hubContext) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private static readonly JsonSerializerOptions webJsonOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// 聊天室列表（没有聊天室时自动创建公共聊天室）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetRoomsAsync()
    {
        List<ChatRoom> rooms = await dBContext.ChatRooms.AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.CreateTime)
            .ToListAsync();

        if (rooms.Count == 0)
        {
            ChatRoom room = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Name = "公共聊天室",
                Description = "欢迎来到公共聊天室"
            };
            room.InitDomainEntity();
            _ = await dBContext.ChatRooms.AddAsync(room);
            _ = await dBContext.SaveChangesAsync();
            rooms.Add(room);
        }

        Guid[] roomIDs = rooms.Select(x => x.ID!.Value).ToArray();
        Guid?[] roomIDsNullable = roomIDs.Select(x => (Guid?)x).ToArray();
        List<ChatRoomMessage> messages = await dBContext.ChatRoomMessages.AsNoTracking()
            .Where(x => !x.IsDeleted && roomIDsNullable.Contains(x.ChatRoomID))
            .OrderBy(x => x.CreateTime)
            .ToListAsync();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync(messages.Select(x => x.SendUserID).ToList());

        List<ChatRoomDto> result = rooms.Select(room =>
        {
            List<ChatRoomMessage> roomMessages = messages
                .Where(x => x.ChatRoomID == room.ID)
                .ToList();
            ChatRoomMessage? last = roomMessages.LastOrDefault();
            return new ChatRoomDto
            {
                ID = room.ID!.Value,
                Name = room.Name,
                Description = room.Description,
                MessageCount = roomMessages.Count,
                LastMessage = last is null ? null : ToChatMessageDto(last, userNames)
            };
        }).ToList();

        return Succee(data: result);
    }

    /// <summary>
    /// 聊天室历史消息（按时间正序返回最近 size 条）
    /// </summary>
    /// <param name="roomID"></param>
    /// <param name="page"></param>
    /// <param name="size"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetRoomMessagesAsync(Guid roomID, int page = 1, int size = 50)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        bool roomExists = await dBContext.ChatRooms
            .AnyAsync(x => x.ID == roomID && !x.IsDeleted);
        if (!roomExists)
        {
            return Error(message: "聊天室不存在", state: 404);
        }

        List<ChatRoomMessage> messages = await dBContext.ChatRoomMessages.AsNoTracking()
            .Where(x => x.ChatRoomID == roomID && !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
        messages.Reverse();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync(messages.Select(x => x.SendUserID).ToList());
        List<ChatMessageDto> items = messages.Select(x => ToChatMessageDto(x, userNames)).ToList();
        return Succee(data: items);
    }

    /// <summary>
    /// 发送聊天室消息
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<IActionResult> SendRoomMessageAsync(ChatMessageSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            return Error(message: "消息内容不能为空", state: 400);
        }

        Guid userID = GetCurrentUserID();
        if (userID == Guid.Empty)
        {
            return Error(message: "登录信息已失效，请重新登录", state: 401);
        }

        bool roomExists = await dBContext.ChatRooms
            .AnyAsync(x => x.ID == dto.RoomID && !x.IsDeleted);
        if (!roomExists)
        {
            return Error(message: "聊天室不存在", state: 404);
        }

        ChatRoomMessage message = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            ChatRoomID = dto.RoomID,
            SendUserID = userID,
            Content = dto.Content.Trim(),
            FileURL = dto.FileURL,
            ContentType = dto.ContentType
        };
        message.InitDomainEntity();
        _ = await dBContext.ChatRoomMessages.AddAsync(message);
        _ = await dBContext.SaveChangesAsync();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync([userID]);
        ChatMessageDto result = ToChatMessageDto(message, userNames);

        await hubContext.Clients.Group(HubGroups.Room(dto.RoomID))
            .ReceiveMessageJSON(JsonSerializer.Serialize(result, webJsonOptions));

        return Succee(message: "发送成功", data: result);
    }

    /// <summary>
    /// 可私聊的用户列表
    /// </summary>
    /// <param name="keyword"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetUsersAsync(string? keyword = null)
    {
        Guid currentUserID = GetCurrentUserID();
        IQueryable<User> query = dBContext.Users.AsNoTracking()
            .Where(x => !x.IsDeleted && x.ID != currentUserID);

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x =>
                (x.Account != null && x.Account.Contains(key)) ||
                (x.Name != null && x.Name.Contains(key)) ||
                (x.NickName != null && x.NickName.Contains(key)) ||
                (x.Email != null && x.Email.Contains(key)));
        }

        List<ChatUserDto> users = await query
            .OrderBy(x => x.Account)
            .Take(100)
            .Select(x => new ChatUserDto
            {
                ID = x.ID!.Value,
                Account = x.Account,
                Name = x.Name,
                NickName = x.NickName,
                AvatarUrl = x.AvatarUrl
            })
            .ToListAsync();

        return Succee(data: users);
    }

    /// <summary>
    /// 与指定用户的私聊记录（按时间正序返回最近 size 条）
    /// </summary>
    /// <param name="userID"></param>
    /// <param name="page"></param>
    /// <param name="size"></param>
    /// <returns></returns>
    public async Task<IActionResult> GetPrivateMessagesAsync(Guid userID, int page = 1, int size = 50)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return Error(message: "登录信息已失效，请重新登录", state: 401);
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        List<Chat> messages = await dBContext.Chats.AsNoTracking()
            .Where(x => !x.IsDeleted &&
                ((x.UserID == currentUserID && x.ObjectID == userID) ||
                 (x.UserID == userID && x.ObjectID == currentUserID)))
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
        messages.Reverse();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync(
            messages.Select(x => x.UserID).Concat([currentUserID, userID]).ToList());

        List<PrivateMessageDto> items = messages.Select(x => new PrivateMessageDto
        {
            ID = x.ID!.Value,
            FromUserID = x.UserID,
            ToUserID = x.ObjectID,
            FromUserName = userNames.GetValueOrDefault(x.UserID),
            ToUserName = userNames.GetValueOrDefault(x.ObjectID),
            Content = x.ChatContent,
            FileURL = x.FileURL,
            ContentType = x.ContentType,
            IsRead = x.IsRead,
            CreateTime = x.CreateTime
        }).ToList();

        return Succee(data: items);
    }

    /// <summary>
    /// 发送私聊消息
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<IActionResult> SendPrivateMessageAsync(PrivateMessageSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Content))
        {
            return Error(message: "消息内容不能为空", state: 400);
        }

        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return Error(message: "登录信息已失效，请重新登录", state: 401);
        }

        if (dto.ToUserID == Guid.Empty || dto.ToUserID == currentUserID)
        {
            return Error(message: "接收人无效", state: 400);
        }

        bool receiverExists = await dBContext.Users
            .AnyAsync(x => x.ID == dto.ToUserID && !x.IsDeleted);
        if (!receiverExists)
        {
            return Error(message: "接收人不存在", state: 404);
        }

        Chat chat = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = currentUserID,
            ObjectID = dto.ToUserID,
            ChatContent = dto.Content.Trim(),
            FileURL = dto.FileURL,
            ContentType = dto.ContentType,
            IsReceived = true,
            IsRead = false
        };
        chat.InitDomainEntity();
        _ = await dBContext.Chats.AddAsync(chat);
        _ = await dBContext.SaveChangesAsync();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync([currentUserID, dto.ToUserID]);
        PrivateMessageDto result = new()
        {
            ID = chat.ID!.Value,
            FromUserID = currentUserID,
            ToUserID = dto.ToUserID,
            FromUserName = userNames.GetValueOrDefault(currentUserID),
            ToUserName = userNames.GetValueOrDefault(dto.ToUserID),
            Content = chat.ChatContent,
            FileURL = chat.FileURL,
            ContentType = chat.ContentType,
            IsRead = false,
            CreateTime = chat.CreateTime
        };

        string json = JsonSerializer.Serialize(result, webJsonOptions);
        await hubContext.Clients.Groups([HubGroups.User(dto.ToUserID), HubGroups.User(currentUserID)])
            .ReceivePrivateMessageJSON(json);

        return Succee(message: "发送成功", data: result);
    }

    /// <summary>
    /// 把指定用户发来的私聊消息标记为已读
    /// </summary>
    /// <param name="userID"></param>
    /// <returns></returns>
    public async Task<IActionResult> MarkPrivateMessagesReadAsync(Guid userID)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return Error(message: "登录信息已失效，请重新登录", state: 401);
        }

        List<Chat> messages = await dBContext.Chats.AsTracking()
            .Where(x => !x.IsDeleted &&
                x.UserID == userID &&
                x.ObjectID == currentUserID &&
                !x.IsRead)
            .ToListAsync();

        if (messages.Count == 0)
        {
            return Succee(data: new { count = 0 });
        }

        DateTime now = DateTime.Now;
        foreach (Chat message in messages)
        {
            message.IsRead = true;
            message.IsReceived = true;
            message.UpdateTime = now;
        }
        _ = await dBContext.SaveChangesAsync();

        return Succee(data: new { count = messages.Count });
    }

    /// <summary>
    /// 当前用户未读私聊数量（按发送人分组）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetUnreadCountsAsync()
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return Succee(data: Array.Empty<object>());
        }

        var items = await dBContext.Chats.AsNoTracking()
            .Where(x => !x.IsDeleted && x.ObjectID == currentUserID && !x.IsRead)
            .GroupBy(x => x.UserID)
            .Select(x => new { userID = x.Key, count = x.Count() })
            .ToListAsync();

        return Succee(data: items);
    }

    /// <summary>
    /// 消息实体转 DTO
    /// </summary>
    /// <param name="message"></param>
    /// <param name="userNames"></param>
    /// <returns></returns>
    private static ChatMessageDto ToChatMessageDto(ChatRoomMessage message,
        Dictionary<Guid, string> userNames) => new()
        {
            ID = message.ID!.Value,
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
            x => x.ID!.Value,
            x => x.NickName ?? x.Name ?? x.Account ?? "未知用户");
    }

    /// <summary>
    /// 从 JWT 的 User 声明中解析当前用户 ID
    /// </summary>
    /// <returns></returns>
    private Guid GetCurrentUserID() => HttpContext.GetUserId();
}

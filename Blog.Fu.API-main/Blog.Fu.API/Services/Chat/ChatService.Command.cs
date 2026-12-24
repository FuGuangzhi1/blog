using Blog.Fu.API.Utilities.Hubs;
using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

public sealed partial class ChatService
{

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
        // 修改人：fgz
        // 修改时间：2026-12-25 09:30
        // 修改内容：限制聊天室消息长度与数据库列长度一致，避免 SQL Server 超长报错。
        if (dto.Content.Trim().Length > 500)
        {
            return Error(message: "消息内容不能超过 500 个字符", state: 400);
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

        if (hubContext is not null)
        {
            await hubContext.Clients.Group(HubGroups.Room(dto.RoomID))
                .ReceiveMessageJSON(JsonSerializer.Serialize(result, webJsonOptions));
        }

        return Success(message: "发送成功", data: result);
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
        // 修改人：fgz
        // 修改时间：2026-12-25 09:30
        // 修改内容：限制私聊消息长度与 Chat.ChatContent 列长度一致。
        if (dto.Content.Trim().Length > 300)
        {
            return Error(message: "消息内容不能超过 300 个字符", state: 400);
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
            ID = chat.ID,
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

        if (hubContext is not null)
        {
            string json = JsonSerializer.Serialize(result, webJsonOptions);
            await hubContext.Clients.Groups([HubGroups.User(dto.ToUserID), HubGroups.User(currentUserID)])
                .ReceivePrivateMessageJSON(json);
        }

        return Success(message: "发送成功", data: result);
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
            return Success(data: new { count = 0 });
        }

        DateTime now = DateTime.Now;
        foreach (Chat message in messages)
        {
            message.IsRead = true;
            message.IsReceived = true;
            message.UpdateTime = now;
        }
        _ = await dBContext.SaveChangesAsync();

        // 新增人：fgz
        // 新增时间：2026-12-25 09:30
        // 新增内容：把已读回执推送给原发送方，让发送方界面实时把消息标记为已读。
        if (hubContext is not null)
        {
            string json = JsonSerializer.Serialize(new
            {
                fromUserID = userID,
                toUserID = currentUserID,
                count = messages.Count
            }, webJsonOptions);
            await hubContext.Clients.Group(HubGroups.User(userID))
                .ReceivePrivateMessagesReadJSON(json);
        }

        return Success(data: new { count = messages.Count });
    }

}
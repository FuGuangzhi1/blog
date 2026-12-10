using Blog.Fu.EFCore.Data.DefaultDataConfig;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

public sealed partial class ChatService
{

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

        Guid[] roomIDs = rooms.Select(x => x.ID).ToArray();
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
                ID = room.ID,
                Name = room.Name,
                Description = room.Description,
                MessageCount = roomMessages.Count,
                LastMessage = last is null ? null : ToChatMessageDto(last, userNames)
            };
        }).ToList();

        return Success(data: result);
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
        return Success(data: items);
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
                ID = x.ID,
                Account = x.Account,
                Name = x.Name,
                NickName = x.NickName,
                AvatarUrl = x.AvatarUrl
            })
            .ToListAsync();

        return Success(data: users);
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
            ID = x.ID,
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

        return Success(data: items);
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
            return Success(data: Array.Empty<object>());
        }

        var items = await dBContext.Chats.AsNoTracking()
            .Where(x => !x.IsDeleted && x.ObjectID == currentUserID && !x.IsRead)
            .GroupBy(x => x.UserID)
            .Select(x => new { userID = x.Key, count = x.Count() })
            .ToListAsync();

        return Success(data: items);
    }

}
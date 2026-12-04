namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-04 10:35
// 新增内容：个人中心、仪表盘、图库、聊天室、私聊与角色授权所需的入参/出参 DTO。

/// <summary>
/// 当前登录用户资料
/// </summary>
public sealed class UserProfileDto
{
    public Guid ID { get; set; }
    public string? Account { get; set; }
    public string? Name { get; set; }
    public string? NickName { get; set; }
    public string? Email { get; set; }
    public string? Sex { get; set; }
    public int Age { get; set; }
    public string? Hobby { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GitHub { get; set; }
    public string? UserAvatar { get; set; }
    public string? AvatarUrl { get; set; }
    public List<string> Roles { get; set; } = [];
    public DateTime CreateTime { get; set; }
    public DateTime? LastLoginDate { get; set; }
}

/// <summary>
/// 修改个人资料入参
/// </summary>
public sealed class UpdateProfileDto
{
    public string? Name { get; set; }
    public string? NickName { get; set; }
    public string? Email { get; set; }
    public string? Sex { get; set; }
    public int Age { get; set; }
    public string? Hobby { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GitHub { get; set; }
    public string? AvatarUrl { get; set; }
}

/// <summary>
/// 修改密码入参
/// </summary>
public sealed class ChangePasswordDto
{
    public string? OldPassword { get; set; }
    public string? NewPassword { get; set; }
}

/// <summary>
/// 仪表盘统计
/// </summary>
public sealed class DashboardSummaryDto
{
    public int ArticleCount { get; set; }
    public int CommentCount { get; set; }
    public int DiaryCount { get; set; }
    public int UserCount { get; set; }
    public int PictureCount { get; set; }
    public List<DashboardArticleDto> RecentArticles { get; set; } = [];
    public List<DashboardCommentDto> RecentComments { get; set; } = [];
    public List<DashboardDiaryDto> RecentDiaries { get; set; } = [];
}

/// <summary>
/// 仪表盘文章条目
/// </summary>
public sealed class DashboardArticleDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public long Heat { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 仪表盘评论条目
/// </summary>
public sealed class DashboardCommentDto
{
    public Guid ID { get; set; }
    public string? Content { get; set; }
    public string? AuthorName { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 仪表盘日记条目
/// </summary>
public sealed class DashboardDiaryDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? Mood { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 图库条目
/// </summary>
public sealed class PictureDto
{
    public Guid ID { get; set; }
    public string? FileName { get; set; }
    public string? Url { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 聊天室
/// </summary>
public sealed class ChatRoomDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public int MessageCount { get; set; }
    public ChatMessageDto? LastMessage { get; set; }
}

/// <summary>
/// 聊天室消息
/// </summary>
public sealed class ChatMessageDto
{
    public Guid ID { get; set; }
    public Guid RoomID { get; set; }
    public Guid SendUserID { get; set; }
    public string? SendUserName { get; set; }
    public string? Content { get; set; }
    public string? FileURL { get; set; }
    public int ContentType { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 发送聊天室消息入参
/// </summary>
public sealed class ChatMessageSaveDto
{
    public Guid RoomID { get; set; }
    public string? Content { get; set; }
    public string? FileURL { get; set; }
    public int ContentType { get; set; }
}

/// <summary>
/// 可私聊的用户
/// </summary>
public sealed class ChatUserDto
{
    public Guid ID { get; set; }
    public string? Account { get; set; }
    public string? Name { get; set; }
    public string? NickName { get; set; }
    public string? AvatarUrl { get; set; }
    public bool Online { get; set; }
}

/// <summary>
/// 私聊消息
/// </summary>
public sealed class PrivateMessageDto
{
    public Guid ID { get; set; }
    public Guid FromUserID { get; set; }
    public Guid ToUserID { get; set; }
    public string? FromUserName { get; set; }
    public string? ToUserName { get; set; }
    public string? Content { get; set; }
    public string? FileURL { get; set; }
    public bool ContentType { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 发送私聊消息入参
/// </summary>
public sealed class PrivateMessageSaveDto
{
    public Guid ToUserID { get; set; }
    public string? Content { get; set; }
    public string? FileURL { get; set; }
    public bool ContentType { get; set; }
}

/// <summary>
/// 角色授权入参
/// </summary>
public sealed class RoleResourceSaveDto
{
    public Guid RoleID { get; set; }
    public List<Guid> ResourceIDs { get; set; } = [];
}

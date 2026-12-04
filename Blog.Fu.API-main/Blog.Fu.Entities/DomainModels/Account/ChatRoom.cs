namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 聊天室
/// </summary>
[Table("ChatRoom")]
public class ChatRoom : BaseModel
{

    // 聊天室名称
    public string? Name { get; set; }

    // 聊天室描述
    public string? Description { get; set; }

    [JsonIgnore] public ICollection<ChatRoomMessage> Messages { get; set; } = [];
    [JsonIgnore] public ICollection<ChatRoomUser> Users { get; set; } = [];
}

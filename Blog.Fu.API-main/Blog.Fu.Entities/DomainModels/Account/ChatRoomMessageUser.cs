namespace Blog.Fu.Entities.DomainModels.Account;

public class ChatRoomMessageUser : ISoftDelete, IEntityCommon
{
    public Guid ChatRoomMessageID { get; set; }
    public Guid UserID { get; set; }
    /// <summary>
    /// 关系
    /// </summary>
    public int Relationship { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }

    [JsonIgnore] public ChatRoomMessage? Message { get; set; }
    [JsonIgnore] public User? User { get; set; }
}

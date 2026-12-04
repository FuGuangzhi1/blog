namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 用户聊天记录表
/// </summary>
[Table("Chat")]
public class Chat : BaseModel
{
    /// <summary>
    /// 私聊内容
    /// </summary>
    [MaxLength(length: 300)]
    public string? ChatContent { get; set; }
    /// <summary>
    ///文件地址
    /// </summary>
    [MaxLength(length: 300)]
    public string? FileURL { get; set; }
    /// <summary>
    /// 用户
    /// </summary>
    public Guid UserID { get; set; }
    /// <summary>
    /// 用户对象
    /// </summary>
    public Guid ObjectID { get; set; }
    /// <summary>
    /// 文字或者图片 True文字 false图片
    /// </summary>
    public bool ContentType { get; set; }

    // 是否已经接收
    public bool IsReceived { get; set; }

    // 是否已读取
    public bool IsRead { get; set; }


    [JsonIgnore, ForeignKey(nameof(UserID))] public User? Sender { get; set; }
    [JsonIgnore, ForeignKey(nameof(ObjectID))] public User? Receiver { get; set; }
}

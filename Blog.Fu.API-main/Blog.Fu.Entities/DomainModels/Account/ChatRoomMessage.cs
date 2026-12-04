namespace Blog.Fu.Entities.DomainModels.Account
{
    public class ChatRoomMessage : BaseModel
    {
        /// <summary>
        ///文件地址
        /// </summary>
        [MaxLength(length: 300)]
        public string? FileURL { get; set; }
        // 消息内容
        [MaxLength(length: 500)]
        public string? Content { get; set; }

        // 发送人ID
        public Guid SendUserID { get; set; }
        // 聊天室 ID
        public Guid ChatRoomID { get; set; }
        /// <summary>
        /// 消息类型：文字、语音、图片、文件等
        /// </summary>
        public int ContentType { get; set; }

    [JsonIgnore] public ChatRoom? ChatRoom { get; set; }
    [JsonIgnore, ForeignKey(nameof(SendUserID))] public User? SendUser { get; set; }
    [JsonIgnore] public ICollection<ChatRoomMessageUser> MessageUsers { get; set; } = [];
    }
}

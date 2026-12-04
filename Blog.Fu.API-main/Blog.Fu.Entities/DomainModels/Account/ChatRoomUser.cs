namespace Blog.Fu.Entities.DomainModels.Account
{
    public class ChatRoomUser : ISoftDelete, IEntityCommon
    {
        // 聊天室 ID
        public Guid ChatRoomId { get; set; }

        // 用户 ID
        public Guid UserId { get; set; }

        // 加入聊天室的日期
        public DateTime JoinedDate { get; set; }

        // 在聊天室中的备注名
        public string? Nickname { get; set; }

        // 用户/聊天室的关联状态（比如是否被封禁）
        public int Status { get; set; }
        /// <summary>
        /// 身份
        /// </summary>
        public int Identity { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateTime { get; set; }
        public DateTime? UpdateTime { get; set; }
        public Guid? CreatorID { get; set; }
        public string? Creator { get; set; }
        public Guid? LastModifiedID { get; set; }
        public string? LastModified { get; set; }

    [JsonIgnore] public ChatRoom? ChatRoom { get; set; }
    [JsonIgnore] public User? User { get; set; }
    }
}

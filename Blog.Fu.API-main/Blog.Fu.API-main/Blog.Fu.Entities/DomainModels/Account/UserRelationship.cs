namespace Blog.Fu.Entities.DomainModels.Account;

/// <summary>
/// 用户关系表
/// </summary>
[Table("UserRelationship")]
public class UserRelationship : ISoftDelete, IEntityCommon
{
    /// <summary>
    /// 用户
    /// </summary>
    public Guid UserID { get; set; }
    /// <summary>
    /// 用户对象
    /// </summary>
    public Guid ObjectID { get; set; }
    /// <summary>
    /// 用户关系
    /// </summary>
    [MaxLength(length: 50)]
    public string? Relationship { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }
}


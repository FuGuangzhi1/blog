using Blog.Fu.Entities.DomainModels.Account;
namespace Blog.Fu.Entities.DomainModels.Jurisdiction;
/// <summary>
/// 用户角色表
/// </summary>
[Table("UserRoles")]
public class UserRole : ISoftDelete, IEntityCommon
{
    public Guid? UserId { get; set; } = Guid.Empty;
    public Guid? RoleId { get; set; } = Guid.Empty;
    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }

    [JsonIgnore] public User? User { get; set; }
    [JsonIgnore] public Role? Role { get; set; }
}

global using System.Text.Json.Serialization;

namespace Blog.Fu.Entities.DomainModels.Jurisdiction;
/// <summary>
/// 角色动作访问关系表
/// </summary>
[Table("RoleAccessControl")]
public class RoleAccessControl : ISoftDelete, IEntityCommon
{
    public Guid? AccessControlID { get; set; } = Guid.Empty;
    public Guid? RoleID { get; set; } = Guid.Empty;
    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }

    [JsonIgnore] public Role? Role { get; set; }
    [JsonIgnore] public AccessControl? AccessControl { get; set; }
}

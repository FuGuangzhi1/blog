namespace Blog.Fu.Entities.DomainModels.Jurisdiction;
/// <summary>
/// 角色资源关系表
/// </summary>
[Table("RoleResource")]
public class RoleResource : ISoftDelete, IEntityCommon
{
    public Guid? RoleID { get; set; } = Guid.Empty;
    public Guid? ResourceID { get; set; } = Guid.Empty;
    [JsonIgnore]
    public bool IsDeleted { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }

    [JsonIgnore] public Role? Role { get; set; }
    [JsonIgnore] public Resource? Resource { get; set; }
}

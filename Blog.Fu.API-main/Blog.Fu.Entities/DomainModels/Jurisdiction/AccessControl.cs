namespace Blog.Fu.Entities.DomainModels.Jurisdiction;
/// <summary>
/// 访问权限控制
/// </summary>
[Table("AccessControl")]
public class AccessControl : BaseModel
{
    public string ActionName { get; set; } = null!;

    [JsonIgnore] public ICollection<RoleAccessControl> RoleAccessControls { get; set; } = [];
}

using Blog.Fu.Entities.DomainModels.Account;
namespace Blog.Fu.Entities.DomainModels.Jurisdiction;
/// <summary>
/// 角色表
/// </summary>
[Table("Role")]
public class Role : BaseModel
{
    [Required]
    public string RoleName { get; set; } = null!;
    public string RoleDescribe { get; set; } = null!;

    [JsonIgnore] public ICollection<UserRole> UserRoles { get; set; } = [];
    [JsonIgnore] public ICollection<RoleResource> RoleResources { get; set; } = [];
}

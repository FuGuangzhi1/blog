namespace Blog.Fu.Entities.DomainModels.Jurisdiction;

/// <summary>
/// 资源表
/// </summary>
[Table("Resource")]
public class Resource : BaseModel
{
    [Required]
    public string ResourceName { get; set; } = null!;
    public Guid? ParentID { get; set; } = default!;
    public string Path { get; set; } = null!;
    public long Level { get; set; } = 0;
    public string Icon { get; set; } = null!;
    public int Sort { get; set; } = 0;

    [JsonIgnore] public Resource? Parent { get; set; }
    [JsonIgnore] public ICollection<Resource> Children { get; set; } = [];
    [JsonIgnore] public ICollection<RoleResource> RoleResources { get; set; } = [];
}
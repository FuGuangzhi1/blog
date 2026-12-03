namespace Blog.Fu.Entities.DomainModels.Ip;

/// <summary>
/// Ip管理
/// </summary>
[Table("ManagementIP")]
public class ManagementIP : BaseModel
{
    [MaxLength(length: 30)]
    public string IPAddress { get; set; } = null!;
    [MaxLength(length: 200)]
    public string Remark { get; set; } = null!;

    public Guid? ManagementIPTypeID { get; set; }
}


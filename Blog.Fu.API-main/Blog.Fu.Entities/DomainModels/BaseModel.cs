global using System.ComponentModel;
global using System.ComponentModel.DataAnnotations;
global using System.ComponentModel.DataAnnotations.Schema;

using Blog.Fu.Common.Helper.Excel.Attributes;
using Blog.Fu.Entities.DomainModels.Attributes;

namespace Blog.Fu.Entities.DomainModels;

/// <summary>
/// Domain Entity
/// </summary>
public class BaseModel : IEntityCommon, ISoftDelete
{
    /// <summary>
    /// primary key
    /// </summary>
    [Key]
    [Description("唯一身份标识")]
    public Guid? ID { get; set; }

    /// <summary>
    /// Create time
    /// </summary>
    [Type(TypeName.Date)]
    [Title("创建时间")]
    [Description("创建时间")]
    [Sort(998)]
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// Update  time
    /// </summary>
    [Type(TypeName.Date)]
    [Title("修改时间")]
    [Description("修改时间")]
    [Sort(999)]
    public DateTime? UpdateTime { get; set; }

    /// <summary>
    /// Soft delete
    /// </summary>
    [JsonIgnore]
    [Description("是否软删除")]
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public Guid? CreatorID { get; set; }

    /// <summary>
    /// 创建人名字
    /// </summary>
    [Type(TypeName.String)]
    [Description("创建人")]
    public string? Creator { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public Guid? LastModifiedID { get; set; }

    /// <summary>
    /// 最后修改人
    /// </summary>
    [Type(TypeName.String)]
    [Description("最后修改人")]
    public string? LastModified { get; set; }
}

/// <summary>
/// Domain Entity
/// </summary>
public record BaseModelRecord : IEntityCommon, ISoftDelete
{
    /// <summary>
    /// primary key
    /// </summary>
    [Key]
    [Description("唯一身份标识")]
    public Guid? ID { get; set; }

    /// <summary>
    /// Create time
    /// </summary>
    [Type(TypeName.Date)]
    [Title("创建时间")]
    [Description("创建时间")]
    [Sort(998)]
    public DateTime CreateTime { get; set; }

    /// <summary>
    /// Update  time
    /// </summary>
    [Type(TypeName.Date)]
    [Title("修改时间")]
    [Description("修改时间")]
    [Sort(999)]
    public DateTime? UpdateTime { get; set; }

    /// <summary>
    /// Soft delete
    /// </summary>
    [JsonIgnore]
    [Description("是否软删除")]
    public bool IsDeleted { get; set; }

    /// <summary>
    /// 创建人ID
    /// </summary>
    public Guid? CreatorID { get; set; }

    /// <summary>
    /// 创建人名字
    /// </summary>
    [Type(TypeName.String)]
    [Description("创建人")]
    public string? Creator { get; set; }

    /// <summary>
    /// 最后修改人ID
    /// </summary>
    public Guid? LastModifiedID { get; set; }

    /// <summary>
    /// 最后修改人
    /// </summary>
    [Type(TypeName.String)]
    [Description("最后修改人")]
    public string? LastModified { get; set; }
}

/// <summary>
/// Must be field
/// </summary>
public interface IEntityCommon
{
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
    public Guid? CreatorID { get; set; }
    public string? Creator { get; set; }
    public Guid? LastModifiedID { get; set; }
    public string? LastModified { get; set; }
}

/// <summary>
/// Soft delete flag
/// </summary>
public interface ISoftDelete
{
    public bool IsDeleted { get; set; }
}

using Blog.Fu.Entities.DomainModels.Attributes;

namespace Blog.Fu.Entities.DomainModels.Log;

/// <summary>
/// 日志
/// </summary>
[Table("DiaryRecord")]
public class DiaryRecord : BaseModel
{
    [Description("日志内容")]
    [Type(TypeName.String)]
    public string? Content { get; set; }
    [Description("日志类型")]
    [Type(TypeName.ForeignKey)]
    public Guid? DiaryRecordTypeID { get; set; }
}

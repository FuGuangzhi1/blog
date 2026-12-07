namespace Blog.Fu.Entities.DomainModels.Demo;

// 新增人：fgz
// 新增时间：2026-12-08 09:40
// 新增内容：业务开发规范示例实体。故意保持最小字段，演示 DTO、软删除、分页、
//           附件上传和审计字段的标准写法。
[Table("DemoItem")]
public class DemoItem : BaseModel
{
    [MaxLength(120)]
    public string? Title { get; set; }

    [MaxLength(1000)]
    public string? Content { get; set; }

    public bool IsEnabled { get; set; } = true;

    [MaxLength(500)]
    public string? AttachmentUrl { get; set; }

    [MaxLength(200)]
    public string? AttachmentName { get; set; }
}

namespace Blog.Fu.Entities.DtoModels.Demo;

// 新增人：fgz
// 新增时间：2026-12-08 09:42
// 新增内容：功能演示模块 DTO。列表与详情共用；保存入参与上传结果分开，便于前端复用。
public sealed class DemoItemDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? Content { get; set; }
    public bool IsEnabled { get; set; }
    public string? AttachmentUrl { get; set; }
    public string? AttachmentName { get; set; }
    public DateTime CreateTime { get; set; }
    public DateTime? UpdateTime { get; set; }
}

public sealed class DemoItemSaveDto
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string? AttachmentUrl { get; set; }
    public string? AttachmentName { get; set; }
}

public sealed class DemoUploadResult
{
    public string Url { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public long Size { get; set; }
}

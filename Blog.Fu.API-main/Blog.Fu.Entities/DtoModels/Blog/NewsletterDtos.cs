namespace Blog.Fu.Entities.DtoModels.Blog;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：邮件订阅 DTO。
/// <summary>
/// 订阅入参
/// </summary>
public sealed class NewsletterSubscribeDto
{
    public string? Email { get; set; }
}

/// <summary>
/// 订阅者列表项
/// </summary>
public sealed class NewsletterSubscriberDto
{
    public Guid ID { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreateTime { get; set; }
}

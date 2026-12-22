namespace Blog.Fu.Entities.DomainModels.Content;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：新文章邮件订阅表，发布文章时向激活订阅者发送通知。
/// <summary>
/// 邮件订阅表
/// </summary>
[Table("NewsletterSubscriber")]
public class NewsletterSubscriber : BaseModel
{
    /// <summary>
    /// 订阅邮箱
    /// </summary>
    [MaxLength(100)]
    [EmailAddress]
    public string? Email { get; set; }

    /// <summary>
    /// 是否处于订阅状态
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// 退订令牌
    /// </summary>
    [MaxLength(64)]
    public string? Token { get; set; }
}

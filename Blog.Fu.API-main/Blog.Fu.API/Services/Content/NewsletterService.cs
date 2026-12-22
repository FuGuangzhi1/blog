using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

using System.Net;
using System.Net.Mail;

namespace Blog.Fu.API.Services;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：邮件订阅服务。支持订阅/退订、后台查看订阅者，以及新文章发布时向订阅者发送通知。
/// <summary>
/// 邮件订阅服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="mailboxService"></param>
/// <param name="configuration"></param>
/// <param name="logger"></param>
public sealed class NewsletterService(
    BlogDBContext dBContext,
    MailboxService? mailboxService = null,
    IConfiguration? configuration = null,
    ILogger<NewsletterService>? logger = null) : IAutoApi
{
    /// <summary>
    /// 订阅新文章通知（公开）
    /// </summary>
    /// <param name="dto">订阅邮箱</param>
    [Anonymity]
    public async Task<IActionResult> SubscribeAsync(NewsletterSubscribeDto dto)
    {
        string email = (dto.Email ?? string.Empty).Trim();
        if (email.Length == 0 || email.Length > 100 || !MailAddress.TryCreate(email, out _))
        {
            return Error(message: "请输入正确的邮箱地址", state: 400);
        }

        email = email.ToLowerInvariant();
        NewsletterSubscriber? subscriber = await dBContext.NewsletterSubscribers
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Email == email);
        if (subscriber is null)
        {
            subscriber = new NewsletterSubscriber
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Email = email,
                IsActive = true,
                Token = Guid.NewGuid().ToString("N")
            };
            subscriber.InitDomainEntity();
            _ = await dBContext.NewsletterSubscribers.AddAsync(subscriber);
        }
        else
        {
            subscriber.IsActive = true;
            subscriber.IsDeleted = false;
            subscriber.Token ??= Guid.NewGuid().ToString("N");
            subscriber.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "订阅成功", data: new { email });
    }

    /// <summary>
    /// 退订新文章通知（公开，凭订阅时生成的 Token）
    /// </summary>
    /// <param name="token">退订令牌</param>
    [Anonymity]
    public async Task<IActionResult> UnsubscribeAsync(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return Error(message: "退订令牌不能为空", state: 400);
        }

        NewsletterSubscriber? subscriber = await dBContext.NewsletterSubscribers
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Token == token && x.IsActive);
        if (subscriber is null)
        {
            return Warning(message: "退订链接无效或已退订");
        }

        subscriber.IsActive = false;
        subscriber.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "已退订");
    }

    /// <summary>
    /// 订阅者列表（管理员）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    [Role("主角")]
    public async Task<IActionResult> GetSubscriberListAsync(int page = 1, int size = 20)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);
        int total = await dBContext.NewsletterSubscribers.CountAsync();
        List<NewsletterSubscriberDto> items = await dBContext.NewsletterSubscribers
            .AsNoTracking()
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new NewsletterSubscriberDto
            {
                ID = x.ID,
                Email = x.Email,
                IsActive = x.IsActive,
                CreateTime = x.CreateTime
            })
            .ToListAsync();
        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 删除订阅者（管理员，软删除并停用）
    /// </summary>
    /// <param name="id">订阅记录 ID</param>
    [Role("主角")]
    public async Task<IActionResult> RemoveSubscriberAsync(Guid id)
    {
        NewsletterSubscriber? subscriber = await dBContext.NewsletterSubscribers
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (subscriber is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        subscriber.IsActive = false;
        subscriber.IsDeleted = true;
        subscriber.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 向所有激活订阅者发送新文章通知（未配置 SMTP 时静默跳过，失败不影响文章发布）
    /// </summary>
    /// <param name="title">文章标题</param>
    /// <param name="summary">文章摘要</param>
    /// <param name="articleId">文章 ID</param>
    public async Task NotifyNewArticleAsync(string title, string? summary, Guid articleId)
    {
        if (mailboxService is null)
        {
            return;
        }

        try
        {
            List<NewsletterSubscriber> subscribers = await dBContext.NewsletterSubscribers
                .AsNoTracking()
                .Where(x => x.IsActive && x.Email != null)
                .ToListAsync();
            if (subscribers.Count == 0)
            {
                return;
            }

            string baseUrl = (configuration?["Site:BaseUrl"] ?? "http://localhost:3000").TrimEnd('/');
            string link = $"{baseUrl}/blog/{articleId}";
            string subject = $"新文章：{title}";
            foreach (NewsletterSubscriber subscriber in subscribers)
            {
                string unsubscribeUrl = $"{baseUrl}/api/v1/newsletter/unsubscribe?token={subscriber.Token}";
                string html = $"<p>博客发布了新文章：</p><h3><a href=\"{link}\">{WebUtility.HtmlEncode(title)}</a></h3>"
                    + $"<p>{WebUtility.HtmlEncode(summary ?? string.Empty)}</p>"
                    + $"<p><a href=\"{unsubscribeUrl}\">退订</a></p>";
                try
                {
                    _ = mailboxService.SendMail(subscriber.Email!, "Blog.Fu", subject, html, isBodyHtml: true);
                }
                catch (Exception ex)
                {
                    logger?.LogWarning(ex, "向订阅者 {Email} 发送新文章通知失败", subscriber.Email);
                }
            }
        }
        catch (Exception ex)
        {
            logger?.LogWarning(ex, "发送新文章订阅通知失败");
        }
    }
}

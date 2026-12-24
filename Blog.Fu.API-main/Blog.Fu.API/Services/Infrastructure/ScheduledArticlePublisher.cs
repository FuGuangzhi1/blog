using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;

namespace Blog.Fu.API.Services.Infrastructure;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：定时发布后台服务。每分钟扫描到期的 Scheduled 文章，切换为 Published 并通知邮件订阅者。
/// <summary>
/// 定时发布文章后台服务
/// </summary>
/// <param name="scopeFactory"></param>
/// <param name="logger"></param>
/// <param name="publisherState">定时任务运行状态（可选）</param>
public sealed class ScheduledArticlePublisher(
    IServiceScopeFactory scopeFactory,
    ILogger<ScheduledArticlePublisher> logger,
    ScheduledPublisherState? publisherState = null) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(TimeSpan.FromMinutes(1));
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                _ = await PublishDueArticlesAsync(stoppingToken);
            }
        }
        catch (OperationCanceledException)
        {
            // 应用停止时正常退出
        }
    }

    /// <summary>
    /// 发布所有到期的定时文章，返回本次发布数量
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    public async Task<int> PublishDueArticlesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            BlogDBContext dbContext = scope.ServiceProvider.GetRequiredService<BlogDBContext>();
            NewsletterService? newsletter = scope.ServiceProvider.GetService<NewsletterService>();
            DateTime now = DateTime.Now;
            List<Article> due = await dbContext.Articles
                .AsTracking()
                .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Scheduled
                    && x.PublishTime != null && x.PublishTime <= now)
                .ToListAsync(cancellationToken);
            if (due.Count == 0)
            {
                publisherState?.RecordRun(now, 0);
                return 0;
            }

            foreach (Article article in due)
            {
                article.Status = ArticleStatus.Published;
                article.UpdateTime = now;
            }
            _ = await dbContext.SaveChangesAsync(cancellationToken);

            if (newsletter is not null)
            {
                foreach (Article article in due)
                {
                    await newsletter.NotifyNewArticleAsync(article.Title ?? string.Empty, article.Summary, article.ID);
                }
            }
            publisherState?.RecordRun(now, due.Count);
            return due.Count;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "定时发布文章失败");
            publisherState?.RecordRun(DateTime.Now, 0);
            return 0;
        }
    }
}

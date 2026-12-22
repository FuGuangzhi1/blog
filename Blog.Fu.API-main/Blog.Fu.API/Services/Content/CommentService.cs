using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

using System.Net;

namespace Blog.Fu.API.Services;
[NonController]

// 新增人：fgz
// 新增时间：2026-12-03 23:28
// 新增内容：评论模块接口。补齐公开评论列表/发表评论，以及后台删除评论。
/// <summary>
/// 评论服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed partial class CommentService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    MailboxService? mailboxService = null,
    IConfiguration? configuration = null) : IAutoApi
{
    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：评论敏感词默认列表，可通过 CommentModeration:Keywords（逗号分隔）追加，
    //           CommentModeration:Enabled=false 可关闭审核。
    private static readonly string[] DefaultSensitiveWords =
    [
        "代开发票", "办证", "博彩", "赌博", "色情", "加微信", "加V", "刷单",
        "兼职日结", "贷款秒批", "免费领取", "点击领取", "低价代购", "出售账号"
    ];

    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private async Task FillAuthorAndArticleAsync(List<CommentListDto> items)
    {
        Guid[] userIds = items
            .Select(x => x.UserID)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();
        Dictionary<Guid, string> users = [];
        if (userIds.Length > 0)
        {
            // 修改人：fgz
            // 修改时间：2026-12-04 00:50
            // 修改内容：Guid? 主键 + Contains 的表达式在 EF Core 9 下会触发 funcletizer 异常；
            //           改为先取列表再在内存组装字典，逻辑不变且更稳。
            Guid?[] userIdsNullable = userIds.Select(x => (Guid?)x).ToArray();
            List<User> userList = await dBContext.Users
                .Where(x => userIdsNullable.Contains(x.ID))
                .ToListAsync();
            users = userList.ToDictionary(x => x.ID, x => x.NickName ?? x.Name ?? "用户");
        }

        Guid[] articleIds = items
            .Where(x => x.ArticleID.HasValue)
            .Select(x => x.ArticleID!.Value)
            .Distinct()
            .ToArray();
        Dictionary<Guid, string?> articles = [];
        if (articleIds.Length > 0)
        {
            Guid?[] articleIdsNullable = articleIds.Select(x => (Guid?)x).ToArray();
            List<Article> articleList = await dBContext.Articles
                .Where(x => articleIdsNullable.Contains(x.ID))
                .ToListAsync();
            articles = articleList.ToDictionary(x => x.ID, x => x.Title);
        }

        foreach (CommentListDto item in items)
        {
            item.AuthorName = item.IsAnonymity || item.UserID == Blog.Fu.Entities.SystemUsers.GuestId
                ? "匿名"
                : users.GetValueOrDefault(item.UserID, "用户");
            item.ArticleTitle = item.ArticleID.HasValue
                ? articles.GetValueOrDefault(item.ArticleID.Value)
                : null;
        }
    }

    private Guid GetCurrentUserID()
    {
        Guid userId = HttpContext.GetUserId();
        return userId == Guid.Empty ? Blog.Fu.Entities.SystemUsers.GuestId : userId;
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：敏感词命中判断，用于决定新评论是否需要人工审核。
    private bool IsSensitiveContent(string content)
    {
        if (string.Equals(configuration?["CommentModeration:Enabled"], "false", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        List<string> words = [.. DefaultSensitiveWords];
        string? custom = configuration?["CommentModeration:Keywords"];
        if (!string.IsNullOrWhiteSpace(custom))
        {
            words.AddRange(custom.Split([',', '，', ';', '；'], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .Where(x => x.Length > 0));
        }

        return words.Any(word => content.Contains(word, StringComparison.OrdinalIgnoreCase));
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：新评论/回复邮件通知：回复通知父评论作者，否则通知文章作者；未配置 SMTP 时静默跳过。
    private async Task SendCommentNotificationAsync(Comment comment, Guid articleId)
    {
        if (mailboxService is null)
        {
            return;
        }

        try
        {
            Guid? recipientUserId = null;
            if (comment.ParentCommentID.HasValue)
            {
                Comment? parent = await dBContext.Comments
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.ID == comment.ParentCommentID.Value);
                if (parent is not null
                    && parent.UserID != Guid.Empty
                    && parent.UserID != Blog.Fu.Entities.SystemUsers.GuestId
                    && parent.UserID != comment.UserID)
                {
                    recipientUserId = parent.UserID;
                }
            }

            Article? article = await dBContext.Articles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ID == articleId && !x.IsDeleted);
            if (recipientUserId is null && article is not null && article.UserID != comment.UserID)
            {
                recipientUserId = article.UserID;
            }
            if (recipientUserId is null)
            {
                return;
            }

            User? recipient = await dBContext.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ID == recipientUserId.Value && x.Email != null && x.Email != "");
            if (string.IsNullOrWhiteSpace(recipient?.Email))
            {
                return;
            }

            string baseUrl = (configuration?["Site:BaseUrl"] ?? "http://localhost:3000").TrimEnd('/');
            string link = $"{baseUrl}/blog/{articleId}";
            string articleTitle = article?.Title ?? "文章";
            string content = WebUtility.HtmlEncode(comment.CommentContent ?? string.Empty);
            string html = $"<p>你的文章《{WebUtility.HtmlEncode(articleTitle)}》收到新评论：</p>"
                + $"<blockquote>{content}</blockquote>"
                + $"<p><a href=\"{link}\">前往查看文章</a></p>";
            _ = mailboxService.SendMail(recipient.Email, "Blog.Fu", $"新评论：{articleTitle}", html, isBodyHtml: true);
        }
        catch (Exception)
        {
            // 邮件通知失败不影响评论提交
        }
    }
}

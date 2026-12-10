using System.Text.RegularExpressions;

using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Services.AI;

// 新增人：fgz
// 新增时间：2026-12-05 09:20
// 新增内容：AI 上下文构建。前台按当前文章 + 关键词检索站点文章；后台注入统计数据与最近动态，
//           让回答基于真实内容，而不是纯聊天。
/// <summary>
/// 站点/后台 AI 上下文构建器
/// </summary>
/// <param name="dbContext"></param>
/// <param name="configuration"></param>
public sealed class AiContextBuilder(BlogDBContext dbContext, IConfiguration configuration)
{
    private const int MaxContextLength = 9000;

    /// <summary>
    /// 根据场景构建上下文
    /// </summary>
    public async Task<string> BuildAsync(AiChatRequestDto request, bool admin, CancellationToken cancellationToken)
    {
        string context = admin
            ? await BuildAdminContextAsync(cancellationToken)
            : await BuildBlogContextAsync(request, cancellationToken);
        return Truncate(context, MaxContextLength);
    }

    private async Task<string> BuildBlogContextAsync(AiChatRequestDto request, CancellationToken cancellationToken)
    {
        StringBuilder builder = new();
        string siteName = configuration["Site:Name"] ?? "付少的博客";
        string siteDescription = configuration["Site:Description"] ?? "代码 · 生活 · 思考";
        _ = builder.AppendLine($"站点：{siteName}｜{siteDescription}");

        Article? current = null;
        if (Guid.TryParse(request.ArticleId, out Guid articleId))
        {
            current = await dbContext.Articles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ID == articleId && !x.IsDeleted, cancellationToken);
        }

        if (current is not null)
        {
            _ = builder.AppendLine();
            _ = builder.AppendLine("【当前文章】");
            _ = builder.AppendLine($"标题：{current.Title}");
            _ = builder.AppendLine($"热度：{current.Heat}｜发布时间：{current.CreateTime:yyyy-MM-dd}");
            _ = builder.AppendLine($"正文：{Truncate(StripMarkdown(current.Content), 5000)}");
        }

        // summary 模式只基于当前文章，避免引入无关文章干扰。
        if (string.Equals(request.Mode, "summary", StringComparison.OrdinalIgnoreCase) && current is not null)
        {
            return builder.ToString();
        }

        string question = (request.Messages ?? [])
            .LastOrDefault(x => string.Equals(x.Role, "user", StringComparison.OrdinalIgnoreCase))
            ?.Content ?? string.Empty;
        string[] terms = ExtractTerms(question);
        List<Article> matched = [];
        foreach (string term in terms)
        {
            List<Article> found = await dbContext.Articles
                .AsNoTracking()
                .Where(x => !x.IsDeleted
                    && ((x.Title != null && x.Title.Contains(term))
                        || (x.Content != null && x.Content.Contains(term))))
                .OrderByDescending(x => x.Heat)
                .ThenByDescending(x => x.CreateTime)
                .Take(3)
                .ToListAsync(cancellationToken);
            foreach (Article article in found)
            {
                if (matched.All(x => x.ID != article.ID))
                {
                    matched.Add(article);
                }
            }
        }

        if (matched.Count == 0)
        {
            matched = await dbContext.Articles
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreateTime)
                .Take(5)
                .ToListAsync(cancellationToken);
        }

        if (matched.Count > 0)
        {
            _ = builder.AppendLine();
            _ = builder.AppendLine("【可引用的站点文章】");
            foreach (Article article in matched.Take(8))
            {
                _ = builder.AppendLine(
                    $"- 《{article.Title}》（热度 {article.Heat}，{article.CreateTime:yyyy-MM-dd}）：{Truncate(StripMarkdown(article.Content), 600)}");
            }
        }

        return builder.ToString();
    }

    private async Task<string> BuildAdminContextAsync(CancellationToken cancellationToken)
    {
        int articleCount = await dbContext.Articles.CountAsync(x => !x.IsDeleted, cancellationToken);
        int commentCount = await dbContext.Comments.CountAsync(x => !x.IsDeleted, cancellationToken);
        int diaryCount = await dbContext.Diaries.CountAsync(x => !x.IsDeleted, cancellationToken);
        int userCount = await dbContext.Users.CountAsync(x => !x.IsDeleted, cancellationToken);
        int pictureCount = await dbContext.FileDatas.CountAsync(x => !x.IsDeleted, cancellationToken);
        DateTime since = DateTime.Now.AddDays(-7);
        int weekComments = await dbContext.Comments
            .CountAsync(x => !x.IsDeleted && x.CreateTime >= since, cancellationToken);

        List<Article> topArticles = await dbContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.Heat)
            .Take(5)
            .ToListAsync(cancellationToken);

        List<Comment> latestComments = await dbContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(5)
            .ToListAsync(cancellationToken);

        List<Diary> latestDiaries = await dbContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(3)
            .ToListAsync(cancellationToken);

        StringBuilder builder = new();
        _ = builder.AppendLine("【后台实时统计】");
        _ = builder.AppendLine($"文章 {articleCount} 篇｜评论 {commentCount} 条｜日记 {diaryCount} 篇｜用户 {userCount} 个｜图片 {pictureCount} 张");
        _ = builder.AppendLine($"最近 7 天新增评论：{weekComments} 条");
        _ = builder.AppendLine();
        _ = builder.AppendLine("【热度最高的文章】");
        foreach (Article article in topArticles)
        {
            _ = builder.AppendLine($"- 《{article.Title}》 热度 {article.Heat}，发布于 {article.CreateTime:yyyy-MM-dd}");
        }
        _ = builder.AppendLine();
        _ = builder.AppendLine("【最近评论】");
        foreach (Comment comment in latestComments)
        {
            _ = builder.AppendLine($"- {comment.CreateTime:MM-dd}：{Truncate(comment.CommentContent, 120)}");
        }
        _ = builder.AppendLine();
        _ = builder.AppendLine("【最近日记】");
        foreach (Diary diary in latestDiaries)
        {
            _ = builder.AppendLine($"- {diary.CreateTime:MM-dd}：{Truncate(StripMarkdown(diary.Content), 160)}");
        }
        return builder.ToString();
    }

    private static string[] ExtractTerms(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return [];
        }
        return Regex.Matches(question, @"[\p{L}\p{N}]{2,}")
            .Select(x => x.Value)
            .Where(x => x.Length <= 20)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(8)
            .ToArray();
    }

    private static string StripMarkdown(string? content)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return string.Empty;
        }
        return Regex.Replace(content, @"[#>*_`~\-\[\]\(\)!]+", " ")
            .Replace("\r", " ")
            .Replace("\n", " ")
            .Trim();
    }

    private static string Truncate(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }
        return value.Length <= maxLength ? value : value[..maxLength] + "…";
    }
}

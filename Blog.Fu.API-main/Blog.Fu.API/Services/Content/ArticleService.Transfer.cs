using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章 Markdown 导出/导入。导出带 YAML Front Matter，导入解析标题/标签/摘要/封面等元数据。
public sealed partial class ArticleService
{
    /// <summary>
    /// 导出文章为 Markdown（公开文章任何人可导出，草稿/定时文章仅作者或管理员）
    /// </summary>
    /// <param name="id">文章 ID</param>
    [Anonymity]
    public async Task<IActionResult> ExportArticleMarkdownAsync(Guid id)
    {
        Article? article = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }
        if (!IsPubliclyVisible(article) && !await CanManageArticleAsync(article))
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        string? typeName = await dBContext.DataDictionaries
            .Where(x => x.ID == article.ArticleTypeID)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();
        List<ArticleTagDto> tags = await LoadArticleTagsAsync(id);

        StringBuilder markdown = new();
        _ = markdown.AppendLine("---");
        _ = markdown.AppendLine($"title: \"{EscapeFrontMatter(article.Title)}\"");
        _ = markdown.AppendLine($"date: {(article.PublishTime ?? article.CreateTime):yyyy-MM-dd HH:mm:ss}");
        if (!string.IsNullOrWhiteSpace(typeName))
        {
            _ = markdown.AppendLine($"type: \"{EscapeFrontMatter(typeName)}\"");
        }
        _ = markdown.AppendLine($"status: {article.Status.ToString().ToLowerInvariant()}");
        if (!string.IsNullOrWhiteSpace(article.CoverImg))
        {
            _ = markdown.AppendLine($"cover: \"{EscapeFrontMatter(article.CoverImg)}\"");
        }
        if (!string.IsNullOrWhiteSpace(article.Summary))
        {
            _ = markdown.AppendLine($"summary: \"{EscapeFrontMatter(article.Summary)}\"");
        }
        if (!string.IsNullOrWhiteSpace(article.SeoDescription))
        {
            _ = markdown.AppendLine($"seoDescription: \"{EscapeFrontMatter(article.SeoDescription)}\"");
        }
        _ = markdown.AppendLine($"tags: [{string.Join(", ", tags.Select(tag => $"\"{EscapeFrontMatter(tag.Name)}\""))}]");
        _ = markdown.AppendLine("---");
        _ = markdown.AppendLine();
        _ = markdown.Append(article.Content ?? string.Empty);

        return Success(data: new ArticleExportDto
        {
            FileName = SanitizeFileName(article.Title) + ".md",
            Markdown = markdown.ToString()
        });
    }

    /// <summary>
    /// 导入 Markdown 为新文章（需登录；默认导入为草稿）
    /// </summary>
    /// <param name="dto">Markdown 文本与可选分类/状态</param>
    [Anonymity]
    public async Task<IActionResult> ImportArticleMarkdownAsync(ArticleImportDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (string.IsNullOrWhiteSpace(dto.Markdown))
        {
            return Error(message: "Markdown 内容不能为空", state: 400);
        }
        if (dto.Markdown.Length > 500_000)
        {
            return Error(message: "Markdown 内容不能超过 500000 个字符", state: 400);
        }

        (Dictionary<string, string> meta, string body) = ParseFrontMatter(dto.Markdown);
        string? title = GetMeta(meta, "title") ?? ExtractHeadingTitle(body);
        if (string.IsNullOrWhiteSpace(title))
        {
            title = Path.GetFileNameWithoutExtension(dto.FileName ?? string.Empty);
        }
        if (string.IsNullOrWhiteSpace(title))
        {
            return Error(message: "无法从 Markdown 中解析文章标题", state: 400);
        }

        int status = dto.Status ?? (int)ArticleStatus.Draft;
        if (!Enum.IsDefined(typeof(ArticleStatus), status))
        {
            status = (int)ArticleStatus.Draft;
        }

        DateTime? publishTime = null;
        string? dateText = GetMeta(meta, "date");
        if (!string.IsNullOrWhiteSpace(dateText) && DateTime.TryParse(dateText, out DateTime parsedDate))
        {
            publishTime = parsedDate;
        }
        if (status == (int)ArticleStatus.Published && publishTime is null)
        {
            publishTime = DateTime.Now;
        }

        ArticleSaveDto saveDto = new()
        {
            Title = title.Length > 100 ? title[..100] : title,
            Content = body,
            ArticleTypeID = dto.ArticleTypeID ?? Guid.Empty,
            CoverImg = GetMeta(meta, "cover"),
            Summary = GetMeta(meta, "summary"),
            SeoDescription = GetMeta(meta, "seoDescription"),
            TagNames = ParseFrontMatterTags(GetMeta(meta, "tags")),
            Status = status,
            PublishTime = publishTime
        };
        return await AddArticleAsync(saveDto);
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：Front Matter 解析与 Markdown 文件名/片段工具。
    private static (Dictionary<string, string> Meta, string Body) ParseFrontMatter(string markdown)
    {
        Dictionary<string, string> meta = new(StringComparer.OrdinalIgnoreCase);
        string text = markdown.Replace("\r\n", "\n");
        if (!text.StartsWith("---\n", StringComparison.Ordinal))
        {
            return (meta, text.Trim());
        }

        int end = text.IndexOf("\n---", 4, StringComparison.Ordinal);
        if (end < 0)
        {
            return (meta, text.Trim());
        }

        string header = text[4..end];
        string body = text[(end + 4)..].TrimStart('\n');
        foreach (string line in header.Split('\n'))
        {
            int colon = line.IndexOf(':');
            if (colon <= 0)
            {
                continue;
            }
            string key = line[..colon].Trim();
            string value = line[(colon + 1)..].Trim();
            if (value.Length >= 2
                && ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\'')))
            {
                value = value[1..^1].Replace("\\\"", "\"");
            }
            meta[key] = value;
        }
        return (meta, body.Trim());
    }

    private static string? GetMeta(Dictionary<string, string> meta, string key)
    {
        return meta.TryGetValue(key, out string? value) && !string.IsNullOrWhiteSpace(value) ? value : null;
    }

    private static List<string> ParseFrontMatterTags(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return [];
        }

        string text = value.Trim();
        if (text.StartsWith('[') && text.EndsWith(']'))
        {
            text = text[1..^1];
        }
        return text
            .Split([',', '，'], StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim().Trim('"', '\'').TrimStart('#'))
            .Where(x => x.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();
    }

    private static string? ExtractHeadingTitle(string body)
    {
        foreach (string line in body.Replace("\r\n", "\n").Split('\n'))
        {
            string trimmed = line.Trim();
            if (trimmed.StartsWith("# ", StringComparison.Ordinal))
            {
                return trimmed[2..].Trim();
            }
        }
        return null;
    }

    private static string EscapeFrontMatter(string? value)
    {
        return (value ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"").Replace('\n', ' ').Replace('\r', ' ').Trim();
    }

    private static string SanitizeFileName(string? title)
    {
        string source = string.IsNullOrWhiteSpace(title) ? "article" : title.Trim();
        char[] invalid = Path.GetInvalidFileNameChars();
        StringBuilder builder = new(source.Length);
        foreach (char c in source)
        {
            _ = builder.Append(invalid.Contains(c) || c is '/' or '\\' or ':' or '*' or '?' or '"' or '<' or '>' or '|' ? '_' : c);
        }
        string name = builder.ToString().Trim(' ', '.');
        if (name.Length == 0)
        {
            name = "article";
        }
        return name.Length > 60 ? name[..60] : name;
    }
}

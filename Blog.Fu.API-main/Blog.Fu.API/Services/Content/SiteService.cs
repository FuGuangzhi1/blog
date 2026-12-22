using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Site;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-04 11:18
// 新增内容：公开站点服务。提供站点信息、统计、公告、RSS 与 Sitemap，
//           数据全部来自现有表与 appsettings 的 Site 配置，不需要改数据库结构。
/// <summary>
/// 公开站点服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="configuration"></param>
public sealed class SiteService(BlogDBContext dBContext, IConfiguration configuration) : IAutoApi
{
    private const string ArticleTypeParent = "文章类型";
    private const string AnnouncementParent = "站点公告";

    /// <summary>
    /// 站点公开信息（含统计、分类与公告）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetSiteInfoAsync()
    {
        SiteStatsDto stats = await GetStatsInternalAsync();
        List<SiteCategoryDto> categories = await GetCategoriesInternalAsync();
        List<AnnouncementDto> announcements = await GetAnnouncementsInternalAsync();

        SiteInfoDto info = new()
        {
            Name = GetSetting("Name", "付少的博客"),
            Description = GetSetting("Description", "代码 · 生活 · 思考"),
            Keywords = GetSetting("Keywords", "博客,.NET,React,Angular"),
            AuthorName = GetSetting("AuthorName", "付少"),
            AuthorBio = GetSetting("AuthorBio", "全栈开发者 / 写作者"),
            AuthorAvatar = GetSetting("AuthorAvatar", string.Empty),
            AuthorGithub = GetSetting("AuthorGithub", string.Empty),
            Location = GetSetting("Location", "中国 · 合肥"),
            Since = GetSetting("Since", "2022"),
            Icp = GetSetting("Icp", string.Empty),
            BaseUrl = GetBaseUrl(),
            ArticleCount = stats.ArticleCount,
            CommentCount = stats.CommentCount,
            DiaryCount = stats.DiaryCount,
            PictureCount = stats.PictureCount,
            UserCount = stats.UserCount,
            TotalHeat = stats.TotalHeat,
            Categories = categories,
            Announcements = announcements
        };

        return Success(data: info);
    }

    /// <summary>
    /// 站点统计（公开）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetSiteStatsAsync()
    {
        SiteStatsDto stats = await GetStatsInternalAsync();
        return Success(data: stats);
    }

    /// <summary>
    /// 站点公告（公开，读取数据字典“站点公告”的子项）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetAnnouncementsAsync()
    {
        List<AnnouncementDto> items = await GetAnnouncementsInternalAsync();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// RSS 2.0 订阅（公开）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetRssAsync()
    {
        string baseUrl = GetBaseUrl();
        string siteName = GetSetting("Name", "付少的博客");
        string description = GetSetting("Description", "代码 · 生活 · 思考");

        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：RSS 只输出已发布且到达发布时间的文章，发布时间优先取 PublishTime。
        DateTime now = DateTime.Now;
        List<Article> articles = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now))
            .OrderByDescending(x => x.PublishTime ?? x.CreateTime)
            .Take(20)
            .ToListAsync();

        XElement channel = new(
            "channel",
            new XElement("title", siteName),
            new XElement("link", baseUrl),
            new XElement("description", description),
            new XElement("language", "zh-CN"),
            new XElement("lastBuildDate", DateTimeOffset.Now.ToString("R")),
            articles.Select(article => new XElement(
                "item",
                new XElement("title", article.Title ?? string.Empty),
                // 修改人：fgz
                // 修改时间：2026-12-05 16:40
                // 修改内容：前台已从 HashRouter 迁移到 BrowserRouter，RSS 链接改为真实文章路径。
                new XElement("link", $"{baseUrl}/blog/{article.ID}"),
                new XElement("guid", $"{baseUrl}/blog/{article.ID}"),
                new XElement("pubDate", (article.PublishTime ?? article.CreateTime).ToUniversalTime().ToString("R")),
                new XElement("description", new XCData(article.Content ?? string.Empty)))));

        XDocument document = new(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss", new XAttribute("version", "2.0"), channel));

        return new ContentResult
        {
            Content = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>{document}",
            ContentType = "application/rss+xml; charset=utf-8",
            StatusCode = StatusCodes.Status200OK
        };
    }

    /// <summary>
    /// Sitemap（公开）
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> GetSitemapAsync()
    {
        string baseUrl = GetBaseUrl();
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：Sitemap 只收录已发布文章，并补充友链页。
        DateTime now = DateTime.Now;
        List<Article> articles = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now))
            .OrderByDescending(x => x.PublishTime ?? x.CreateTime)
            .ToListAsync();

        List<XElement> urls = [];
        // 修改人：fgz 修改时间：2026-12-05 16:40 修改内容：Sitemap 静态页改为 BrowserRouter 的真实路径。
        foreach (string path in new[] { "", "/blog", "/diary", "/gallery", "/about", "/links" })
        {
            urls.Add(new XElement(
                ns + "url",
                new XElement(ns + "loc", baseUrl + path),
                new XElement(ns + "changefreq", "weekly"),
                new XElement(ns + "priority", path.Length == 0 ? "1.0" : "0.8")));
        }

        foreach (Article article in articles)
        {
            urls.Add(new XElement(
                ns + "url",
                new XElement(ns + "loc", $"{baseUrl}/blog/{article.ID}"),
                new XElement(ns + "lastmod", (article.PublishTime ?? article.CreateTime).ToString("yyyy-MM-dd")),
                new XElement(ns + "changefreq", "monthly"),
                new XElement(ns + "priority", "0.6")));
        }

        XDocument document = new(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "urlset", urls));

        return new ContentResult
        {
            Content = $"<?xml version=\"1.0\" encoding=\"utf-8\"?>{document}",
            ContentType = "application/xml; charset=utf-8",
            StatusCode = StatusCodes.Status200OK
        };
    }

    private async Task<SiteStatsDto> GetStatsInternalAsync()
    {
        int pictureCount = await dBContext.FileDatas
            .CountAsync(x => !x.IsDeleted && x.GuidName != null && x.GuidName.StartsWith("picture/"));
        Guid? categoryParentId = await dBContext.DataDictionaries
            .Where(x => x.Value == ArticleTypeParent && !x.IsDeleted)
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        int categoryCount = categoryParentId is null
            ? 0
            : await dBContext.DataDictionaries.CountAsync(x => x.ParentID == categoryParentId && !x.IsDeleted);

        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：公开站点统计只计入已发布文章与已通过审核评论，避免草稿/待审核内容泄露到统计数。
        DateTime now = DateTime.Now;
        return new SiteStatsDto
        {
            ArticleCount = await dBContext.Articles.CountAsync(x => !x.IsDeleted
                && x.Status == ArticleStatus.Published && (x.PublishTime == null || x.PublishTime <= now)),
            CommentCount = await dBContext.Comments.CountAsync(x => !x.IsDeleted && x.Status == CommentStatus.Approved),
            DiaryCount = await dBContext.Diaries.CountAsync(x => !x.IsDeleted),
            PictureCount = pictureCount,
            UserCount = await dBContext.Users.CountAsync(x => !x.IsDeleted),
            CategoryCount = categoryCount,
            TotalHeat = await dBContext.Articles
                .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                    && (x.PublishTime == null || x.PublishTime <= now))
                .SumAsync(x => (long?)x.Heat) ?? 0,
            LastArticleTime = await dBContext.Articles
                .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                    && (x.PublishTime == null || x.PublishTime <= now))
                .OrderByDescending(x => x.CreateTime)
                .Select(x => (DateTime?)x.CreateTime)
                .FirstOrDefaultAsync(),
            LastCommentTime = await dBContext.Comments
                .Where(x => !x.IsDeleted && x.Status == CommentStatus.Approved)
                .OrderByDescending(x => x.CreateTime)
                .Select(x => (DateTime?)x.CreateTime)
                .FirstOrDefaultAsync(),
            LastDiaryTime = await dBContext.Diaries
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreateTime)
                .Select(x => (DateTime?)x.CreateTime)
                .FirstOrDefaultAsync()
        };
    }

    private async Task<List<SiteCategoryDto>> GetCategoriesInternalAsync()
    {
        Guid? parentId = await dBContext.DataDictionaries
            .Where(x => x.Value == ArticleTypeParent && !x.IsDeleted)
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return [];
        }

        List<DataDictionary> categories = await dBContext.DataDictionaries
            .AsNoTracking()
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .ToListAsync();
        if (categories.Count == 0)
        {
            return [];
        }

        Guid[] categoryIds = categories.Select(x => x.ID).ToArray();
        DateTime now = DateTime.Now;
        List<Article> articles = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now))
            .ToListAsync();
        Dictionary<Guid, int> counts = articles
            .Where(x => categoryIds.Contains(x.ArticleTypeID))
            .GroupBy(x => x.ArticleTypeID)
            .ToDictionary(x => x.Key, x => x.Count());

        return categories
            .Select(x => new SiteCategoryDto
            {
                ID = x.ID,
                Name = x.Value,
                Count = counts.GetValueOrDefault(x.ID)
            })
            .ToList();
    }

    private async Task<List<AnnouncementDto>> GetAnnouncementsInternalAsync()
    {
        Guid? parentId = await dBContext.DataDictionaries
            .Where(x => x.Value == AnnouncementParent && !x.IsDeleted)
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return [];
        }

        return await dBContext.DataDictionaries
            .AsNoTracking()
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .ThenByDescending(x => x.CreateTime)
            .Select(x => new AnnouncementDto
            {
                ID = x.ID,
                Content = x.Value,
                Sort = x.Sort,
                CreateTime = x.CreateTime
            })
            .ToListAsync();
    }

    private string GetSetting(string key, string defaultValue)
    {
        return configuration.GetSection($"Site:{key}").Value ?? defaultValue;
    }

    private string GetBaseUrl()
    {
        return (configuration.GetSection("Site:BaseUrl").Value ?? "http://localhost:3000")
            .TrimEnd('/');
    }
}

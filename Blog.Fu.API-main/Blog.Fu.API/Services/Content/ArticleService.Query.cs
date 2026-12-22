using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

using System.Text.RegularExpressions;

namespace Blog.Fu.API.Services;

public sealed partial class ArticleService
{

    /// <summary>
    /// 文章列表（公开；作者/管理员可按状态查看草稿与定时文章）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="typeId">文章类型 ID</param>
    /// <param name="keyword">关键字（标题、正文、标签）</param>
    /// <param name="year">归档年份（可选）</param>
    /// <param name="month">归档月份（可选，需同时传年份）</param>
    /// <param name="authorId">作者 ID（可选）</param>
    /// <param name="tagId">标签 ID（可选）</param>
    /// <param name="status">发布状态筛选（仅作者/管理员生效：0 草稿、1 已发布、2 定时）</param>
    [Anonymity]
    public async Task<IActionResult> GetArticleListAsync(int page = 1, int size = 10,
        Guid? typeId = null, string? keyword = null, int? year = null, int? month = null,
        Guid? authorId = null, Guid? tagId = null, int? status = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);
        DateTime now = DateTime.Now;
        Guid currentUserId = GetCurrentUserID();
        bool isAdmin = await IsAdminAsync(currentUserId);
        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：公开访问只返回已发布文章；作者本人与管理员可看全部状态，并按 status 筛选。
        bool includeUnpublished = isAdmin
            || (authorId.HasValue && authorId != Guid.Empty && authorId == currentUserId);

        IQueryable<Article> query = dBContext.Articles.AsNoTracking().Where(x => !x.IsDeleted);
        if (!includeUnpublished)
        {
            query = query.Where(x => x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now));
        }
        else if (status.HasValue)
        {
            query = query.Where(x => (int)x.Status == status.Value);
        }
        if (typeId.HasValue && typeId != Guid.Empty)
        {
            query = query.Where(x => x.ArticleTypeID == typeId.Value);
        }
        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：关键字搜索由仅标题扩展为标题 + 正文 + 标签；新增标签筛选。
        if (tagId.HasValue && tagId != Guid.Empty)
        {
            Guid targetTagId = tagId.Value;
            query = query.Where(x => dBContext.ArticleTags.Any(at => at.ArticleID == x.ID && at.TagID == targetTagId));
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x =>
                (x.Title != null && x.Title.Contains(key))
                || (x.Content != null && x.Content.Contains(key))
                || dBContext.ArticleTags.Any(at => at.ArticleID == x.ID
                    && dBContext.Tags.Any(t => t.ID == at.TagID && t.Name != null && t.Name.Contains(key))));
        }
        // 新增人：fgz
        // 新增时间：2026-12-04 10:33
        // 新增内容：支持按年月筛选，配合文章归档接口实现“点归档看列表”。
        if (year.HasValue)
        {
            query = query.Where(x => x.CreateTime.Year == year.Value);
        }
        if (month is >= 1 and <= 12)
        {
            query = query.Where(x => x.CreateTime.Month == month.Value);
        }
        if (authorId.HasValue && authorId != Guid.Empty)
        {
            query = query.Where(x => x.UserID == authorId.Value);
        }

        int total = await query.CountAsync();
        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：置顶文章优先，其次按发布时间倒序。
        List<ArticleListDto> items = await query
            .OrderByDescending(x => x.IsPinned)
            .ThenByDescending(x => x.PublishTime ?? x.CreateTime)
            .ThenByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(ArticleListProjection)
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            await FillSearchSnippetsAsync(items, keyword.Trim());
        }
        return Success(data: new { total, items }, total: total);
    }


    /// <summary>
    /// 文章详情（公开，同一访客每天访问一次热度 +1）
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <param name="increaseHeat">是否增加热度；后台编辑加载详情时传 false，避免编辑次数污染热度</param>
    [Anonymity]
    public async Task<IActionResult> GetArticleDetailAsync(Guid id, bool increaseHeat = true)
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:10
        // 修改内容：热度改为 SQL 原子自增，不再 AsTracking 读取整行后 SaveChanges，
        //           避免正文大字段被加载、审计字段被改名以及并发丢计数。
        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：先校验文章存在与可见性（草稿/定时文章仅作者或管理员可读），
        //           热度按访客+天去重，并补充标签、点赞/收藏计数与登录用户的阅读记录。
        Article? article = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }
        bool canManage = await CanManageArticleAsync(article);
        if (!IsPubliclyVisible(article) && !canManage)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        if (increaseHeat)
        {
            DateTime today = DateTime.Today;
            string visitorKey = GetCurrentVisitorKey();
            bool viewedToday = await dBContext.ArticleViewLogs
                .AnyAsync(x => x.ArticleID == id && x.VisitorKey == visitorKey && x.ViewDate == today);
            if (!viewedToday)
            {
                ArticleViewLog viewLog = new()
                {
                    ArticleID = id,
                    VisitorKey = visitorKey,
                    ViewDate = today,
                    CreateTime = DateTime.Now
                };
                _ = await dBContext.ArticleViewLogs.AddAsync(viewLog);
                try
                {
                    _ = await dBContext.SaveChangesAsync();
                    _ = await dBContext.Articles
                        .Where(x => x.ID == id && !x.IsDeleted)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Heat, x => x.Heat + 1));
                    article.Heat += 1;
                }
                catch (DbUpdateException)
                {
                    // 并发下唯一键冲突说明同一访客当天已记录过，忽略本次热度累加。
                    _ = dBContext.Entry(viewLog).State = EntityState.Detached;
                }
            }
            await UpsertReadingHistoryAsync(id);
        }

        string? typeName = await dBContext.DataDictionaries
            .Where(x => x.ID == article.ArticleTypeID)
            .Select(x => x.Value)
            .FirstOrDefaultAsync();
        string? author = await dBContext.Users
            .Where(x => x.ID == article.UserID)
            .Select(x => x.NickName ?? x.Name)
            .FirstOrDefaultAsync();
        // 新增人：fgz
        // 新增时间：2026-12-04 10:30
        // 新增内容：详情返回评论数量，前端无需再单独请求评论统计接口。
        int commentCount = await dBContext.Comments
            .CountAsync(x => x.Article == article.ID && !x.IsDeleted && x.Status == CommentStatus.Approved);

        Guid currentUserId = GetCurrentUserID();
        int likeCount = await dBContext.ArticleLikes.CountAsync(x => x.ArticleID == id);
        int favoriteCount = await dBContext.ArticleFavorites.CountAsync(x => x.ArticleID == id);
        bool isLiked = currentUserId != Guid.Empty
            && await dBContext.ArticleLikes.AnyAsync(x => x.ArticleID == id && x.UserID == currentUserId);
        bool isFavorited = currentUserId != Guid.Empty
            && await dBContext.ArticleFavorites.AnyAsync(x => x.ArticleID == id && x.UserID == currentUserId);
        List<ArticleTagDto> tags = await LoadArticleTagsAsync(id);

        return Success(data: new ArticleDetailDto
        {
            ID = article.ID,
            Title = article.Title,
            CoverImg = article.CoverImg,
            Content = article.Content,
            Heat = article.Heat,
            ArticleTypeName = typeName,
            Author = author,
            CommentCount = commentCount,
            CreateTime = article.CreateTime,
            UserID = article.UserID,
            Status = (int)article.Status,
            IsPinned = article.IsPinned,
            PublishTime = article.PublishTime,
            Summary = article.Summary,
            SeoDescription = article.SeoDescription,
            LikeCount = likeCount,
            FavoriteCount = favoriteCount,
            IsLiked = isLiked,
            IsFavorited = isFavorited,
            Tags = tags
        });
    }


    /// <summary>
    /// 文章类型（数据字典“文章类型”的子项，公开）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetArticleTypesAsync()
    {
        Guid? parentId = await dBContext.DataDictionaries
            .Where(x => x.Value == "文章类型" && !x.IsDeleted)
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return Success(data: Array.Empty<object>());
        }

        var items = await dBContext.DataDictionaries
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .Select(x => new { id = x.ID, name = x.Value })
            .ToListAsync();
        return Success(data: items);
    }


    // 新增人：fgz
    // 新增时间：2026-12-04 10:30
    // 新增内容：补充热门文章、文章归档、上一篇/下一篇接口，覆盖博客前台常用的阅读入口。

    /// <summary>
    /// 热门文章（公开，按热度倒序）
    /// </summary>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetHotArticleListAsync(int size = 10)
    {
        size = Math.Clamp(size, 1, 50);
        DateTime now = DateTime.Now;
        List<ArticleListDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now))
            .OrderByDescending(x => x.Heat)
            .ThenByDescending(x => x.CreateTime)
            .Take(size)
            .Select(ArticleListProjection)
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Success(data: items);
    }


    /// <summary>
    /// 文章归档（公开，按年月统计数量）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetArticleArchiveAsync()
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:10
        // 修改内容：归档统计改为数据库 GROUP BY，不再把全部 CreateTime 拉到内存后分组。
        DateTime now = DateTime.Now;
        List<ArchiveDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now))
            .GroupBy(x => new { x.CreateTime.Year, x.CreateTime.Month })
            .Select(x => new ArchiveDto
            {
                Year = x.Key.Year,
                Month = x.Key.Month,
                Count = x.Count()
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToListAsync();

        return Success(data: items, total: items.Count);
    }


    /// <summary>
    /// 上一篇/下一篇（公开）
    /// </summary>
    /// <param name="id">当前文章 ID</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetAdjacentArticleAsync(Guid id)
    {
        DateTime now = DateTime.Now;
        Article? current = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted
                && x.Status == ArticleStatus.Published && (x.PublishTime == null || x.PublishTime <= now));
        if (current is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        ArticleBriefDto? previous = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now)
                && x.CreateTime < current.CreateTime)
            .OrderByDescending(x => x.CreateTime)
            .Select(x => new ArticleBriefDto
            {
                ID = x.ID,
                Title = x.Title,
                CreateTime = x.CreateTime
            })
            .FirstOrDefaultAsync();

        ArticleBriefDto? next = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now)
                && x.CreateTime > current.CreateTime)
            .OrderBy(x => x.CreateTime)
            .Select(x => new ArticleBriefDto
            {
                ID = x.ID,
                Title = x.Title,
                CreateTime = x.CreateTime
            })
            .FirstOrDefaultAsync();

        return Success(data: new { previous, next });
    }


    /// <summary>
    /// 相关文章（公开，优先同分类或同标签，不足时用最新文章补齐）
    /// </summary>
    /// <param name="id">当前文章 ID</param>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetRelatedArticleListAsync(Guid id, int size = 5)
    {
        size = Math.Clamp(size, 1, 20);
        DateTime now = DateTime.Now;
        Article? current = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted
                && x.Status == ArticleStatus.Published && (x.PublishTime == null || x.PublishTime <= now));
        if (current is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        List<ArticleListDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ID != id
                && x.Status == ArticleStatus.Published && (x.PublishTime == null || x.PublishTime <= now)
                && x.ArticleTypeID == current.ArticleTypeID)
            .OrderByDescending(x => x.Heat)
            .ThenByDescending(x => x.CreateTime)
            .Take(size)
            .Select(ArticleListProjection)
            .ToListAsync();

        if (items.Count < size)
        {
            Guid[] excludeIds = items.Select(x => x.ID).Append(id).ToArray();
            List<ArticleListDto> fill = await dBContext.Articles
                .AsNoTracking()
                .Where(x => !x.IsDeleted && !excludeIds.Contains(x.ID)
                    && x.Status == ArticleStatus.Published && (x.PublishTime == null || x.PublishTime <= now))
                .OrderByDescending(x => x.CreateTime)
                .Take(size - items.Count)
                .Select(ArticleListProjection)
                .ToListAsync();
            items.AddRange(fill);
        }

        await FillArticleListExtraAsync(items);
        return Success(data: items, total: items.Count);
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：搜索结果命中正文时，截取关键字前后片段作为摘要，优先于前 300 字截断。
    private async Task FillSearchSnippetsAsync(List<ArticleListDto> items, string keyword)
    {
        if (items.Count == 0)
        {
            return;
        }

        Guid[] ids = items.Select(x => x.ID).ToArray();
        var contents = await dBContext.Articles
            .AsNoTracking()
            .Where(x => ids.Contains(x.ID))
            .Select(x => new { x.ID, x.Content })
            .ToListAsync();
        Dictionary<Guid, string?> contentMap = contents.ToDictionary(x => x.ID, x => x.Content);
        foreach (ArticleListDto item in items)
        {
            item.Snippet = BuildSnippet(contentMap.GetValueOrDefault(item.ID), keyword) ?? item.Summary;
        }
    }

    private static string? BuildSnippet(string? content, string keyword)
    {
        if (string.IsNullOrWhiteSpace(content))
        {
            return null;
        }

        string normalized = Regex.Replace(content, @"\s+", " ").Trim();
        int index = normalized.IndexOf(keyword, StringComparison.OrdinalIgnoreCase);
        if (index < 0)
        {
            return normalized.Length <= 160 ? normalized : normalized[..160] + "…";
        }

        int start = Math.Max(0, index - 50);
        int length = Math.Min(160, normalized.Length - start);
        string snippet = normalized.Substring(start, length).Trim();
        if (start > 0)
        {
            snippet = "…" + snippet;
        }
        if (start + length < normalized.Length)
        {
            snippet += "…";
        }
        return snippet;
    }

}

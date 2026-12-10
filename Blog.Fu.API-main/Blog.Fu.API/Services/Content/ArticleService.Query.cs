using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

public sealed partial class ArticleService
{

    /// <summary>
    /// 文章列表（公开）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="typeId">文章类型 ID</param>
    /// <param name="keyword">标题关键字</param>
    /// <param name="year">归档年份（可选）</param>
    /// <param name="month">归档月份（可选，需同时传年份）</param>
    /// <param name="authorId">作者 ID（可选）</param>
    [Anonymity]
    public async Task<IActionResult> GetArticleListAsync(int page = 1, int size = 10,
        Guid? typeId = null, string? keyword = null, int? year = null, int? month = null,
        Guid? authorId = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);

        IQueryable<Article> query = dBContext.Articles.AsNoTracking().Where(x => !x.IsDeleted);
        if (typeId.HasValue && typeId != Guid.Empty)
        {
            query = query.Where(x => x.ArticleTypeID == typeId.Value);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.Title != null && x.Title.Contains(key));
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
        List<ArticleListDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(ArticleListProjection)
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Success(data: new { total, items }, total: total);
    }


    /// <summary>
    /// 文章详情（公开，访问一次热度 +1）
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
        if (increaseHeat)
        {
            int affected = await dBContext.Articles
                .Where(x => x.ID == id && !x.IsDeleted)
                .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Heat, x => x.Heat + 1));
            if (affected == 0)
            {
                return Error(message: "文章不存在或已删除", state: 404);
            }
        }

        Article? article = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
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
            .CountAsync(x => x.Article == article.ID && !x.IsDeleted);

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
            CreateTime = article.CreateTime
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
        List<ArticleListDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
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
        List<ArchiveDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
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
        Article? current = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (current is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        ArticleBriefDto? previous = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CreateTime < current.CreateTime)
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
            .Where(x => !x.IsDeleted && x.CreateTime > current.CreateTime)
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
    /// 相关文章（公开，优先同分类，不足时用最新文章补齐）
    /// </summary>
    /// <param name="id">当前文章 ID</param>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetRelatedArticleListAsync(Guid id, int size = 5)
    {
        size = Math.Clamp(size, 1, 20);
        Article? current = await dBContext.Articles
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (current is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        List<ArticleListDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ID != id && x.ArticleTypeID == current.ArticleTypeID)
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
                .Where(x => !x.IsDeleted && !excludeIds.Contains(x.ID))
                .OrderByDescending(x => x.CreateTime)
                .Take(size - items.Count)
                .Select(ArticleListProjection)
                .ToListAsync();
            items.AddRange(fill);
        }

        await FillArticleListExtraAsync(items);
        return Success(data: items, total: items.Count);
    }

}
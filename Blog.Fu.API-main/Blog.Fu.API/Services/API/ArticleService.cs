using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

using Blog.Fu.EFCore.Data.DefautDataConfig;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-03 23:20
// 新增内容：文章模块接口。数据库早已有 Article/ArticleType 设计，但一直没有服务层，现补齐
//           公开列表/详情/类型 与 后台新增/编辑/删除。
/// <summary>
/// 文章服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class ArticleService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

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
            .Select(x => new ArticleListDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                CoverImg = x.CoverImg,
                Heat = x.Heat,
                ArticleTypeID = x.ArticleTypeID,
                UserID = x.UserID,
                // 修改人：fgz
                // 修改时间：2026-12-04 10:25
                // 修改内容：列表返回正文前 300 字作为摘要，首页和文章卡片不用再逐篇请求详情。
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 文章详情（公开，访问一次热度 +1）
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <param name="increaseHeat">是否增加热度；后台编辑加载详情时传 false，避免编辑次数污染热度</param>
    [Anonymity]
    public async Task<IActionResult> GetArticleDetailAsync(Guid id, bool increaseHeat = true)
    {
        Article? article = await dBContext.Articles
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        if (increaseHeat)
        {
            article.Heat += 1;
            _ = await dBContext.SaveChangesAsync();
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

        return Succee(data: new ArticleDetailDto
        {
            ID = article.ID!.Value,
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
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return Succee(data: Array.Empty<object>());
        }

        var items = await dBContext.DataDictionaries
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .Select(x => new { id = x.ID, name = x.Value })
            .ToListAsync();
        return Succee(data: items);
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
            .Select(x => new ArticleListDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                CoverImg = x.CoverImg,
                Heat = x.Heat,
                ArticleTypeID = x.ArticleTypeID,
                UserID = x.UserID,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Succee(data: items);
    }

    /// <summary>
    /// 文章归档（公开，按年月统计数量）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetArticleArchiveAsync()
    {
        List<DateTime> createTimes = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => x.CreateTime)
            .ToListAsync();

        List<ArchiveDto> items = createTimes
            .GroupBy(x => new { x.Year, x.Month })
            .Select(x => new ArchiveDto
            {
                Year = x.Key.Year,
                Month = x.Key.Month,
                Count = x.Count()
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToList();

        return Succee(data: items, total: items.Count);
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
                ID = x.ID!.Value,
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
                ID = x.ID!.Value,
                Title = x.Title,
                CreateTime = x.CreateTime
            })
            .FirstOrDefaultAsync();

        return Succee(data: new { previous, next });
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
            .Select(x => new ArticleListDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                CoverImg = x.CoverImg,
                Heat = x.Heat,
                ArticleTypeID = x.ArticleTypeID,
                UserID = x.UserID,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        if (items.Count < size)
        {
            Guid[] excludeIds = items.Select(x => x.ID).Append(id).ToArray();
            List<ArticleListDto> fill = await dBContext.Articles
                .AsNoTracking()
                .Where(x => !x.IsDeleted && !excludeIds.Contains(x.ID!.Value))
                .OrderByDescending(x => x.CreateTime)
                .Take(size - items.Count)
                .Select(x => new ArticleListDto
                {
                    ID = x.ID!.Value,
                    Title = x.Title,
                    CoverImg = x.CoverImg,
                    Heat = x.Heat,
                    ArticleTypeID = x.ArticleTypeID,
                    UserID = x.UserID,
                    Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                    CreateTime = x.CreateTime
                })
                .ToListAsync();
            items.AddRange(fill);
        }

        await FillArticleListExtraAsync(items);
        return Succee(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增文章（登录用户，作者为当前用户）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：原来只有“主角”能发文，普通登录用户在创作中心会被 403。改为登录即可发文，
    //           作者取当前用户；编辑/删除再按作者或管理员校验。
    public async Task<IActionResult> AddArticleAsync(ArticleSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Error(message: "文章标题不能为空", state: 400);
        }

        Guid typeId = await this.ResolveArticleTypeIdAsync(dto.ArticleTypeID);
        if (typeId == Guid.Empty)
        {
            return Error(message: "请选择文章类型", state: 400);
        }

        Article article = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Title = dto.Title.Trim(),
            CoverImg = dto.CoverImg,
            Content = dto.Content,
            ArticleTypeID = typeId,
            UserID = userId,
            Heat = 0
        };
        article.InitDomainEntity();

        _ = await dBContext.Articles.AddAsync(article);
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功", data: new { id = article.ID });
    }

    /// <summary>
    /// 编辑文章（作者本人或管理员）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：增加作者校验，普通用户只能改自己的文章，避免任何登录用户凭 ID 越权修改。
    public async Task<IActionResult> EditArticleAsync(ArticleSaveDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "文章 ID 不能为空", state: 400);
        }
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Error(message: "文章标题不能为空", state: 400);
        }

        Article? article = await dBContext.Articles
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }
        if (!await this.CanManageArticleAsync(article))
        {
            return Error(message: "只能修改自己的文章", state: 403);
        }

        article.Title = dto.Title.Trim();
        article.CoverImg = dto.CoverImg;
        article.Content = dto.Content;
        Guid typeId = await this.ResolveArticleTypeIdAsync(dto.ArticleTypeID);
        if (typeId == Guid.Empty)
        {
            return Error(message: "请选择文章类型", state: 400);
        }
        article.ArticleTypeID = typeId;
        article.UpdateTime = DateTime.Now;

        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "修改成功", data: new { id = article.ID });
    }

    /// <summary>
    /// 删除文章（作者本人或管理员，软删除）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：与编辑一致，增加作者校验；管理员（主角）仍可管理全部文章。
    public async Task<IActionResult> RemoveArticleAsync(Guid id)
    {
        Article? article = await dBContext.Articles
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }
        if (!await this.CanManageArticleAsync(article))
        {
            return Error(message: "只能删除自己的文章", state: 403);
        }

        article.IsDeleted = true;
        article.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "删除成功", data: new { id = id });
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：文章回收站。软删除的文章可以分页查看并恢复，避免误删后只能改库。
    /// <summary>
    /// 已删除文章列表（管理员，回收站）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="keyword">标题关键字</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> GetDeletedArticleListAsync(int page = 1, int size = 20, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Article> query = dBContext.Articles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.Title != null && x.Title.Contains(key));
        }

        int total = await query.CountAsync();
        List<ArticleListDto> items = await query
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new ArticleListDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                CoverImg = x.CoverImg,
                Heat = x.Heat,
                ArticleTypeID = x.ArticleTypeID,
                UserID = x.UserID,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 恢复已删除文章（管理员）
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns></returns>
    [Role("主角")]
    [HttpPut]
    public async Task<IActionResult> RestoreArticleAsync(Guid id)
    {
        Article? article = await dBContext.Articles
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "文章不存在或未被删除", data: new { id });
        }

        article.IsDeleted = false;
        article.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "恢复成功", data: new { id });
    }

    // 修改人：fgz
    // 修改时间：2026-12-04 10:26
    // 修改内容：列表补全改为一次性填充分类名与作者名；先查列表再在内存组装字典，兼容 EF Core 9。
    private async Task FillArticleListExtraAsync(List<ArticleListDto> items)
    {
        if (items.Count == 0)
        {
            return;
        }

        Guid[] typeIds = items.Select(x => x.ArticleTypeID).Where(x => x != Guid.Empty).Distinct().ToArray();
        if (typeIds.Length > 0)
        {
            Guid?[] typeIdsNullable = typeIds.Select(x => (Guid?)x).ToArray();
            List<DataDictionary> dictionaries = await dBContext.DataDictionaries
                .Where(x => typeIdsNullable.Contains(x.ID))
                .ToListAsync();
            Dictionary<Guid, string> names = dictionaries
                .ToDictionary(x => x.ID!.Value, x => x.Value);
            foreach (ArticleListDto item in items)
            {
                item.ArticleTypeName = names.GetValueOrDefault(item.ArticleTypeID);
            }
        }

        Guid[] userIds = items.Select(x => x.UserID).Where(x => x != Guid.Empty).Distinct().ToArray();
        if (userIds.Length > 0)
        {
            Guid?[] userIdsNullable = userIds.Select(x => (Guid?)x).ToArray();
            List<User> users = await dBContext.Users
                .Where(x => userIdsNullable.Contains(x.ID))
                .ToListAsync();
            Dictionary<Guid, string> authors = users
                .ToDictionary(x => x.ID!.Value, x => x.NickName ?? x.Name ?? "用户");
            foreach (ArticleListDto item in items)
            {
                item.Author = authors.GetValueOrDefault(item.UserID, "用户");
            }
        }
    }

    private async Task<Guid> ResolveArticleTypeIdAsync(Guid typeId)
    {
        if (typeId != Guid.Empty && await dBContext.DataDictionaries.AnyAsync(x => x.ID == typeId && !x.IsDeleted))
        {
            return typeId;
        }

        Guid? parentId = await dBContext.DataDictionaries
            .Where(x => x.Value == "文章类型" && !x.IsDeleted)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return Guid.Empty;
        }

        return await dBContext.DataDictionaries
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .Select(x => x.ID!.Value)
            .FirstOrDefaultAsync();
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 17:45
    // 新增内容：文章管理权限判断。作者本人可管理自己的文章；“主角”角色作为管理员可管理全部文章。
    private async Task<bool> CanManageArticleAsync(Article article)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return false;
        }
        if (article.UserID == userId)
        {
            return true;
        }

        return await dBContext.UserRoles
            .AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .Join(dBContext.Roles.AsNoTracking(),
                userRole => userRole.RoleId,
                role => role.ID,
                (_, role) => role.RoleName)
            .AnyAsync(roleName => roleName == "主角");
    }

    private Guid GetCurrentUserID() => HttpContext.GetUserId();
}

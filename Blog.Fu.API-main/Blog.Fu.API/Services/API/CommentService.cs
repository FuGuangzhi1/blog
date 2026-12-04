using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Blog;

using Blog.Fu.EFCore.Data.DefautDataConfig;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-03 23:28
// 新增内容：评论模块接口。补齐公开评论列表/发表评论，以及后台删除评论。
/// <summary>
/// 评论服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class CommentService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    /// <summary>
    /// 评论列表（公开）。articleId 为空时返回全部，供后台管理使用。
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetCommentListAsync(Guid? articleId = null, int page = 1, int size = 20)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Comment> query = dBContext.Comments.AsNoTracking().Where(x => !x.IsDeleted);
        if (articleId.HasValue && articleId != Guid.Empty)
        {
            query = query.Where(x => x.Article == articleId.Value);
        }

        int total = await query.CountAsync();
        List<CommentListDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new CommentListDto
            {
                ID = x.ID!.Value,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 发表评论（公开，匿名评论以 Guid.Empty 记录）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> AddCommentAsync(CommentSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CommentContent))
        {
            return Error(message: "评论内容不能为空", state: 400);
        }
        if (dto.ArticleID is null || dto.ArticleID == Guid.Empty)
        {
            return Error(message: "缺少文章 ID", state: 400);
        }

        bool articleExists = await dBContext.Articles
            .AnyAsync(x => x.ID == dto.ArticleID && !x.IsDeleted);
        if (!articleExists)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        // 新增人：fgz
        // 新增时间：2026-12-04 10:30
        // 新增内容：回复评论时校验父评论存在且属于同一篇文章，避免产生挂空的回复。
        if (dto.ParentCommentID.HasValue && dto.ParentCommentID != Guid.Empty)
        {
            bool parentExists = await dBContext.Comments.AnyAsync(x =>
                x.ID == dto.ParentCommentID && x.Article == dto.ArticleID && !x.IsDeleted);
            if (!parentExists)
            {
                return Error(message: "父评论不存在或不属于该文章", state: 400);
            }
        }

        Guid userId = GetCurrentUserID();
        Comment comment = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            CommentContent = dto.CommentContent.Trim(),
            UserID = userId,
            Level = dto.ParentCommentID is null ? 1 : 2,
            Article = dto.ArticleID,
            ParentCommentID = dto.ParentCommentID,
            IsAnonymity = userId == Blog.Fu.Entities.SystemUsers.GuestId
        };
        comment.InitDomainEntity();

        _ = await dBContext.Comments.AddAsync(comment);
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功", data: new { id = comment.ID });
    }

    /// <summary>
    /// 删除评论（管理员，软删除）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> RemoveCommentAsync(Guid id)
    {
        Comment? comment = await dBContext.Comments
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (comment is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }

        comment.IsDeleted = true;
        comment.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "删除成功", data: new { id = id });
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：公开最新评论、评论回收站与恢复接口。
    /// <summary>
    /// 最新评论（公开，供侧边栏/关于页展示）
    /// </summary>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetLatestCommentListAsync(int size = 10)
    {
        size = Math.Clamp(size, 1, 50);
        List<CommentListDto> items = await dBContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(size)
            .Select(x => new CommentListDto
            {
                ID = x.ID!.Value,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Succee(data: items, total: items.Count);
    }

    /// <summary>
    /// 已删除评论列表（管理员，回收站）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> GetDeletedCommentListAsync(int page = 1, int size = 20)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Comment> query = dBContext.Comments
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.IsDeleted);
        int total = await query.CountAsync();
        List<CommentListDto> items = await query
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new CommentListDto
            {
                ID = x.ID!.Value,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 恢复已删除评论（管理员）
    /// </summary>
    /// <param name="id">评论 ID</param>
    /// <returns></returns>
    [Role("主角")]
    [HttpPut]
    public async Task<IActionResult> RestoreCommentAsync(Guid id)
    {
        Comment? comment = await dBContext.Comments
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (comment is null)
        {
            return Warning(message: "评论不存在或未被删除", data: new { id });
        }

        comment.IsDeleted = false;
        comment.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "恢复成功", data: new { id });
    }

    // 新增人：fgz
    // 新增时间：2026-12-04 10:30
    // 新增内容：补充评论树与评论数量接口，文章详情页可直接展示楼中楼和评论总数。
    /// <summary>
    /// 评论树（公开，按父子关系返回）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetCommentTreeAsync(Guid articleId)
    {
        if (articleId == Guid.Empty)
        {
            return Error(message: "文章 ID 不能为空", state: 400);
        }

        List<Comment> comments = await dBContext.Comments
            .AsNoTracking()
            .Where(x => x.Article == articleId && !x.IsDeleted)
            .OrderBy(x => x.CreateTime)
            .ToListAsync();

        Guid[] userIds = comments
            .Select(x => x.UserID)
            .Where(x => x != Guid.Empty)
            .Distinct()
            .ToArray();
        Dictionary<Guid, User> users = [];
        if (userIds.Length > 0)
        {
            Guid?[] userIdsNullable = userIds.Select(x => (Guid?)x).ToArray();
            List<User> userList = await dBContext.Users
                .Where(x => userIdsNullable.Contains(x.ID))
                .ToListAsync();
            users = userList.ToDictionary(x => x.ID!.Value);
        }

        List<CommentTreeDto> nodes = comments.Select(x =>
        {
            bool anonymous = x.IsAnonymity || x.UserID == Guid.Empty;
            User? user = x.UserID == Guid.Empty ? null : users.GetValueOrDefault(x.UserID);
            return new CommentTreeDto
            {
                ID = x.ID!.Value,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                AuthorName = anonymous ? "匿名" : user?.NickName ?? user?.Name ?? "用户",
                AuthorAvatar = anonymous ? null : user?.AvatarUrl,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime
            };
        }).ToList();

        Dictionary<Guid, CommentTreeDto> nodeMap = nodes.ToDictionary(x => x.ID);
        List<CommentTreeDto> roots = [];
        foreach (CommentTreeDto node in nodes)
        {
            if (node.ParentCommentID.HasValue
                && node.ParentCommentID != node.ID
                && nodeMap.TryGetValue(node.ParentCommentID.Value, out CommentTreeDto? parent))
            {
                parent.Children.Add(node);
            }
            else
            {
                roots.Add(node);
            }
        }

        return Succee(data: roots, total: nodes.Count);
    }

    /// <summary>
    /// 文章评论数量（公开）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetCommentCountAsync(Guid articleId)
    {
        int count = await dBContext.Comments
            .CountAsync(x => x.Article == articleId && !x.IsDeleted);
        return Succee(data: new { articleId, count });
    }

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
            users = userList.ToDictionary(x => x.ID!.Value, x => x.NickName ?? x.Name ?? "用户");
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
            articles = articleList.ToDictionary(x => x.ID!.Value, x => x.Title);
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
}

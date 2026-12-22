using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章互动能力：登录用户点赞/收藏切换、收藏列表、阅读历史与阅读进度。
public sealed partial class ArticleService
{
    /// <summary>
    /// 切换点赞状态（需登录）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    [Anonymity]
    public async Task<IActionResult> ToggleLikeAsync(Guid articleId)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        bool articleExists = await dBContext.Articles.AnyAsync(x => x.ID == articleId && !x.IsDeleted);
        if (!articleExists)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        ArticleLike? like = await dBContext.ArticleLikes
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && x.ArticleID == articleId);
        bool liked;
        if (like is null)
        {
            like = new ArticleLike
            {
                UserID = userId,
                ArticleID = articleId,
                CreateTime = DateTime.Now,
                IsDeleted = false
            };
            _ = await dBContext.ArticleLikes.AddAsync(like);
            liked = true;
        }
        else
        {
            liked = like.IsDeleted;
            like.IsDeleted = !liked;
            like.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        int likeCount = await dBContext.ArticleLikes.CountAsync(x => x.ArticleID == articleId);
        return Success(data: new LikeResultDto { Liked = liked, LikeCount = likeCount });
    }

    /// <summary>
    /// 切换收藏状态（需登录）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    [Anonymity]
    public async Task<IActionResult> ToggleFavoriteAsync(Guid articleId)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        bool articleExists = await dBContext.Articles.AnyAsync(x => x.ID == articleId && !x.IsDeleted);
        if (!articleExists)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        ArticleFavorite? favorite = await dBContext.ArticleFavorites
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && x.ArticleID == articleId);
        bool favorited;
        if (favorite is null)
        {
            favorite = new ArticleFavorite
            {
                UserID = userId,
                ArticleID = articleId,
                CreateTime = DateTime.Now,
                IsDeleted = false
            };
            _ = await dBContext.ArticleFavorites.AddAsync(favorite);
            favorited = true;
        }
        else
        {
            favorited = favorite.IsDeleted;
            favorite.IsDeleted = !favorited;
            favorite.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        int favoriteCount = await dBContext.ArticleFavorites.CountAsync(x => x.ArticleID == articleId);
        return Success(data: new FavoriteResultDto { Favorited = favorited, FavoriteCount = favoriteCount });
    }

    /// <summary>
    /// 我的收藏列表（需登录）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    [Anonymity]
    public async Task<IActionResult> GetFavoriteArticleListAsync(int page = 1, int size = 10)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);
        DateTime now = DateTime.Now;
        IQueryable<ArticleFavorite> query = dBContext.ArticleFavorites
            .AsNoTracking()
            .Where(x => x.UserID == userId)
            .Where(x => dBContext.Articles.Any(a => a.ID == x.ArticleID && !a.IsDeleted
                && a.Status == ArticleStatus.Published && (a.PublishTime == null || a.PublishTime <= now)));

        int total = await query.CountAsync();
        List<Guid> ids = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => x.ArticleID)
            .ToListAsync();
        if (ids.Count == 0)
        {
            return Success(data: new { total, items = new List<ArticleListDto>() }, total: total);
        }

        List<ArticleListDto> items = await dBContext.Articles
            .AsNoTracking()
            .Where(x => ids.Contains(x.ID))
            .Select(ArticleListProjection)
            .ToListAsync();
        Dictionary<Guid, int> order = ids
            .Select((id, index) => new { id, index })
            .ToDictionary(x => x.id, x => x.index);
        items = items.OrderBy(x => order.GetValueOrDefault(x.ID, int.MaxValue)).ToList();
        await FillArticleListExtraAsync(items);
        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 我的阅读历史（需登录）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    [Anonymity]
    public async Task<IActionResult> GetReadingHistoryAsync(int page = 1, int size = 20)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);
        IQueryable<ArticleReadingHistory> query = dBContext.ArticleReadingHistories
            .AsNoTracking()
            .Where(x => x.UserID == userId)
            .Where(x => dBContext.Articles.Any(a => a.ID == x.ArticleID && !a.IsDeleted));

        int total = await query.CountAsync();
        List<ArticleReadingHistory> histories = await query
            .OrderByDescending(x => x.LastReadTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
        if (histories.Count == 0)
        {
            return Success(data: new { total, items = new List<ReadingHistoryItemDto>() }, total: total);
        }

        Guid[] articleIds = histories.Select(x => x.ArticleID).Distinct().ToArray();
        List<ArticleListDto> articles = await dBContext.Articles
            .AsNoTracking()
            .Where(x => articleIds.Contains(x.ID))
            .Select(ArticleListProjection)
            .ToListAsync();
        await FillArticleListExtraAsync(articles);
        Dictionary<Guid, ArticleListDto> articleMap = articles.ToDictionary(x => x.ID);
        List<ReadingHistoryItemDto> items = [];
        foreach (ArticleReadingHistory history in histories)
        {
            if (articleMap.TryGetValue(history.ArticleID, out ArticleListDto? article))
            {
                items.Add(new ReadingHistoryItemDto
                {
                    Article = article,
                    LastReadTime = history.LastReadTime,
                    Progress = history.Progress
                });
            }
        }
        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 保存阅读进度（需登录，进度 0-100）
    /// </summary>
    /// <param name="dto">文章 ID 与阅读进度</param>
    [Anonymity]
    public async Task<IActionResult> SaveReadingProgressAsync(ReadingProgressDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (dto.ArticleID == Guid.Empty)
        {
            return Error(message: "文章 ID 不能为空", state: 400);
        }
        bool articleExists = await dBContext.Articles.AnyAsync(x => x.ID == dto.ArticleID && !x.IsDeleted);
        if (!articleExists)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        await UpsertReadingHistoryAsync(dto.ArticleID, Math.Clamp(dto.Progress, 0, 100));
        return Success(message: "保存成功");
    }

    /// <summary>
    /// 删除阅读历史（需登录）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    [Anonymity]
    public async Task<IActionResult> RemoveReadingHistoryAsync(Guid articleId)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        ArticleReadingHistory? history = await dBContext.ArticleReadingHistories
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && x.ArticleID == articleId && !x.IsDeleted);
        if (history is null)
        {
            return Warning(message: "记录不存在或已删除", data: new { articleId });
        }

        history.IsDeleted = true;
        history.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { articleId });
    }
}

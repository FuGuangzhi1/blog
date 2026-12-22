using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

public sealed partial class CommentService
{

    /// <summary>
    /// 评论列表（公开）。articleId 为空时返回全部，供后台管理使用。
    /// </summary>
    /// <param name="articleId">文章 ID（传值时只返回已通过审核的评论）</param>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="status">审核状态筛选（仅后台查询使用：0 待审核、1 已通过、2 已拒绝）</param>
    [Anonymity]
    public async Task<IActionResult> GetCommentListAsync(Guid? articleId = null, int page = 1, int size = 20, int? status = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Comment> query = dBContext.Comments.AsNoTracking().Where(x => !x.IsDeleted);
        if (articleId.HasValue && articleId != Guid.Empty)
        {
            // 修改人：fgz
            // 修改时间：2026-12-21 17:45
            // 修改内容：公开文章评论只展示已通过审核的记录；后台全量查询可按 status 过滤。
            query = query.Where(x => x.Article == articleId.Value && x.Status == CommentStatus.Approved);
        }
        else if (status.HasValue)
        {
            query = query.Where(x => (int)x.Status == status.Value);
        }

        int total = await query.CountAsync();
        List<CommentListDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new CommentListDto
            {
                ID = x.ID,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime,
                Status = (int)x.Status
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Success(data: new { total, items }, total: total);
    }


    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：公开最新评论、评论回收站与恢复接口。
    /// <summary>
    /// 最新评论（公开，供侧边栏/关于页展示，仅展示已通过审核的评论）
    /// </summary>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetLatestCommentListAsync(int size = 10)
    {
        size = Math.Clamp(size, 1, 50);
        List<CommentListDto> items = await dBContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == CommentStatus.Approved)
            .OrderByDescending(x => x.CreateTime)
            .Take(size)
            .Select(x => new CommentListDto
            {
                ID = x.ID,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime,
                Status = (int)x.Status
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Success(data: items, total: items.Count);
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
                ID = x.ID,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime,
                Status = (int)x.Status
            })
            .ToListAsync();

        await FillAuthorAndArticleAsync(items);
        return Success(data: new { total, items }, total: total);
    }


    // 新增人：fgz
    // 新增时间：2026-12-04 10:30
    // 新增内容：补充评论树与评论数量接口，文章详情页可直接展示楼中楼和评论总数。
    /// <summary>
    /// 评论树（公开，按父子关系返回，仅展示已通过审核的评论）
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
            .Where(x => x.Article == articleId && !x.IsDeleted && x.Status == CommentStatus.Approved)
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
            users = userList.ToDictionary(x => x.ID);
        }

        List<CommentTreeDto> nodes = comments.Select(x =>
        {
            bool anonymous = x.IsAnonymity || x.UserID == Guid.Empty;
            User? user = x.UserID == Guid.Empty ? null : users.GetValueOrDefault(x.UserID);
            return new CommentTreeDto
            {
                ID = x.ID,
                CommentContent = x.CommentContent,
                UserID = x.UserID,
                AuthorName = anonymous ? "匿名" : user?.NickName ?? user?.Name ?? "用户",
                AuthorAvatar = anonymous ? null : user?.AvatarUrl,
                Level = x.Level,
                ArticleID = x.Article,
                ParentCommentID = x.ParentCommentID,
                IsAnonymity = x.IsAnonymity,
                CreateTime = x.CreateTime,
                Status = (int)x.Status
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

        return Success(data: roots, total: nodes.Count);
    }


    /// <summary>
    /// 文章评论数量（公开，仅统计已通过审核的评论）
    /// </summary>
    /// <param name="articleId">文章 ID</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetCommentCountAsync(Guid articleId)
    {
        int count = await dBContext.Comments
            .CountAsync(x => x.Article == articleId && !x.IsDeleted && x.Status == CommentStatus.Approved);
        return Success(data: new { articleId, count });
    }

}

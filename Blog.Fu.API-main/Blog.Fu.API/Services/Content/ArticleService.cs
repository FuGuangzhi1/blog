using Blog.Fu.API.Utilities;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

using System.Linq.Expressions;

namespace Blog.Fu.API.Services;
[NonController]

// 新增人：fgz
// 新增时间：2026-12-03 23:20
// 新增内容：文章模块接口。数据库早已有 Article/ArticleType 设计，但一直没有服务层，现补齐
//           公开列表/详情/类型 与 后台新增/编辑/删除。
/// <summary>
/// 文章服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed partial class ArticleService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor,
    NewsletterService? newsletterService = null) : IAutoApi
{
    // 新增人：fgz
    // 新增时间：2026-12-05 15:45
    // 新增内容：文章列表投影在列表/热榜/相关/后台搜索中重复了五份，抽取为表达式复用，保持原 SQL 不变。
    // 修改人：fgz
    // 修改时间：2026-12-21 17:45
    // 修改内容：投影补充状态、置顶、发布时间与优先取人工摘要，供列表/草稿箱/置顶展示使用。
    private static readonly Expression<Func<Article, ArticleListDto>> ArticleListProjection = x => new ArticleListDto
    {
        ID = x.ID,
        Title = x.Title,
        CoverImg = x.CoverImg,
        Heat = x.Heat,
        ArticleTypeID = x.ArticleTypeID,
        UserID = x.UserID,
        Summary = x.Summary != null && x.Summary != "" ? x.Summary : (x.Content == null ? null : x.Content.Substring(0, 300)),
        CreateTime = x.CreateTime,
        Status = (int)x.Status,
        IsPinned = x.IsPinned,
        PublishTime = x.PublishTime
    };

    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    // 修改人：fgz
    // 修改时间：2026-12-04 10:26
    // 修改内容：列表补全改为一次性填充分类名与作者名；先查列表再在内存组装字典，兼容 EF Core 9。
    // 修改人：fgz
    // 修改时间：2026-12-21 17:45
    // 修改内容：列表同步批量填充标签，避免卡片/后台每行单独查标签。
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
                .ToDictionary(x => x.ID, x => x.Value);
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
                .ToDictionary(x => x.ID, x => x.NickName ?? x.Name ?? "用户");
            foreach (ArticleListDto item in items)
            {
                item.Author = authors.GetValueOrDefault(item.UserID, "用户");
            }
        }

        // 新增人：fgz
        // 新增时间：2026-12-21 17:45
        // 新增内容：批量查询文章标签并回填到列表项。
        Guid[] articleIds = items.Select(x => x.ID).Distinct().ToArray();
        if (articleIds.Length > 0)
        {
            var tagRows = await (
                from articleTag in dBContext.ArticleTags.AsNoTracking()
                join tag in dBContext.Tags.AsNoTracking() on articleTag.TagID equals tag.ID
                where articleIds.Contains(articleTag.ArticleID)
                orderby tag.Sort, tag.Name
                select new
                {
                    articleTag.ArticleID,
                    Tag = new ArticleTagDto { ID = tag.ID, Name = tag.Name, Color = tag.Color }
                }).ToListAsync();
            Dictionary<Guid, List<ArticleTagDto>> tagMap = tagRows
                .GroupBy(x => x.ArticleID)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Tag).ToList());
            foreach (ArticleListDto item in items)
            {
                if (tagMap.TryGetValue(item.ID, out List<ArticleTagDto>? tags))
                {
                    item.Tags = tags;
                }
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
            .Select(x => (Guid?)x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return Guid.Empty;
        }

        return await dBContext.DataDictionaries
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .Select(x => x.ID)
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

        return await IsAdminAsync(userId);
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：管理员（主角角色）判断抽为独立方法，供文章列表包含草稿、AI 生成与详情可见性复用。
    private async Task<bool> IsAdminAsync(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            return false;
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

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：公开可见性判断：已发布且到达发布时间（或未设置发布时间）。
    private static bool IsPubliclyVisible(Article article)
    {
        return article.Status == ArticleStatus.Published
            && (article.PublishTime is null || article.PublishTime <= DateTime.Now);
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：当前请求的访客标识，供文章热度按天去重使用。
    private string GetCurrentVisitorKey() => VisitorKeyHelper.GetVisitorKey(HttpContext);

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：加载某篇文章的标签列表。
    private async Task<List<ArticleTagDto>> LoadArticleTagsAsync(Guid articleId)
    {
        return await (
            from articleTag in dBContext.ArticleTags.AsNoTracking()
            join tag in dBContext.Tags.AsNoTracking() on articleTag.TagID equals tag.ID
            where articleTag.ArticleID == articleId
            orderby tag.Sort, tag.Name
            select new ArticleTagDto { ID = tag.ID, Name = tag.Name, Color = tag.Color }).ToListAsync();
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：同步文章标签：按名称匹配已有标签（忽略大小写），不存在时自动创建，再重建关联。
    private async Task SyncArticleTagsAsync(Guid articleId, IEnumerable<string>? tagNames)
    {
        List<string> names = (tagNames ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Where(x => x.Length > 0)
            .Select(x => x.Length > 50 ? x[..50] : x)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(10)
            .ToList();

        List<Tag> allTags = await dBContext.Tags.AsTracking().ToListAsync();
        Dictionary<string, Tag> tagMap = allTags
            .Where(x => !string.IsNullOrWhiteSpace(x.Name))
            .GroupBy(x => x.Name!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        List<Guid> tagIds = [];
        foreach (string name in names)
        {
            if (tagMap.TryGetValue(name, out Tag? existing))
            {
                tagIds.Add(existing.ID);
                continue;
            }

            Tag tag = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Name = name,
                Sort = 0
            };
            tag.InitDomainEntity();
            _ = await dBContext.Tags.AddAsync(tag);
            _ = await dBContext.SaveChangesAsync();
            tagMap[name] = tag;
            tagIds.Add(tag.ID);
        }

        _ = await dBContext.ArticleTags
            .IgnoreQueryFilters()
            .Where(x => x.ArticleID == articleId)
            .ExecuteDeleteAsync();

        if (tagIds.Count == 0)
        {
            return;
        }

        DateTime now = DateTime.Now;
        await dBContext.ArticleTags.AddRangeAsync(tagIds.Distinct().Select(tagId => new ArticleTag
        {
            ArticleID = articleId,
            TagID = tagId,
            CreateTime = now,
            IsDeleted = false
        }));
        _ = await dBContext.SaveChangesAsync();
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：记录/更新登录用户的阅读历史；progress 为空时保留原进度。
    private async Task UpsertReadingHistoryAsync(Guid articleId, int? progress = null)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty || userId == Blog.Fu.Entities.SystemUsers.GuestId)
        {
            return;
        }

        ArticleReadingHistory? history = await dBContext.ArticleReadingHistories
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && x.ArticleID == articleId);
        if (history is null)
        {
            history = new ArticleReadingHistory
            {
                UserID = userId,
                ArticleID = articleId,
                LastReadTime = DateTime.Now,
                Progress = Math.Clamp(progress ?? 0, 0, 100),
                CreateTime = DateTime.Now,
                IsDeleted = false
            };
            _ = await dBContext.ArticleReadingHistories.AddAsync(history);
        }
        else
        {
            history.IsDeleted = false;
            history.LastReadTime = DateTime.Now;
            if (progress.HasValue)
            {
                history.Progress = Math.Clamp(progress.Value, 0, 100);
            }
            history.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
    }
}

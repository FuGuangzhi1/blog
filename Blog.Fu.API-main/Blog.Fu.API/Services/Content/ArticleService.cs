using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

using System.Linq.Expressions;

namespace Blog.Fu.API.Services.API;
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
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    // 新增人：fgz
    // 新增时间：2026-12-05 15:45
    // 新增内容：文章列表投影在列表/热榜/相关/后台搜索中重复了五份，抽取为表达式复用，保持原 SQL 不变。
    private static readonly Expression<Func<Article, ArticleListDto>> ArticleListProjection = x => new ArticleListDto
    {
        ID = x.ID,
        Title = x.Title,
        CoverImg = x.CoverImg,
        Heat = x.Heat,
        ArticleTypeID = x.ArticleTypeID,
        UserID = x.UserID,
        Summary = x.Content == null ? null : x.Content.Substring(0, 300),
        CreateTime = x.CreateTime
    };

    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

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

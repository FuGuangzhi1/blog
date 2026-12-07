using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;
[NonController]

// 新增人：fgz
// 新增时间：2026-12-03 23:28
// 新增内容：评论模块接口。补齐公开评论列表/发表评论，以及后台删除评论。
/// <summary>
/// 评论服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed partial class CommentService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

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
            users = userList.ToDictionary(x => x.ID, x => x.NickName ?? x.Name ?? "用户");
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
            articles = articleList.ToDictionary(x => x.ID, x => x.Title);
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

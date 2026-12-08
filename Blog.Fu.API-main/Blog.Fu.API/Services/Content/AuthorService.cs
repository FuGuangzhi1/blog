using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Site;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-04 11:18
// 新增内容：公开作者服务。作者主页只返回昵称、头像、GitHub、文章数与关注数，
//           不暴露邮箱、手机号、住址等隐私字段。
/// <summary>
/// 公开作者服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class AuthorService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 作者公开资料
    /// </summary>
    /// <param name="id">作者用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetAuthorProfileAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return Error(message: "作者 ID 不能为空", state: 400);
        }

        User? user = await dBContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (user is null)
        {
            return Error(message: "作者不存在", state: 404);
        }

        return Succee(data: new AuthorProfileDto
        {
            ID = user.ID,
            Account = user.Account,
            Name = user.Name,
            NickName = user.NickName,
            AvatarUrl = user.AvatarUrl,
            GitHub = user.GitHub,
            Hobby = user.Hobby,
            CreateTime = user.CreateTime,
            ArticleCount = await dBContext.Articles
                .CountAsync(x => x.UserID == id && !x.IsDeleted),
            FollowerCount = await dBContext.UserRelationships
                .CountAsync(x => x.ObjectID == id && !x.IsDeleted),
            FollowingCount = await dBContext.UserRelationships
                .CountAsync(x => x.UserID == id && !x.IsDeleted)
        });
    }

    /// <summary>
    /// 作者列表（公开，按文章数量倒序）
    /// </summary>
    /// <param name="size">返回数量</param>
    /// <returns></returns>
    public async Task<IActionResult> GetAuthorListAsync(int size = 20)
    {
        size = Math.Clamp(size, 1, 50);

        var articleGroups = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .GroupBy(x => x.UserID)
            .Select(x => new { UserID = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .Take(size)
            .ToListAsync();

        Guid?[] userIds = articleGroups.Select(x => (Guid?)x.UserID).ToArray();
        List<User> users = await dBContext.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.ID) && !x.IsDeleted)
            .ToListAsync();
        Dictionary<Guid, User> userMap = users
            .ToDictionary(x => x.ID);

        List<AuthorSummaryDto> items = [];
        foreach (var group in articleGroups)
        {
            if (!userMap.TryGetValue(group.UserID, out User? user))
            {
                continue;
            }

            items.Add(new AuthorSummaryDto
            {
                ID = group.UserID,
                Name = user.Name,
                NickName = user.NickName,
                AvatarUrl = user.AvatarUrl,
                ArticleCount = group.Count
            });
        }

        return Succee(data: items, total: items.Count);
    }
}

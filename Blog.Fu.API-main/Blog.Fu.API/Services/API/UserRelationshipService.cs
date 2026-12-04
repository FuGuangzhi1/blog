using Blog.Fu.EFCore.Data.DefautDataConfig;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Account;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-04 10:34
// 新增内容：用户关注关系接口。UserRelationship 表早已存在但没有服务层，
//           这里补齐关注/取关、关注列表、粉丝列表与关注状态查询。
/// <summary>
/// 用户关注关系服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class UserRelationshipService(BlogDBContext dBContext,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private const string FollowRelationship = "关注";

    /// <summary>
    /// 关注用户
    /// </summary>
    /// <param name="userId">被关注用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> FollowAsync(Guid userId)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return NoIdentity();
        }
        if (userId == Guid.Empty || userId == currentUserID)
        {
            return Error(message: "关注对象无效", state: 400);
        }

        bool userExists = await dBContext.Users
            .AnyAsync(x => x.ID == userId && !x.IsDeleted);
        if (!userExists)
        {
            return Error(message: "用户不存在", state: 404);
        }

        // 关系表是联合主键，软删除后重新关注需要恢复原记录，不能直接新增。
        UserRelationship? relation = await dBContext.UserRelationships
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == currentUserID && x.ObjectID == userId);
        if (relation is null)
        {
            relation = new UserRelationship
            {
                UserID = currentUserID,
                ObjectID = userId,
                Relationship = FollowRelationship
            };
            relation.InitDomainEntity();
            _ = await dBContext.UserRelationships.AddAsync(relation);
        }
        else if (relation.IsDeleted)
        {
            relation.IsDeleted = false;
            relation.Relationship = FollowRelationship;
            relation.UpdateTime = DateTime.Now;
        }
        else
        {
            return Succee(message: "已经关注了", data: new { userId });
        }

        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "关注成功", data: new { userId });
    }

    /// <summary>
    /// 取消关注
    /// </summary>
    /// <param name="userId">被关注用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> RemoveFollowAsync(Guid userId)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return NoIdentity();
        }

        UserRelationship? relation = await dBContext.UserRelationships
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == currentUserID && x.ObjectID == userId);
        if (relation is null || relation.IsDeleted)
        {
            return Succee(message: "尚未关注该用户", data: new { userId });
        }

        relation.IsDeleted = true;
        relation.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "取消关注成功", data: new { userId });
    }

    /// <summary>
    /// 我的关注列表
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <returns></returns>
    public async Task<IActionResult> GetFollowingListAsync(int page = 1, int size = 20)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return NoIdentity();
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);
        IQueryable<UserRelationship> query = dBContext.UserRelationships
            .AsNoTracking()
            .Where(x => x.UserID == currentUserID && !x.IsDeleted);
        int total = await query.CountAsync();
        List<UserRelationship> relations = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        List<UserBriefDto> items = await ToUserBriefListAsync(relations, isFollowing: true);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 我的粉丝列表
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <returns></returns>
    public async Task<IActionResult> GetFollowerListAsync(int page = 1, int size = 20)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return NoIdentity();
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);
        IQueryable<UserRelationship> query = dBContext.UserRelationships
            .AsNoTracking()
            .Where(x => x.ObjectID == currentUserID && !x.IsDeleted);
        int total = await query.CountAsync();
        List<UserRelationship> relations = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        List<UserBriefDto> items = await ToUserBriefListAsync(relations, isFollowing: false);
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 查询是否已关注某用户
    /// </summary>
    /// <param name="userId">目标用户 ID</param>
    /// <returns></returns>
    public async Task<IActionResult> GetFollowStatusAsync(Guid userId)
    {
        Guid currentUserID = GetCurrentUserID();
        if (currentUserID == Guid.Empty)
        {
            return NoIdentity();
        }

        bool isFollowing = await dBContext.UserRelationships
            .AnyAsync(x => x.UserID == currentUserID && x.ObjectID == userId && !x.IsDeleted);
        int followerCount = await dBContext.UserRelationships
            .CountAsync(x => x.ObjectID == userId && !x.IsDeleted);
        int followingCount = await dBContext.UserRelationships
            .CountAsync(x => x.UserID == userId && !x.IsDeleted);

        return Succee(data: new
        {
            userId,
            isFollowing,
            followerCount,
            followingCount
        });
    }

    private async Task<List<UserBriefDto>> ToUserBriefListAsync(List<UserRelationship> relations,
        bool isFollowing)
    {
        if (relations.Count == 0)
        {
            return [];
        }

        Guid[] targetIDs = relations
            .Select(x => isFollowing ? x.ObjectID : x.UserID)
            .Distinct()
            .ToArray();
        Guid?[] targetIDsNullable = targetIDs.Select(x => (Guid?)x).ToArray();
        List<User> users = await dBContext.Users
            .AsNoTracking()
            .Where(x => targetIDsNullable.Contains(x.ID))
            .ToListAsync();
        Dictionary<Guid, User> userMap = users
            .Where(x => x.ID.HasValue)
            .ToDictionary(x => x.ID!.Value);

        List<UserBriefDto> items = [];
        foreach (UserRelationship relation in relations)
        {
            Guid targetID = isFollowing ? relation.ObjectID : relation.UserID;
            if (!userMap.TryGetValue(targetID, out User? user))
            {
                continue;
            }

            items.Add(new UserBriefDto
            {
                ID = targetID,
                Account = user.Account,
                Name = user.Name,
                NickName = user.NickName,
                AvatarUrl = user.AvatarUrl,
                Relationship = relation.Relationship,
                CreateTime = relation.CreateTime
            });
        }

        return items;
    }

    private Guid GetCurrentUserID() => HttpContext.GetUserId();
}

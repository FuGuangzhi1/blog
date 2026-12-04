using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-04 10:45
// 新增内容：首页仪表盘聚合接口。登录后返回文章/评论/日记/用户/图片数量与最近记录，
//           避免前端分别调用多个权限不同的接口（普通账号调用用户列表会 403）。
/// <summary>
/// 仪表盘服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class DashboardService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 获取仪表盘统计与最近动态
    /// </summary>
    public async Task<IActionResult> GetSummaryAsync()
    {
        int articleCount = await dBContext.Articles.CountAsync(x => !x.IsDeleted);
        int commentCount = await dBContext.Comments.CountAsync(x => !x.IsDeleted);
        int diaryCount = await dBContext.Diarys.CountAsync(x => !x.IsDeleted);
        int userCount = await dBContext.Users.CountAsync(x => !x.IsDeleted);
        int pictureCount = await dBContext.FileDatas
            .CountAsync(x => !x.IsDeleted && x.GuidName != null && x.GuidName.StartsWith("picture/"));

        List<DashboardArticleDto> recentArticles = await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(5)
            .Select(x => new DashboardArticleDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                Heat = x.Heat,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        List<DashboardDiaryDto> recentDiaries = await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(5)
            .Select(x => new DashboardDiaryDto
            {
                ID = x.ID!.Value,
                Title = x.Title,
                Mood = x.Mood,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        List<Comment> recentCommentEntities = await dBContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Take(5)
            .ToListAsync();

        Dictionary<Guid, string> userNames = await GetUserNamesAsync(
            recentCommentEntities.Select(x => x.UserID).ToList());

        List<DashboardCommentDto> recentComments = recentCommentEntities
            .Select(x => new DashboardCommentDto
            {
                ID = x.ID!.Value,
                Content = x.CommentContent,
                AuthorName = userNames.GetValueOrDefault(x.UserID),
                CreateTime = x.CreateTime
            })
            .ToList();

        return Succee(data: new DashboardSummaryDto
        {
            ArticleCount = articleCount,
            CommentCount = commentCount,
            DiaryCount = diaryCount,
            UserCount = userCount,
            PictureCount = pictureCount,
            RecentArticles = recentArticles,
            RecentComments = recentComments,
            RecentDiaries = recentDiaries
        });
    }

    /// <summary>
    /// 批量获取用户显示名
    /// </summary>
    /// <param name="userIDs"></param>
    /// <returns></returns>
    private async Task<Dictionary<Guid, string>> GetUserNamesAsync(List<Guid> userIDs)
    {
        if (userIDs.Count == 0)
        {
            return [];
        }

        List<Guid> distinctIDs = userIDs.Distinct().ToList();
        List<Guid?> queryIDs = distinctIDs.Select(x => (Guid?)x).ToList();
        List<User> users = await dBContext.Users
            .AsNoTracking()
            .Where(x => queryIDs.Contains(x.ID))
            .ToListAsync();

        return users.ToDictionary(
            x => x.ID!.Value,
            x => x.NickName ?? x.Name ?? x.Account ?? "未知用户");
    }
}

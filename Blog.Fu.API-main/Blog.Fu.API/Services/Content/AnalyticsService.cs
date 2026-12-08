using Blog.Fu.Entities.DomainModels;

namespace Blog.Fu.API.Services.API;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-05 10:00
// 新增内容：数据洞察服务。按天聚合文章/评论趋势、文章类型分布与热度排行，
//           供后台图表使用；全部基于真实库表，不做假数据。
/// <summary>
/// 数据洞察服务
/// </summary>
/// <param name="dbContext"></param>
public sealed class AnalyticsService(BlogDBContext dbContext) : IAutoApi
{
    /// <summary>
    /// 数据概览
    /// </summary>
    /// <param name="days">趋势天数，默认 14 天</param>
    public async Task<IActionResult> GetOverviewAsync(int days = 14)
    {
        days = Math.Clamp(days, 7, 90);
        DateTime today = DateTime.Today;
        DateTime start = today.AddDays(-(days - 1));

        int articleCount = await dbContext.Articles.CountAsync(x => !x.IsDeleted);
        int commentCount = await dbContext.Comments.CountAsync(x => !x.IsDeleted);
        int diaryCount = await dbContext.Diarys.CountAsync(x => !x.IsDeleted);
        int userCount = await dbContext.Users.CountAsync(x => !x.IsDeleted);
        int pictureCount = await dbContext.FileDatas.CountAsync(x => !x.IsDeleted);
        long totalHeat = await dbContext.Articles
            .Where(x => !x.IsDeleted)
            .SumAsync(x => (long?)x.Heat) ?? 0;

        List<DateTime> articleTimes = await dbContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CreateTime >= start)
            .Select(x => x.CreateTime)
            .ToListAsync();
        List<DateTime> commentTimes = await dbContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CreateTime >= start)
            .Select(x => x.CreateTime)
            .ToListAsync();

        Dictionary<DateTime, int> articleMap = articleTimes
            .GroupBy(x => x.Date)
            .ToDictionary(x => x.Key, x => x.Count());
        Dictionary<DateTime, int> commentMap = commentTimes
            .GroupBy(x => x.Date)
            .ToDictionary(x => x.Key, x => x.Count());
        List<object> trend = [];
        for (int i = 0; i < days; i++)
        {
            DateTime day = start.AddDays(i);
            _ = articleMap.TryGetValue(day, out int articleDay);
            _ = commentMap.TryGetValue(day, out int commentDay);
            trend.Add(new { date = day.ToString("yyyy-MM-dd"), articles = articleDay, comments = commentDay });
        }

        List<object> topArticles = (await dbContext.Articles
                .AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.Heat)
                .Take(8)
                .Select(x => new { id = x.ID, title = x.Title, heat = x.Heat, createTime = x.CreateTime })
                .ToListAsync())
            .Cast<object>()
            .ToList();

        List<Guid> typeIds = await dbContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.ArticleTypeID != Guid.Empty)
            .Select(x => x.ArticleTypeID)
            .ToListAsync();
        List<Guid?> nullableTypeIds = typeIds.Distinct().Select(x => (Guid?)x).ToList();
        List<DataDictionary> typeDictionaries = await dbContext.DataDictionaries
            .AsNoTracking()
            .Where(x => nullableTypeIds.Contains(x.ID) && !x.IsDeleted)
            .ToListAsync();
        Dictionary<Guid, string> typeNames = typeDictionaries.ToDictionary(x => x.ID, x => x.Value);
        List<object> types = typeIds
            .GroupBy(x => x)
            .Select(x => new
            {
                name = typeNames.GetValueOrDefault(x.Key, "未分类"),
                value = x.Count()
            })
            .OrderByDescending(x => x.value)
            .Cast<object>()
            .ToList();

        int todayArticles = articleTimes.Count(x => x.Date == today);
        int todayComments = commentTimes.Count(x => x.Date == today);
        int weekComments = commentTimes.Count(x => x.Date >= today.AddDays(-6));

        return Succee(data: new
        {
            generatedAt = DateTime.Now,
            kpis = new
            {
                articles = articleCount,
                comments = commentCount,
                diaries = diaryCount,
                users = userCount,
                pictures = pictureCount,
                totalHeat,
                todayArticles,
                todayComments,
                weekComments
            },
            trend,
            topArticles,
            types
        });
    }
}

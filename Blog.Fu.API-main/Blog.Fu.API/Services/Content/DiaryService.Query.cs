using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;

public sealed partial class DiaryService
{
    /// <summary>
    /// 日记列表（公开）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="keyword">标题/内容关键字</param>
    /// <param name="mood">心情筛选</param>
    /// <param name="weather">天气筛选</param>
    /// <param name="year">归档年份（可选）</param>
    /// <param name="month">归档月份（可选，需同时传年份）</param>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetDiaryListAsync(int page = 1, int size = 10,
        string? keyword = null, string? mood = null, string? weather = null,
        int? year = null, int? month = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);

        IQueryable<Diary> query = dBContext.Diaries.AsNoTracking().Where(x => !x.IsDeleted);
        // 新增人：fgz
        // 新增时间：2026-12-04 10:30
        // 新增内容：列表增加关键字、心情、天气筛选，便于前台按条件翻阅日记。
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x =>
                (x.Title != null && x.Title.Contains(key))
                || (x.Content != null && x.Content.Contains(key)));
        }
        if (!string.IsNullOrWhiteSpace(mood))
        {
            string moodValue = mood.Trim();
            query = query.Where(x => x.Mood == moodValue);
        }
        if (!string.IsNullOrWhiteSpace(weather))
        {
            string weatherValue = weather.Trim();
            query = query.Where(x => x.Weather == weatherValue);
        }
        // 新增人：fgz
        // 新增时间：2026-12-04 10:33
        // 新增内容：支持按年月筛选，配合日记归档接口实现按月份翻阅。
        if (year.HasValue)
        {
            query = query.Where(x => x.CreateTime.Year == year.Value);
        }
        if (month is >= 1 and <= 12)
        {
            query = query.Where(x => x.CreateTime.Month == month.Value);
        }

        int total = await query.CountAsync();
        List<DiaryListDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new DiaryListDto
            {
                ID = x.ID,
                Title = x.Title,
                Weather = x.Weather,
                Mood = x.Mood,
                Content = x.Content,
                CreateTime = x.CreateTime
            })
            .ToListAsync();
        return Success(data: new { total, items }, total: total);
    }


    /// <summary>
    /// 日记详情（公开）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetDiaryDetailAsync(Guid id)
    {
        Diary? diary = await dBContext.Diaries
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (diary is null)
        {
            return Error(message: "日记不存在或已删除", state: 404);
        }

        return Success(data: new DiaryListDto
        {
            ID = diary.ID,
            Title = diary.Title,
            Weather = diary.Weather,
            Mood = diary.Mood,
            Content = diary.Content,
            CreateTime = diary.CreateTime
        });
    }


    // 新增人：fgz
    // 新增时间：2026-12-04 10:30
    // 新增内容：补充日记归档与筛选项接口，供前台时间轴和筛选下拉框使用。
    /// <summary>
    /// 日记归档（公开，按年月统计数量）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetDiaryArchiveAsync()
    {
        // 修改人：fgz
        // 修改时间：2026-12-10 17:12
        // 修改内容：归档统计改为数据库 GROUP BY，避免全表 CreateTime 拉到内存。
        List<ArchiveDto> items = await dBContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .GroupBy(x => new { x.CreateTime.Year, x.CreateTime.Month })
            .Select(x => new ArchiveDto
            {
                Year = x.Key.Year,
                Month = x.Key.Month,
                Count = x.Count()
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToListAsync();

        return Success(data: items, total: items.Count);
    }


    /// <summary>
    /// 日记筛选项（公开，返回已使用过的心情与天气）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetDiaryOptionsAsync()
    {
        List<string> moods = await dBContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Mood != null && x.Mood != "")
            .Select(x => x.Mood!)
            .Distinct()
            .ToListAsync();
        List<string> weathers = await dBContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Weather != null && x.Weather != "")
            .Select(x => x.Weather!)
            .Distinct()
            .ToListAsync();

        return Success(data: new { moods, weathers });
    }


    /// <summary>
    /// 随机一条日记（公开，用于首页/关于页“今日一句”）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetRandomDiaryAsync()
    {
        int count = await dBContext.Diaries.CountAsync(x => !x.IsDeleted);
        if (count == 0)
        {
            return Success(message: "暂无日记", data: null);
        }

        int skip = Random.Shared.Next(count);
        Diary? diary = await dBContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Skip(skip)
            .Take(1)
            .FirstOrDefaultAsync();

        return Success(data: diary is null ? null : new DiaryListDto
        {
            ID = diary.ID,
            Title = diary.Title,
            Weather = diary.Weather,
            Mood = diary.Mood,
            Content = diary.Content,
            CreateTime = diary.CreateTime
        });
    }


    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：日记回收站与恢复接口。
    /// <summary>
    /// 已删除日记列表（管理员，回收站）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> GetDeletedDiaryListAsync(int page = 1, int size = 20)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Diary> query = dBContext.Diaries
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.IsDeleted);
        int total = await query.CountAsync();
        List<DiaryListDto> items = await query
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(x => new DiaryListDto
            {
                ID = x.ID,
                Title = x.Title,
                Weather = x.Weather,
                Mood = x.Mood,
                Content = x.Content,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        return Success(data: new { total, items }, total: total);
    }

}
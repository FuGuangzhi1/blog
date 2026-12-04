using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

using Blog.Fu.EFCore.Data.DefautDataConfig;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-03 23:34
// 新增内容：日记模块接口。数据库已有 Diary 表，补齐公开列表/详情与后台增删改。
/// <summary>
/// 日记服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class DiaryService(BlogDBContext dBContext) : IAutoApi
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

        IQueryable<Diary> query = dBContext.Diarys.AsNoTracking().Where(x => !x.IsDeleted);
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
                ID = x.ID!.Value,
                Title = x.Title,
                Weather = x.Weather,
                Mood = x.Mood,
                Content = x.Content,
                CreateTime = x.CreateTime
            })
            .ToListAsync();
        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 日记详情（公开）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetDiaryDetailAsync(Guid id)
    {
        Diary? diary = await dBContext.Diarys
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (diary is null)
        {
            return Error(message: "日记不存在或已删除", state: 404);
        }

        return Succee(data: new DiaryListDto
        {
            ID = diary.ID!.Value,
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
        List<DateTime> createTimes = await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => x.CreateTime)
            .ToListAsync();

        List<ArchiveDto> items = createTimes
            .GroupBy(x => new { x.Year, x.Month })
            .Select(x => new ArchiveDto
            {
                Year = x.Key.Year,
                Month = x.Key.Month,
                Count = x.Count()
            })
            .OrderByDescending(x => x.Year)
            .ThenByDescending(x => x.Month)
            .ToList();

        return Succee(data: items, total: items.Count);
    }

    /// <summary>
    /// 日记筛选项（公开，返回已使用过的心情与天气）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetDiaryOptionsAsync()
    {
        List<string> moods = await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Mood != null && x.Mood != "")
            .Select(x => x.Mood!)
            .Distinct()
            .ToListAsync();
        List<string> weathers = await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Weather != null && x.Weather != "")
            .Select(x => x.Weather!)
            .Distinct()
            .ToListAsync();

        return Succee(data: new { moods, weathers });
    }

    /// <summary>
    /// 随机一条日记（公开，用于首页/关于页“今日一句”）
    /// </summary>
    /// <returns></returns>
    [Anonymity]
    public async Task<IActionResult> GetRandomDiaryAsync()
    {
        int count = await dBContext.Diarys.CountAsync(x => !x.IsDeleted);
        if (count == 0)
        {
            return Succee(message: "暂无日记", data: null);
        }

        int skip = Random.Shared.Next(count);
        Diary? diary = await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .Skip(skip)
            .Take(1)
            .FirstOrDefaultAsync();

        return Succee(data: diary is null ? null : new DiaryListDto
        {
            ID = diary.ID!.Value,
            Title = diary.Title,
            Weather = diary.Weather,
            Mood = diary.Mood,
            Content = diary.Content,
            CreateTime = diary.CreateTime
        });
    }

    /// <summary>
    /// 新增日记（管理员）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> AddDiaryAsync(DiarySaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title) && string.IsNullOrWhiteSpace(dto.Content))
        {
            return Error(message: "标题和内容不能同时为空", state: 400);
        }

        Diary diary = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Title = dto.Title,
            Weather = dto.Weather,
            Mood = dto.Mood,
            Content = dto.Content
        };
        diary.InitDomainEntity();

        _ = await dBContext.Diarys.AddAsync(diary);
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功", data: new { id = diary.ID });
    }

    /// <summary>
    /// 编辑日记（管理员）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> EditDiaryAsync(DiarySaveDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "日记 ID 不能为空", state: 400);
        }

        Diary? diary = await dBContext.Diarys
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }

        diary.Title = dto.Title;
        diary.Weather = dto.Weather;
        diary.Mood = dto.Mood;
        diary.Content = dto.Content;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "修改成功", data: new { id = diary.ID });
    }

    /// <summary>
    /// 删除日记（管理员，软删除）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> RemoveDiaryAsync(Guid id)
    {
        Diary? diary = await dBContext.Diarys
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }

        diary.IsDeleted = true;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "删除成功", data: new { id = id });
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

        IQueryable<Diary> query = dBContext.Diarys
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
                ID = x.ID!.Value,
                Title = x.Title,
                Weather = x.Weather,
                Mood = x.Mood,
                Content = x.Content,
                CreateTime = x.CreateTime
            })
            .ToListAsync();

        return Succee(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 恢复已删除日记（管理员）
    /// </summary>
    /// <param name="id">日记 ID</param>
    /// <returns></returns>
    [Role("主角")]
    [HttpPut]
    public async Task<IActionResult> RestoreDiaryAsync(Guid id)
    {
        Diary? diary = await dBContext.Diarys
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (diary is null)
        {
            return Warning(message: "日记不存在或未被删除", data: new { id });
        }

        diary.IsDeleted = false;
        diary.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "恢复成功", data: new { id });
    }
}

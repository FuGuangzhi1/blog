using Blog.Fu.Entities.DomainModels.Life;
using Blog.Fu.Entities.DtoModels.Life;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

using System.Globalization;

namespace Blog.Fu.API.Services.Life;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手服务：个人待办清单与习惯每日打卡。所有数据按当前登录用户隔离。
/// <summary>
/// 生活助手服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class LifeService(BlogDBContext dBContext, IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private Guid GetCurrentUserID() => HttpContext.GetUserId();

    /// <summary>
    /// 获取待办列表（可按日期与完成状态筛选）
    /// </summary>
    /// <param name="date">日期 yyyy-MM-dd，可选</param>
    /// <param name="status">状态：all / open / done</param>
    [Anonymity]
    public async Task<IActionResult> GetTodoListAsync(string? date = null, string? status = null)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        IQueryable<TodoItem> query = dBContext.TodoItems.AsNoTracking().Where(x => !x.IsDeleted && x.UserID == userId);
        if (!string.IsNullOrWhiteSpace(date))
        {
            if (!TryParseDate(date, out DateTime day))
            {
                return Error(message: "日期格式不正确", state: 400);
            }
            DateTime nextDay = day.AddDays(1);
            query = query.Where(x => x.DueDate != null && x.DueDate >= day && x.DueDate < nextDay);
        }
        if (string.Equals(status, "open", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => !x.IsCompleted);
        }
        else if (string.Equals(status, "done", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x => x.IsCompleted);
        }

        List<TodoItemDto> items = await query
            .OrderBy(x => x.IsCompleted)
            .ThenByDescending(x => x.Priority)
            .ThenBy(x => x.DueDate == null)
            .ThenBy(x => x.DueDate)
            .ThenByDescending(x => x.CreateTime)
            .Select(x => new TodoItemDto
            {
                ID = x.ID,
                Title = x.Title,
                Note = x.Note,
                Priority = x.Priority,
                DueDate = x.DueDate,
                IsCompleted = x.IsCompleted,
                CompletedTime = x.CompletedTime,
                CreateTime = x.CreateTime
            })
            .ToListAsync();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增待办
    /// </summary>
    /// <param name="dto">标题、备注、优先级与截止日期</param>
    [Anonymity]
    public async Task<IActionResult> AddTodoAsync(TodoSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        string? title = NormalizeText(dto.Title, 200);
        if (title is null)
        {
            return Error(message: "待办标题不能为空", state: 400);
        }

        TodoItem todo = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = userId,
            Title = title,
            Note = NormalizeText(dto.Note, 1000),
            Priority = Math.Clamp(dto.Priority ?? 1, 0, 2),
            DueDate = dto.DueDate?.Date
        };
        todo.InitDomainEntity();
        _ = await dBContext.TodoItems.AddAsync(todo);
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "添加成功", data: new { id = todo.ID });
    }

    /// <summary>
    /// 编辑待办
    /// </summary>
    /// <param name="dto">待办 ID 与修改内容</param>
    [Anonymity]
    public async Task<IActionResult> EditTodoAsync(TodoSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "待办 ID 不能为空", state: 400);
        }
        string? title = NormalizeText(dto.Title, 200);
        if (title is null)
        {
            return Error(message: "待办标题不能为空", state: 400);
        }

        TodoItem? todo = await dBContext.TodoItems
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && x.UserID == userId && !x.IsDeleted);
        if (todo is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }

        todo.Title = title;
        todo.Note = NormalizeText(dto.Note, 1000);
        todo.Priority = Math.Clamp(dto.Priority ?? todo.Priority, 0, 2);
        todo.DueDate = dto.DueDate?.Date;
        todo.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id = todo.ID });
    }

    /// <summary>
    /// 切换待办完成状态
    /// </summary>
    /// <param name="id">待办 ID</param>
    [Anonymity]
    public async Task<IActionResult> ToggleTodoAsync(Guid id)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        TodoItem? todo = await dBContext.TodoItems
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.UserID == userId && !x.IsDeleted);
        if (todo is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        todo.IsCompleted = !todo.IsCompleted;
        todo.CompletedTime = todo.IsCompleted ? DateTime.Now : null;
        todo.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(data: new
        {
            id = todo.ID,
            isCompleted = todo.IsCompleted,
            completedTime = todo.CompletedTime
        });
    }

    /// <summary>
    /// 删除待办（软删除）
    /// </summary>
    /// <param name="id">待办 ID</param>
    [Anonymity]
    public async Task<IActionResult> RemoveTodoAsync(Guid id)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        TodoItem? todo = await dBContext.TodoItems
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.UserID == userId && !x.IsDeleted);
        if (todo is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        todo.IsDeleted = true;
        todo.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 获取习惯列表（含今日是否打卡、连续天数与近 7 天记录）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetHabitListAsync()
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        DateTime today = DateTime.Today;
        List<Habit> habits = await dBContext.Habits
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.UserID == userId)
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.CreateTime)
            .ToListAsync();
        List<HabitCheckin> checkins = await dBContext.HabitCheckins
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.UserID == userId)
            .ToListAsync();
        ILookup<Guid, DateTime> dateMap = checkins.ToLookup(x => x.HabitID, x => x.CheckinDate.Date);
        List<HabitItemDto> items = habits.Select(habit =>
        {
            HashSet<DateTime> dates = dateMap[habit.ID].ToHashSet();
            return BuildHabitDto(habit, dates, today);
        }).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增/编辑习惯
    /// </summary>
    /// <param name="dto">习惯 ID（编辑时传）、名称、颜色与排序</param>
    [Anonymity]
    public async Task<IActionResult> SaveHabitAsync(HabitSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        string? name = NormalizeText(dto.Name, 100);
        if (name is null)
        {
            return Error(message: "习惯名称不能为空", state: 400);
        }

        Habit? habit;
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            habit = new Habit
            {
                ID = GuidHelper.GetNewSqlGuid(),
                UserID = userId,
                Name = name,
                Color = NormalizeText(dto.Color, 20),
                Sort = dto.Sort
            };
            habit.InitDomainEntity();
            _ = await dBContext.Habits.AddAsync(habit);
        }
        else
        {
            habit = await dBContext.Habits
                .AsTracking()
                .FirstOrDefaultAsync(x => x.ID == dto.ID && x.UserID == userId && !x.IsDeleted);
            if (habit is null)
            {
                return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
            }
            habit.Name = name;
            habit.Color = NormalizeText(dto.Color, 20);
            habit.Sort = dto.Sort;
            habit.UpdateTime = DateTime.Now;
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "保存成功", data: new { id = habit.ID });
    }

    /// <summary>
    /// 删除习惯（软删除习惯并清理打卡记录）
    /// </summary>
    /// <param name="id">习惯 ID</param>
    [Anonymity]
    public async Task<IActionResult> RemoveHabitAsync(Guid id)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        Habit? habit = await dBContext.Habits
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.UserID == userId && !x.IsDeleted);
        if (habit is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        habit.IsDeleted = true;
        habit.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        _ = await dBContext.HabitCheckins
            .IgnoreQueryFilters()
            .Where(x => x.HabitID == id)
            .ExecuteDeleteAsync();
        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 切换习惯某天打卡状态（默认今天，允许补卡但不允许未来日期）
    /// </summary>
    /// <param name="habitId">习惯 ID</param>
    /// <param name="date">日期 yyyy-MM-dd，可选</param>
    [Anonymity]
    public async Task<IActionResult> ToggleHabitCheckinAsync(Guid habitId, string? date = null)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        Habit? habit = await dBContext.Habits
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == habitId && x.UserID == userId && !x.IsDeleted);
        if (habit is null)
        {
            return Error(message: "数据不存在或已删除", state: 404);
        }

        DateTime today = DateTime.Today;
        DateTime target = today;
        if (!string.IsNullOrWhiteSpace(date))
        {
            if (!TryParseDate(date, out target))
            {
                return Error(message: "日期格式不正确", state: 400);
            }
        }
        if (target > today)
        {
            return Error(message: "不能给未来日期打卡", state: 400);
        }

        HabitCheckin? checkin = await dBContext.HabitCheckins
            .AsTracking()
            .FirstOrDefaultAsync(x => x.HabitID == habitId && x.UserID == userId
                && x.CheckinDate == target && !x.IsDeleted);
        bool checkedNow;
        if (checkin is null)
        {
            HabitCheckin created = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                HabitID = habitId,
                UserID = userId,
                CheckinDate = target
            };
            created.InitDomainEntity();
            _ = await dBContext.HabitCheckins.AddAsync(created);
            checkedNow = true;
        }
        else
        {
            _ = dBContext.HabitCheckins.Remove(checkin);
            checkedNow = false;
        }
        _ = await dBContext.SaveChangesAsync();

        List<DateTime> dates = await dBContext.HabitCheckins
            .AsNoTracking()
            .Where(x => x.HabitID == habitId && x.UserID == userId && !x.IsDeleted)
            .Select(x => x.CheckinDate)
            .ToListAsync();
        HashSet<DateTime> dateSet = dates.Select(x => x.Date).ToHashSet();
        return Success(data: new HabitToggleResultDto
        {
            HabitID = habitId,
            Checked = checkedNow,
            CurrentStreak = CalculateStreak(dateSet, today),
            Last7Days = BuildLast7Days(dateSet, today)
        });
    }

    private static HabitItemDto BuildHabitDto(Habit habit, HashSet<DateTime> dates, DateTime today)
    {
        return new HabitItemDto
        {
            ID = habit.ID,
            Name = habit.Name,
            Color = habit.Color,
            Sort = habit.Sort,
            TodayChecked = dates.Contains(today),
            CurrentStreak = CalculateStreak(dates, today),
            TotalCheckins = dates.Count,
            Last7Days = BuildLast7Days(dates, today),
            CreateTime = habit.CreateTime
        };
    }

    private static int CalculateStreak(HashSet<DateTime> dates, DateTime today)
    {
        DateTime cursor = dates.Contains(today) ? today : today.AddDays(-1);
        int streak = 0;
        while (dates.Contains(cursor))
        {
            streak++;
            cursor = cursor.AddDays(-1);
        }
        return streak;
    }

    private static List<bool> BuildLast7Days(HashSet<DateTime> dates, DateTime today)
    {
        List<bool> days = new(7);
        for (int i = 6; i >= 0; i--)
        {
            days.Add(dates.Contains(today.AddDays(-i)));
        }
        return days;
    }

    private static bool TryParseDate(string value, out DateTime date)
    {
        return DateTime.TryParseExact(value.Trim(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);
    }

    private static string? NormalizeText(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string text = value.Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }
}

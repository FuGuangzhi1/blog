namespace Blog.Fu.Entities.DtoModels.Life;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：生活助手（待办与习惯打卡）DTO。
/// <summary>
/// 待办新增/编辑入参
/// </summary>
public sealed class TodoSaveDto
{
    public Guid? ID { get; set; }
    public string? Title { get; set; }
    public string? Note { get; set; }
    public int? Priority { get; set; }
    public DateTime? DueDate { get; set; }
}

/// <summary>
/// 待办列表项
/// </summary>
public sealed class TodoItemDto
{
    public Guid ID { get; set; }
    public string? Title { get; set; }
    public string? Note { get; set; }
    public int Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedTime { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 习惯新增/编辑入参
/// </summary>
public sealed class HabitSaveDto
{
    public Guid? ID { get; set; }
    public string? Name { get; set; }
    public string? Color { get; set; }
    public int Sort { get; set; }
}

/// <summary>
/// 习惯列表项（含连续打卡与近 7 天记录）
/// </summary>
public sealed class HabitItemDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public string? Color { get; set; }
    public int Sort { get; set; }
    public bool TodayChecked { get; set; }
    public int CurrentStreak { get; set; }
    public int TotalCheckins { get; set; }
    public List<bool> Last7Days { get; set; } = [];
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 习惯打卡切换结果
/// </summary>
public sealed class HabitToggleResultDto
{
    public Guid HabitID { get; set; }
    public bool Checked { get; set; }
    public int CurrentStreak { get; set; }
    public List<bool> Last7Days { get; set; } = [];
}

namespace Blog.Fu.Entities.DomainModels.Life;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：习惯表，按用户隔离，用于每日打卡与连续天数统计。
/// <summary>
/// 习惯表
/// </summary>
[Table("Habit")]
public class Habit : BaseModel
{
    /// <summary>
    /// 所属用户 ID
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 习惯名称
    /// </summary>
    [MaxLength(100)]
    public string? Name { get; set; }

    /// <summary>
    /// 展示颜色
    /// </summary>
    [MaxLength(20)]
    public string? Color { get; set; }

    /// <summary>
    /// 排序值
    /// </summary>
    public int Sort { get; set; }
}

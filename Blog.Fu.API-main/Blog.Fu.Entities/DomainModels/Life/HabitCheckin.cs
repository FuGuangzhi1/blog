namespace Blog.Fu.Entities.DomainModels.Life;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：习惯每日打卡记录表，同一习惯同一天仅允许一条记录。
/// <summary>
/// 习惯打卡记录表
/// </summary>
[Table("HabitCheckin")]
public class HabitCheckin : BaseModel
{
    /// <summary>
    /// 所属习惯 ID
    /// </summary>
    public Guid HabitID { get; set; }

    /// <summary>
    /// 所属用户 ID
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 打卡日期（仅日期部分有效）
    /// </summary>
    public DateTime CheckinDate { get; set; }
}

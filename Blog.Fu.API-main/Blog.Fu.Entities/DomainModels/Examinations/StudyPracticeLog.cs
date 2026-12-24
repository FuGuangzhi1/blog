namespace Blog.Fu.Entities.DomainModels.Examinations;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：刷题作答流水表，用于统计每日练习量、正确率与连续打卡天数。
/// <summary>
/// 刷题作答流水表
/// </summary>
[Table("StudyPracticeLog")]
public class StudyPracticeLog : BaseModel
{
    /// <summary>
    /// 所属用户 ID
    /// </summary>
    public Guid UserID { get; set; }

    /// <summary>
    /// 题目 ID
    /// </summary>
    public Guid QuestionID { get; set; }

    /// <summary>
    /// 所属题库 ID
    /// </summary>
    public Guid? LibraryID { get; set; }

    /// <summary>
    /// 本题是否答对
    /// </summary>
    public bool IsCorrect { get; set; }

    /// <summary>
    /// 练习模式：random / wrong / review
    /// </summary>
    [MaxLength(20)]
    public string? Mode { get; set; }
}

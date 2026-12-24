namespace Blog.Fu.Entities.DomainModels.Examinations;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：刷题掌握度记录表，按用户+题目唯一，记录正确次数、掌握等级与下次复习时间。
/// <summary>
/// 刷题掌握度记录表
/// </summary>
[Table("StudyRecord")]
public class StudyRecord : BaseModel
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
    /// 累计作答次数
    /// </summary>
    public int AttemptCount { get; set; }

    /// <summary>
    /// 累计答对次数
    /// </summary>
    public int CorrectCount { get; set; }

    /// <summary>
    /// 最近一次是否答对
    /// </summary>
    public bool LastCorrect { get; set; }

    /// <summary>
    /// 掌握等级：0 未掌握、1-3 逐步巩固
    /// </summary>
    public int MasteryLevel { get; set; }

    /// <summary>
    /// 是否已掌握（连续答对达到 3 级）
    /// </summary>
    public bool IsMastered { get; set; }

    /// <summary>
    /// 最近作答时间
    /// </summary>
    public DateTime? LastAnswerTime { get; set; }

    /// <summary>
    /// 下次复习时间
    /// </summary>
    public DateTime? NextReviewTime { get; set; }
}

namespace Blog.Fu.Entities.DomainModels.Examinations;

/// <summary>
/// 答案
/// </summary>
[Table("Answer")]
public class Answer : BaseModel
{
    /// <summary>
    /// 答案内容
    /// </summary>
    [MaxLength(1000)]
    public string AnswerDetails { get; set; } = default!;
    /// <summary>
    /// 是否正确
    /// </summary>
    public  bool IsOk { get; set; }
    /// <summary>
    /// 题目ID
    /// </summary>
    public  Guid ExamQuestionID { get; set; }

    // 新增人：fgz
    // 新增时间：2026-12-24 11:00
    // 新增内容：选项/参考答案排序值，保证刷题时选项顺序与编辑时一致。
    /// <summary>
    /// 排序值
    /// </summary>
    public int Sort { get; set; }

    [JsonIgnore] public ExamQuestion? ExamQuestion { get; set; }
}

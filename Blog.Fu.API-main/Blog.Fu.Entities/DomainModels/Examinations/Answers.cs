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

    [JsonIgnore] public ExamQuestion? ExamQuestion { get; set; }
}

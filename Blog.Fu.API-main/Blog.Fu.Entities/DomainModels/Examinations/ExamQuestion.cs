namespace Blog.Fu.Entities.DomainModels.Examinations;


/// <summary>
/// 题目
/// </summary>
[Table("ExamQuestion")]
public class ExamQuestion : BaseModel
{
    /// <summary>
    /// 题目名字
    /// </summary>
    [MaxLength(1000)]
    public string ExamQuestionName { get; set; } = default!;
    /// <summary>
    /// 题目类型
    /// </summary>
    public string ExamQuestionType { get; set; } = default!;
    /// <summary>
    /// 题库ID
    /// </summary>
    public Guid QuestionLibraryID { get; set; }


    [JsonIgnore] public QuestionLibrary? QuestionLibrary { get; set; }
    [JsonIgnore] public ICollection<Answer> Answers { get; set; } = [];
}

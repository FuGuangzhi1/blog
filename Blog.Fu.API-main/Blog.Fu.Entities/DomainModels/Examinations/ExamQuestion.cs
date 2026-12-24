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

    // 新增人：fgz
    // 新增时间：2026-12-24 11:00
    // 新增内容：刷题模式需要的题目解析与难度（1-5），老数据默认难度 1。
    /// <summary>
    /// 题目解析
    /// </summary>
    [MaxLength(2000)]
    public string? Analysis { get; set; }

    /// <summary>
    /// 难度：1-5
    /// </summary>
    public int Difficulty { get; set; } = 1;


    [JsonIgnore] public QuestionLibrary? QuestionLibrary { get; set; }
    [JsonIgnore] public ICollection<Answer> Answers { get; set; } = [];
}

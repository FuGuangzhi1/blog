namespace Blog.Fu.Entities.DomainModels.Examinations;

/// <summary>
/// 题库
/// </summary>
[Table("QuestionLibrary")]
public class QuestionLibrary : BaseModel
{
    /// <summary>
    /// 题库名字
    /// </summary>
    [Required(ErrorMessage = "题库必填")]
    [MaxLength(300)]
    public string QuestionLibraryName { get; set; } = default!;

    [JsonIgnore] public ICollection<ExamQuestion> Questions { get; set; } = [];
}

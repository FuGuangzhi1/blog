namespace Blog.Fu.Entities.DtoModels.Study;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题模块 DTO：题库/题目管理、刷题作答、错题本与学习统计。
/// <summary>
/// 题库列表项
/// </summary>
public sealed class StudyLibraryDto
{
    public Guid ID { get; set; }
    public string? Name { get; set; }
    public int QuestionCount { get; set; }
    public int PracticedCount { get; set; }
    public int MasteredCount { get; set; }
    public int WrongCount { get; set; }
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 题库保存入参
/// </summary>
public sealed class StudyLibrarySaveDto
{
    public Guid? ID { get; set; }
    public string? Name { get; set; }
}

/// <summary>
/// 题目选项/参考答案入参
/// </summary>
public sealed class StudyAnswerInputDto
{
    public Guid? ID { get; set; }
    public string? Content { get; set; }
    public bool IsCorrect { get; set; }
}

/// <summary>
/// 题目保存入参
/// </summary>
public sealed class StudyQuestionSaveDto
{
    public Guid? ID { get; set; }
    public Guid LibraryID { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int Difficulty { get; set; } = 1;
    public string? Analysis { get; set; }
    public List<StudyAnswerInputDto>? Answers { get; set; }
}

/// <summary>
/// 题目选项/参考答案项
/// </summary>
public sealed class StudyAnswerDto
{
    public Guid ID { get; set; }
    public string? Content { get; set; }
    public bool IsCorrect { get; set; }
}

/// <summary>
/// 后台题目详情（含答案标记）
/// </summary>
public sealed class StudyQuestionDto
{
    public Guid ID { get; set; }
    public Guid LibraryID { get; set; }
    public string? LibraryName { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int Difficulty { get; set; }
    public string? Analysis { get; set; }
    public List<StudyAnswerDto> Answers { get; set; } = [];
    public DateTime CreateTime { get; set; }
}

/// <summary>
/// 刷题选项（不暴露正确性）
/// </summary>
public sealed class StudyOptionDto
{
    public Guid ID { get; set; }
    public string? Content { get; set; }
}

/// <summary>
/// 刷题时的题目信息（不含答案与解析）
/// </summary>
public sealed class StudyPracticeQuestionDto
{
    public Guid ID { get; set; }
    public Guid LibraryID { get; set; }
    public string? LibraryName { get; set; }
    public string? Name { get; set; }
    public string? Type { get; set; }
    public int Difficulty { get; set; }
    public List<StudyOptionDto> Options { get; set; } = [];
    public StudyRecordBriefDto? Record { get; set; }
}

/// <summary>
/// 作答入参
/// </summary>
public sealed class StudyAnswerSubmitDto
{
    public Guid QuestionID { get; set; }
    public List<Guid>? SelectedAnswerIDs { get; set; }
    public string? AnswerText { get; set; }
    /// <summary>
    /// 简答题自评：true 答对、false 答错；为空时返回参考答案让用户自评
    /// </summary>
    public bool? SelfCorrect { get; set; }
    /// <summary>
    /// 练习模式：random / wrong / review
    /// </summary>
    public string? Mode { get; set; }
}

/// <summary>
/// 作答结果
/// </summary>
public sealed class StudyAnswerResultDto
{
    public Guid QuestionID { get; set; }
    public bool? Correct { get; set; }
    public bool RequiresSelfCheck { get; set; }
    public string? ReferenceAnswer { get; set; }
    public List<Guid> CorrectAnswerIDs { get; set; } = [];
    public string? Analysis { get; set; }
    public int MasteryLevel { get; set; }
    public bool IsMastered { get; set; }
    public DateTime? NextReviewTime { get; set; }
    public StudyRecordBriefDto? Record { get; set; }
}

/// <summary>
/// 用户对某题的记录摘要
/// </summary>
public sealed class StudyRecordBriefDto
{
    public int AttemptCount { get; set; }
    public int CorrectCount { get; set; }
    public bool? LastCorrect { get; set; }
    public int MasteryLevel { get; set; }
    public bool IsMastered { get; set; }
    public DateTime? LastAnswerTime { get; set; }
    public DateTime? NextReviewTime { get; set; }
}

/// <summary>
/// 错题本条目
/// </summary>
public sealed class StudyWrongBookItemDto
{
    public StudyQuestionDto Question { get; set; } = new();
    public StudyRecordBriefDto Record { get; set; } = new();
}

/// <summary>
/// 每日练习统计
/// </summary>
public sealed class StudyDailyTrendDto
{
    public string Date { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Correct { get; set; }
}

/// <summary>
/// 学习统计
/// </summary>
public sealed class StudyStatsDto
{
    public int TotalQuestions { get; set; }
    public int PracticedQuestions { get; set; }
    public int MasteredQuestions { get; set; }
    public int WrongQuestions { get; set; }
    public int DueReviewQuestions { get; set; }
    public int TotalAttempts { get; set; }
    public int TotalCorrect { get; set; }
    public double Accuracy { get; set; }
    public int TodayPracticed { get; set; }
    public int StreakDays { get; set; }
    public List<StudyDailyTrendDto> Trend { get; set; } = [];
}

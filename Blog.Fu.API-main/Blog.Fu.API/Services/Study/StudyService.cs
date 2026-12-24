using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.Entities.DtoModels.Study;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services.Study;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题服务。题库/题目管理、随机/错题/到期复习练习、作答记录与掌握度曲线、学习统计。
/// <summary>
/// 面试刷题服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="httpContextAccessor"></param>
public sealed class StudyService(BlogDBContext dBContext, IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private HttpContext HttpContext { get; } = httpContextAccessor.HttpContext ?? new DefaultHttpContext();

    private Guid GetCurrentUserID() => HttpContext.GetUserId();

    /// <summary>
    /// 题库列表（含当前用户的刷题进度）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetLibraryListAsync()
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        List<QuestionLibrary> libraries = await dBContext.QuestionLibrarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreateTime)
            .ToListAsync();
        List<ExamQuestion> questions = await dBContext.ExamQuestions
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new ExamQuestion { ID = x.ID, QuestionLibraryID = x.QuestionLibraryID })
            .ToListAsync();
        Dictionary<Guid, Guid> questionLibraryMap = questions.ToDictionary(x => x.ID, x => x.QuestionLibraryID);
        List<StudyRecord> records = await dBContext.StudyRecords
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsDeleted)
            .ToListAsync();

        Dictionary<Guid, int> questionCounts = questions
            .GroupBy(x => x.QuestionLibraryID)
            .ToDictionary(g => g.Key, g => g.Count());
        List<StudyRecord> validRecords = records
            .Where(x => questionLibraryMap.ContainsKey(x.QuestionID))
            .ToList();

        List<StudyLibraryDto> items = libraries.Select(library =>
        {
            List<StudyRecord> libraryRecords = validRecords
                .Where(x => questionLibraryMap[x.QuestionID] == library.ID)
                .ToList();
            return new StudyLibraryDto
            {
                ID = library.ID,
                Name = library.QuestionLibraryName,
                QuestionCount = questionCounts.GetValueOrDefault(library.ID),
                PracticedCount = libraryRecords.Count(x => x.AttemptCount > 0),
                MasteredCount = libraryRecords.Count(x => x.IsMastered),
                WrongCount = libraryRecords.Count(x => !x.IsMastered && !x.LastCorrect),
                CreateTime = library.CreateTime
            };
        }).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增/编辑题库
    /// </summary>
    /// <param name="dto">题库 ID（编辑时传）与名称</param>
    [Anonymity]
    public async Task<IActionResult> SaveLibraryAsync(StudyLibrarySaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        string? name = NormalizeText(dto.Name, 300);
        if (name is null)
        {
            return Error(message: "题库名称不能为空", state: 400);
        }

        QuestionLibrary library;
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            library = new QuestionLibrary
            {
                ID = GuidHelper.GetNewSqlGuid(),
                QuestionLibraryName = name
            };
            library.InitDomainEntity();
            _ = await dBContext.QuestionLibrarys.AddAsync(library);
        }
        else
        {
            QuestionLibrary? existing = await dBContext.QuestionLibrarys
                .AsTracking()
                .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
            if (existing is null)
            {
                return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
            }
            existing.QuestionLibraryName = name;
            existing.UpdateTime = DateTime.Now;
            library = existing;
        }

        _ = await dBContext.SaveChangesAsync();
        return Success(message: "保存成功", data: new { id = library.ID });
    }

    /// <summary>
    /// 删除题库（软删除题库及其题目和答案）
    /// </summary>
    /// <param name="id">题库 ID</param>
    [Anonymity]
    public async Task<IActionResult> RemoveLibraryAsync(Guid id)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        QuestionLibrary? library = await dBContext.QuestionLibrarys
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (library is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        DateTime now = DateTime.Now;
        library.IsDeleted = true;
        library.UpdateTime = now;
        List<ExamQuestion> questions = await dBContext.ExamQuestions
            .AsTracking()
            .Where(x => x.QuestionLibraryID == id && !x.IsDeleted)
            .ToListAsync();
        List<Guid> questionIds = questions.Select(x => x.ID).ToList();
        foreach (ExamQuestion question in questions)
        {
            question.IsDeleted = true;
            question.UpdateTime = now;
        }
        if (questionIds.Count > 0)
        {
            List<Answer> answers = await dBContext.Answers
                .AsTracking()
                .Where(x => questionIds.Contains(x.ExamQuestionID) && !x.IsDeleted)
                .ToListAsync();
            foreach (Answer answer in answers)
            {
                answer.IsDeleted = true;
                answer.UpdateTime = now;
            }
        }
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 题目列表（后台管理，含答案标记）
    /// </summary>
    /// <param name="libraryId">题库 ID，可选</param>
    /// <param name="keyword">题目关键字，可选</param>
    /// <param name="difficulty">难度 1-5，可选</param>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    [Anonymity]
    public async Task<IActionResult> GetQuestionListAsync(Guid? libraryId = null, string? keyword = null,
        int? difficulty = null, int page = 1, int size = 100)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 200);

        IQueryable<ExamQuestion> query = dBContext.ExamQuestions.AsNoTracking().Where(x => !x.IsDeleted);
        if (libraryId.HasValue && libraryId != Guid.Empty)
        {
            query = query.Where(x => x.QuestionLibraryID == libraryId.Value);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.ExamQuestionName.Contains(key));
        }
        if (difficulty.HasValue)
        {
            query = query.Where(x => x.Difficulty == difficulty.Value);
        }

        int total = await query.CountAsync();
        List<ExamQuestion> questions = await query
            .OrderBy(x => x.QuestionLibraryID)
            .ThenBy(x => x.Difficulty)
            .ThenByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();
        Guid[] questionIds = questions.Select(x => x.ID).ToArray();
        List<Answer> answers = questionIds.Length == 0
            ? []
            : await dBContext.Answers
                .AsNoTracking()
                .Where(x => questionIds.Contains(x.ExamQuestionID) && !x.IsDeleted)
                .OrderBy(x => x.Sort)
                .ThenBy(x => x.CreateTime)
                .ToListAsync();
        ILookup<Guid, Answer> answerMap = answers.ToLookup(x => x.ExamQuestionID);
        Dictionary<Guid, string> libraryNames = await LoadLibraryNamesAsync();
        List<StudyQuestionDto> items = questions.Select(question => ToQuestionDto(
            question,
            libraryNames.GetValueOrDefault(question.QuestionLibraryID),
            answerMap[question.ID])).ToList();
        return Success(data: new { total, items }, total: total);
    }

    /// <summary>
    /// 新增/编辑题目及选项
    /// </summary>
    /// <param name="dto">题目信息与选项/参考答案</param>
    [Anonymity]
    public async Task<IActionResult> SaveQuestionAsync(StudyQuestionSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (dto.LibraryID == Guid.Empty)
        {
            return Error(message: "请选择题库", state: 400);
        }
        bool libraryExists = await dBContext.QuestionLibrarys
            .AnyAsync(x => x.ID == dto.LibraryID && !x.IsDeleted);
        if (!libraryExists)
        {
            return Error(message: "题库不存在或已删除", state: 404);
        }
        string? name = NormalizeText(dto.Name, 1000);
        if (name is null)
        {
            return Error(message: "题目内容不能为空", state: 400);
        }
        string type = NormalizeQuestionType(dto.Type);
        List<StudyAnswerInputDto> inputs = (dto.Answers ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x.Content))
            .Select(x => new StudyAnswerInputDto
            {
                ID = x.ID,
                Content = NormalizeText(x.Content, 1000),
                IsCorrect = x.IsCorrect
            })
            .Where(x => x.Content is not null)
            .ToList();
        if (type == "short")
        {
            if (inputs.Count == 0)
            {
                return Error(message: "简答题必须填写参考答案", state: 400);
            }
        }
        else
        {
            if (inputs.Count < 2)
            {
                return Error(message: "选择题至少需要两个选项", state: 400);
            }
            int correctCount = inputs.Count(x => x.IsCorrect);
            if (correctCount == 0)
            {
                return Error(message: "请至少设置一个正确选项", state: 400);
            }
            if (type == "single" && correctCount != 1)
            {
                return Error(message: "单选题必须且只能有一个正确选项", state: 400);
            }
        }

        ExamQuestion question;
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            question = new ExamQuestion
            {
                ID = GuidHelper.GetNewSqlGuid(),
                QuestionLibraryID = dto.LibraryID,
                ExamQuestionName = name,
                ExamQuestionType = type,
                Difficulty = Math.Clamp(dto.Difficulty, 1, 5),
                Analysis = NormalizeText(dto.Analysis, 2000)
            };
            question.InitDomainEntity();
            _ = await dBContext.ExamQuestions.AddAsync(question);
            // 先保存题目拿到最终 ID，再写答案，避免新增拦截器重设主键导致外键失配。
            _ = await dBContext.SaveChangesAsync();
            await ReplaceAnswersAsync(question.ID, inputs);
        }
        else
        {
            ExamQuestion? existing = await dBContext.ExamQuestions
                .AsTracking()
                .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
            if (existing is null)
            {
                return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
            }
            existing.QuestionLibraryID = dto.LibraryID;
            existing.ExamQuestionName = name;
            existing.ExamQuestionType = type;
            existing.Difficulty = Math.Clamp(dto.Difficulty, 1, 5);
            existing.Analysis = NormalizeText(dto.Analysis, 2000);
            existing.UpdateTime = DateTime.Now;
            _ = await dBContext.SaveChangesAsync();
            await ReplaceAnswersAsync(existing.ID, inputs);
            question = existing;
        }

        return Success(message: "保存成功", data: new { id = question.ID });
    }

    /// <summary>
    /// 删除题目（软删除题目及选项）
    /// </summary>
    /// <param name="id">题目 ID</param>
    [Anonymity]
    public async Task<IActionResult> RemoveQuestionAsync(Guid id)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        ExamQuestion? question = await dBContext.ExamQuestions
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (question is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        DateTime now = DateTime.Now;
        question.IsDeleted = true;
        question.UpdateTime = now;
        List<Answer> answers = await dBContext.Answers
            .AsTracking()
            .Where(x => x.ExamQuestionID == id && !x.IsDeleted)
            .ToListAsync();
        foreach (Answer answer in answers)
        {
            answer.IsDeleted = true;
            answer.UpdateTime = now;
        }
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    /// <summary>
    /// 获取一组练习题目（随机 / 错题本 / 到期复习）
    /// </summary>
    /// <param name="libraryId">题库 ID，可选（不传表示全部题库）</param>
    /// <param name="mode">模式：random / wrong / review</param>
    /// <param name="size">题目数量</param>
    [Anonymity]
    public async Task<IActionResult> GetPracticeQuestionsAsync(Guid? libraryId = null,
        string? mode = "random", int size = 10)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        string normalizedMode = string.IsNullOrWhiteSpace(mode) ? "random" : mode.Trim().ToLowerInvariant();
        if (normalizedMode is not ("random" or "wrong" or "review"))
        {
            return Error(message: "不支持的练习模式", state: 400);
        }
        size = Math.Clamp(size, 1, 50);

        IQueryable<ExamQuestion> query = dBContext.ExamQuestions.AsNoTracking().Where(x => !x.IsDeleted);
        if (libraryId.HasValue && libraryId != Guid.Empty)
        {
            query = query.Where(x => x.QuestionLibraryID == libraryId.Value);
        }
        List<ExamQuestion> questions = await query.ToListAsync();
        if (questions.Count == 0)
        {
            return Success(data: new { items = new List<StudyPracticeQuestionDto>(), total = 0 }, total: 0);
        }

        Guid[] questionIds = questions.Select(x => x.ID).ToArray();
        List<Answer> answers = await dBContext.Answers
            .AsNoTracking()
            .Where(x => questionIds.Contains(x.ExamQuestionID) && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.CreateTime)
            .ToListAsync();
        ILookup<Guid, Answer> answerMap = answers.ToLookup(x => x.ExamQuestionID);
        List<StudyRecord> records = await dBContext.StudyRecords
            .AsNoTracking()
            .Where(x => x.UserID == userId && questionIds.Contains(x.QuestionID) && !x.IsDeleted)
            .ToListAsync();
        Dictionary<Guid, StudyRecord> recordMap = records.ToDictionary(x => x.QuestionID);
        Dictionary<Guid, string> libraryNames = await LoadLibraryNamesAsync();
        DateTime now = DateTime.Now;

        List<ExamQuestion> candidates;
        if (normalizedMode == "wrong")
        {
            candidates = questions
                .Where(x => recordMap.TryGetValue(x.ID, out StudyRecord? record)
                    && !record.IsMastered && !record.LastCorrect)
                .OrderBy(x => recordMap[x.ID].LastAnswerTime)
                .ToList();
        }
        else if (normalizedMode == "review")
        {
            candidates = questions
                .Where(x => recordMap.TryGetValue(x.ID, out StudyRecord? record)
                    && !record.IsMastered && record.NextReviewTime != null && record.NextReviewTime <= now)
                .OrderBy(x => recordMap[x.ID].NextReviewTime)
                .ToList();
        }
        else
        {
            // 随机模式优先安排未掌握题目，再随机打乱。
            candidates = questions.OrderBy(_ => Random.Shared.Next()).ToList();
            candidates = candidates
                .OrderBy(x => recordMap.TryGetValue(x.ID, out StudyRecord? record) && record.IsMastered ? 1 : 0)
                .ToList();
        }

        List<StudyPracticeQuestionDto> items = candidates.Take(size).Select(question => new StudyPracticeQuestionDto
        {
            ID = question.ID,
            LibraryID = question.QuestionLibraryID,
            LibraryName = libraryNames.GetValueOrDefault(question.QuestionLibraryID),
            Name = question.ExamQuestionName,
            Type = NormalizeQuestionType(question.ExamQuestionType),
            Difficulty = question.Difficulty,
            Options = answerMap[question.ID].Select(answer => new StudyOptionDto
            {
                ID = answer.ID,
                Content = answer.AnswerDetails
            }).ToList(),
            Record = recordMap.TryGetValue(question.ID, out StudyRecord? record) ? ToRecordBrief(record) : null
        }).ToList();
        return Success(data: new { items, total = items.Count }, total: items.Count);
    }

    /// <summary>
    /// 提交作答并更新掌握度/错题记录
    /// </summary>
    /// <param name="dto">题目 ID、所选选项或简答题自评</param>
    [Anonymity]
    public async Task<IActionResult> SubmitAnswerAsync(StudyAnswerSubmitDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (dto.QuestionID == Guid.Empty)
        {
            return Error(message: "题目 ID 不能为空", state: 400);
        }

        ExamQuestion? question = await dBContext.ExamQuestions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.QuestionID && !x.IsDeleted);
        if (question is null)
        {
            return Error(message: "题目不存在或已删除", state: 404);
        }
        List<Answer> answers = await dBContext.Answers
            .AsNoTracking()
            .Where(x => x.ExamQuestionID == question.ID && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.CreateTime)
            .ToListAsync();
        string type = NormalizeQuestionType(question.ExamQuestionType);
        List<Guid> correctAnswerIds = answers.Where(x => x.IsOk).Select(x => x.ID).ToList();
        string? referenceAnswer = answers.FirstOrDefault(x => x.IsOk)?.AnswerDetails
            ?? answers.FirstOrDefault()?.AnswerDetails;

        bool correct;
        if (type == "short")
        {
            if (dto.SelfCorrect is null)
            {
                return Success(data: new StudyAnswerResultDto
                {
                    QuestionID = question.ID,
                    RequiresSelfCheck = true,
                    ReferenceAnswer = referenceAnswer,
                    CorrectAnswerIDs = correctAnswerIds,
                    Analysis = question.Analysis
                });
            }
            correct = dto.SelfCorrect.Value;
        }
        else
        {
            HashSet<Guid> selected = (dto.SelectedAnswerIDs ?? [])
                .Where(x => x != Guid.Empty)
                .ToHashSet();
            if (selected.Count == 0)
            {
                return Error(message: "请选择答案", state: 400);
            }
            HashSet<Guid> expected = correctAnswerIds.ToHashSet();
            correct = selected.SetEquals(expected);
        }

        DateTime now = DateTime.Now;
        StudyRecord? record = await dBContext.StudyRecords
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId && x.QuestionID == question.ID && !x.IsDeleted);
        if (record is null)
        {
            record = new StudyRecord
            {
                ID = GuidHelper.GetNewSqlGuid(),
                UserID = userId,
                QuestionID = question.ID
            };
            record.InitDomainEntity();
            _ = await dBContext.StudyRecords.AddAsync(record);
        }
        record.AttemptCount += 1;
        record.LastCorrect = correct;
        record.LastAnswerTime = now;
        record.UpdateTime = now;
        if (correct)
        {
            record.CorrectCount += 1;
            record.MasteryLevel = Math.Min(3, record.MasteryLevel + 1);
            record.IsMastered = record.MasteryLevel >= 3;
            int intervalDays = record.MasteryLevel switch
            {
                1 => 1,
                2 => 3,
                _ => 7
            };
            record.NextReviewTime = now.AddDays(intervalDays);
        }
        else
        {
            record.MasteryLevel = 0;
            record.IsMastered = false;
            record.NextReviewTime = now.AddDays(1);
        }

        StudyPracticeLog log = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            UserID = userId,
            QuestionID = question.ID,
            LibraryID = question.QuestionLibraryID,
            IsCorrect = correct,
            Mode = NormalizeMode(dto.Mode)
        };
        log.InitDomainEntity();
        _ = await dBContext.StudyPracticeLogs.AddAsync(log);
        _ = await dBContext.SaveChangesAsync();

        return Success(data: new StudyAnswerResultDto
        {
            QuestionID = question.ID,
            Correct = correct,
            RequiresSelfCheck = false,
            ReferenceAnswer = type == "short" ? referenceAnswer : null,
            CorrectAnswerIDs = correctAnswerIds,
            Analysis = question.Analysis,
            MasteryLevel = record.MasteryLevel,
            IsMastered = record.IsMastered,
            NextReviewTime = record.NextReviewTime,
            Record = ToRecordBrief(record)
        });
    }

    /// <summary>
    /// 错题本列表
    /// </summary>
    /// <param name="libraryId">题库 ID，可选</param>
    [Anonymity]
    public async Task<IActionResult> GetWrongBookAsync(Guid? libraryId = null)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }

        List<StudyRecord> records = await dBContext.StudyRecords
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsDeleted && !x.IsMastered && !x.LastCorrect)
            .OrderByDescending(x => x.LastAnswerTime)
            .ToListAsync();
        if (records.Count == 0)
        {
            return Success(data: new List<StudyWrongBookItemDto>(), total: 0);
        }

        Guid[] questionIds = records.Select(x => x.QuestionID).Distinct().ToArray();
        IQueryable<ExamQuestion> questionQuery = dBContext.ExamQuestions
            .AsNoTracking()
            .Where(x => questionIds.Contains(x.ID) && !x.IsDeleted);
        if (libraryId.HasValue && libraryId != Guid.Empty)
        {
            questionQuery = questionQuery.Where(x => x.QuestionLibraryID == libraryId.Value);
        }
        List<ExamQuestion> questions = await questionQuery.ToListAsync();
        Dictionary<Guid, ExamQuestion> questionMap = questions.ToDictionary(x => x.ID);
        Guid[] foundIds = questions.Select(x => x.ID).ToArray();
        List<Answer> answers = foundIds.Length == 0
            ? []
            : await dBContext.Answers
                .AsNoTracking()
                .Where(x => foundIds.Contains(x.ExamQuestionID) && !x.IsDeleted)
                .OrderBy(x => x.Sort)
                .ThenBy(x => x.CreateTime)
                .ToListAsync();
        ILookup<Guid, Answer> answerMap = answers.ToLookup(x => x.ExamQuestionID);
        Dictionary<Guid, string> libraryNames = await LoadLibraryNamesAsync();

        List<StudyWrongBookItemDto> items = [];
        foreach (StudyRecord record in records)
        {
            if (!questionMap.TryGetValue(record.QuestionID, out ExamQuestion? question))
            {
                continue;
            }
            items.Add(new StudyWrongBookItemDto
            {
                Question = ToQuestionDto(question, libraryNames.GetValueOrDefault(question.QuestionLibraryID), answerMap[question.ID]),
                Record = ToRecordBrief(record)!
            });
        }
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 学习统计（正确率、掌握数、错题数、到期复习数、今日练习与连续天数、趋势）
    /// </summary>
    /// <param name="days">趋势天数</param>
    [Anonymity]
    public async Task<IActionResult> GetStatsAsync(int days = 14)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        days = Math.Clamp(days, 7, 90);

        List<Guid> existingIds = await dBContext.ExamQuestions
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => x.ID)
            .ToListAsync();
        HashSet<Guid> existingSet = existingIds.ToHashSet();
        List<StudyRecord> records = (await dBContext.StudyRecords
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsDeleted)
            .ToListAsync())
            .Where(x => existingSet.Contains(x.QuestionID))
            .ToList();
        DateTime now = DateTime.Now;
        int totalAttempts = records.Sum(x => x.AttemptCount);
        int totalCorrect = records.Sum(x => x.CorrectCount);

        List<StudyPracticeLog> logs = await dBContext.StudyPracticeLogs
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsDeleted)
            .ToListAsync();
        DateTime today = DateTime.Today;
        HashSet<DateTime> practiceDays = logs.Select(x => x.CreateTime.Date).ToHashSet();
        DateTime cursor = practiceDays.Contains(today) ? today : today.AddDays(-1);
        int streakDays = 0;
        while (practiceDays.Contains(cursor))
        {
            streakDays++;
            cursor = cursor.AddDays(-1);
        }

        List<StudyDailyTrendDto> trend = [];
        for (int i = days - 1; i >= 0; i--)
        {
            DateTime day = today.AddDays(-i);
            List<StudyPracticeLog> dayLogs = logs.Where(x => x.CreateTime.Date == day).ToList();
            trend.Add(new StudyDailyTrendDto
            {
                Date = day.ToString("yyyy-MM-dd"),
                Count = dayLogs.Count,
                Correct = dayLogs.Count(x => x.IsCorrect)
            });
        }

        return Success(data: new StudyStatsDto
        {
            TotalQuestions = existingIds.Count,
            PracticedQuestions = records.Count(x => x.AttemptCount > 0),
            MasteredQuestions = records.Count(x => x.IsMastered),
            WrongQuestions = records.Count(x => !x.IsMastered && !x.LastCorrect),
            DueReviewQuestions = records.Count(x => !x.IsMastered && x.NextReviewTime != null && x.NextReviewTime <= now),
            TotalAttempts = totalAttempts,
            TotalCorrect = totalCorrect,
            Accuracy = totalAttempts > 0 ? Math.Round(totalCorrect * 100.0 / totalAttempts, 1) : 0,
            TodayPracticed = logs.Count(x => x.CreateTime.Date == today),
            StreakDays = streakDays,
            Trend = trend
        });
    }

    private async Task ReplaceAnswersAsync(Guid questionId, List<StudyAnswerInputDto> inputs)
    {
        _ = await dBContext.Answers
            .IgnoreQueryFilters()
            .Where(x => x.ExamQuestionID == questionId)
            .ExecuteDeleteAsync();
        List<Answer> answers = [];
        for (int i = 0; i < inputs.Count; i++)
        {
            StudyAnswerInputDto input = inputs[i];
            Answer answer = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                ExamQuestionID = questionId,
                AnswerDetails = input.Content ?? string.Empty,
                IsOk = input.IsCorrect,
                Sort = i
            };
            answer.InitDomainEntity();
            answers.Add(answer);
        }
        if (answers.Count > 0)
        {
            await dBContext.Answers.AddRangeAsync(answers);
            _ = await dBContext.SaveChangesAsync();
        }
    }

    private async Task<Dictionary<Guid, string>> LoadLibraryNamesAsync()
    {
        List<QuestionLibrary> libraries = await dBContext.QuestionLibrarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .Select(x => new QuestionLibrary
            {
                ID = x.ID,
                QuestionLibraryName = x.QuestionLibraryName
            })
            .ToListAsync();
        return libraries.ToDictionary(x => x.ID, x => x.QuestionLibraryName);
    }

    private static StudyQuestionDto ToQuestionDto(ExamQuestion question, string? libraryName, IEnumerable<Answer> answers)
    {
        return new StudyQuestionDto
        {
            ID = question.ID,
            LibraryID = question.QuestionLibraryID,
            LibraryName = libraryName,
            Name = question.ExamQuestionName,
            Type = NormalizeQuestionType(question.ExamQuestionType),
            Difficulty = question.Difficulty,
            Analysis = question.Analysis,
            Answers = answers.Select(answer => new StudyAnswerDto
            {
                ID = answer.ID,
                Content = answer.AnswerDetails,
                IsCorrect = answer.IsOk
            }).ToList(),
            CreateTime = question.CreateTime
        };
    }

    private static StudyRecordBriefDto? ToRecordBrief(StudyRecord? record)
    {
        if (record is null)
        {
            return null;
        }
        return new StudyRecordBriefDto
        {
            AttemptCount = record.AttemptCount,
            CorrectCount = record.CorrectCount,
            LastCorrect = record.LastCorrect,
            MasteryLevel = record.MasteryLevel,
            IsMastered = record.IsMastered,
            LastAnswerTime = record.LastAnswerTime,
            NextReviewTime = record.NextReviewTime
        };
    }

    private static string NormalizeQuestionType(string? type)
    {
        string value = (type ?? "single").Trim().ToLowerInvariant();
        return value switch
        {
            "multiple" or "multi" or "多选" => "multiple",
            "short" or "open" or "essay" or "简答" or "问答" => "short",
            _ => "single"
        };
    }

    private static string NormalizeMode(string? mode)
    {
        string value = (mode ?? "random").Trim().ToLowerInvariant();
        return value is "wrong" or "review" ? value : "random";
    }

    private static string? NormalizeText(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string text = value.Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }
}

using System.Text.Json;

using Blog.Fu.API.Services.AI;
using Blog.Fu.API.Services.Infrastructure;
using Blog.Fu.API.Services.Life;
using Blog.Fu.API.Services.Study;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.Entities.DomainModels.Life;
using Blog.Fu.Entities.DtoModels.Ai;
using Blog.Fu.Entities.DtoModels.Life;
using Blog.Fu.Entities.DtoModels.Study;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：面试刷题、生活助手与系统状态模块单测。
[TestClass]
public sealed class StudyLifeStatusTests
{
    private ServiceTestDb _db = null!;

    [TestInitialize]
    public void Setup()
    {
        _db = new ServiceTestDb();
    }

    [TestCleanup]
    public void Cleanup()
    {
        _db.Dispose();
    }

    private LifeService CreateLifeService(Guid? userId = null)
    {
        return new LifeService(_db.Context, ServiceTestDb.CreateAccessor(userId));
    }

    private StudyService CreateStudyService(Guid? userId = null)
    {
        return new StudyService(_db.Context, ServiceTestDb.CreateAccessor(userId));
    }

    [TestMethod]
    public async Task LifeService_TodoCrud_Filter_Toggle_AndIsolation()
    {
        User user = _db.AddUser("生活用户");
        User other = _db.AddUser("其他用户");
        Assert.AreEqual(401, ActionResultReader.StatusCode(await CreateLifeService().GetTodoListAsync()));

        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).AddTodoAsync(new TodoSaveDto
        {
            Title = "  "
        })));

        IActionResult addResult = await CreateLifeService(user.ID).AddTodoAsync(new TodoSaveDto
        {
            Title = "  写周报  ",
            Note = "整理本周进展",
            Priority = 99,
            DueDate = new DateTime(2026, 12, 24, 15, 30, 0)
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(addResult));
        Guid todoId = ActionResultReader.Body(addResult).GetProperty("Data").GetProperty("id").GetGuid();
        TodoItem saved = _db.Context.TodoItems.AsNoTracking().Single(x => x.ID == todoId);
        Assert.AreEqual("写周报", saved.Title);
        Assert.AreEqual(2, saved.Priority);
        Assert.AreEqual(new DateTime(2026, 12, 24), saved.DueDate);

        IActionResult byDate = await CreateLifeService(user.ID).GetTodoListAsync(date: "2026-12-24");
        JsonElement dateItems = ActionResultReader.Body(byDate).GetProperty("Data");
        Assert.AreEqual(1, dateItems.GetArrayLength());
        Assert.AreEqual(TodoItemCount(dateItems), 1);

        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).GetTodoListAsync(date: "bad-date")));
        Assert.AreEqual(0, ActionResultReader.Body(await CreateLifeService(user.ID).GetTodoListAsync(date: "2026-12-25")).GetProperty("Data").GetArrayLength());

        IActionResult editResult = await CreateLifeService(user.ID).EditTodoAsync(new TodoSaveDto
        {
            ID = todoId,
            Title = "更新标题",
            Note = "新备注",
            Priority = 0,
            DueDate = null
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editResult));
        Assert.AreEqual("更新标题", _db.Context.TodoItems.AsNoTracking().Single(x => x.ID == todoId).Title);
        Assert.IsNull(_db.Context.TodoItems.AsNoTracking().Single(x => x.ID == todoId).DueDate);

        IActionResult toggleResult = await CreateLifeService(user.ID).ToggleTodoAsync(todoId);
        Assert.IsTrue(ActionResultReader.Body(toggleResult).GetProperty("Data").GetProperty("isCompleted").GetBoolean());
        Assert.IsNotNull(_db.Context.TodoItems.AsNoTracking().Single(x => x.ID == todoId).CompletedTime);
        IActionResult toggleBack = await CreateLifeService(user.ID).ToggleTodoAsync(todoId);
        Assert.IsFalse(ActionResultReader.Body(toggleBack).GetProperty("Data").GetProperty("isCompleted").GetBoolean());
        Assert.IsNull(_db.Context.TodoItems.AsNoTracking().Single(x => x.ID == todoId).CompletedTime);

        // 另一用户无法操作他人的待办
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(other.ID).ToggleTodoAsync(todoId)));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(other.ID).EditTodoAsync(new TodoSaveDto
        {
            ID = todoId,
            Title = "越权修改"
        })));

        Assert.AreEqual(200, ActionResultReader.StatusCode(await CreateLifeService(user.ID).RemoveTodoAsync(todoId)));
        Assert.IsTrue(_db.Context.TodoItems.IgnoreQueryFilters().Single(x => x.ID == todoId).IsDeleted);
        Assert.AreEqual(0, ActionResultReader.Body(await CreateLifeService(user.ID).GetTodoListAsync()).GetProperty("Data").GetArrayLength());

        // 编辑不存在/无 ID 的校验
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).EditTodoAsync(new TodoSaveDto { Title = "无 ID" })));
    }

    private static int TodoItemCount(JsonElement items)
    {
        return items.EnumerateArray().Count(x => x.GetProperty("Title").GetString() == "写周报");
    }

    [TestMethod]
    public async Task LifeService_HabitCheckin_Streak_AndRemove()
    {
        User user = _db.AddUser("习惯用户");
        Assert.AreEqual(401, ActionResultReader.StatusCode(await CreateLifeService().GetHabitListAsync()));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).SaveHabitAsync(new HabitSaveDto { Name = "" })));

        IActionResult addResult = await CreateLifeService(user.ID).SaveHabitAsync(new HabitSaveDto
        {
            Name = "早起",
            Color = "#2563eb",
            Sort = 1
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(addResult));
        Guid habitId = ActionResultReader.Body(addResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult initialList = await CreateLifeService(user.ID).GetHabitListAsync();
        JsonElement habit = ActionResultReader.Body(initialList).GetProperty("Data")[0];
        Assert.IsFalse(habit.GetProperty("TodayChecked").GetBoolean());
        Assert.AreEqual(0, habit.GetProperty("CurrentStreak").GetInt32());
        Assert.AreEqual(7, habit.GetProperty("Last7Days").GetArrayLength());

        IActionResult todayToggle = await CreateLifeService(user.ID).ToggleHabitCheckinAsync(habitId);
        JsonElement todayData = ActionResultReader.Body(todayToggle).GetProperty("Data");
        Assert.IsTrue(todayData.GetProperty("Checked").GetBoolean());
        Assert.AreEqual(1, todayData.GetProperty("CurrentStreak").GetInt32());
        Assert.IsTrue(todayData.GetProperty("Last7Days")[6].GetBoolean());

        // 补卡昨天后连续 2 天
        string yesterday = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
        IActionResult yesterdayToggle = await CreateLifeService(user.ID).ToggleHabitCheckinAsync(habitId, yesterday);
        Assert.AreEqual(2, ActionResultReader.Body(yesterdayToggle).GetProperty("Data").GetProperty("CurrentStreak").GetInt32());

        // 未来日期禁止打卡
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).ToggleHabitCheckinAsync(
            habitId, DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"))));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateLifeService(user.ID).ToggleHabitCheckinAsync(habitId, "bad")));
        Assert.AreEqual(404, ActionResultReader.StatusCode(await CreateLifeService(user.ID).ToggleHabitCheckinAsync(Guid.NewGuid())));

        // 取消今日打卡后连续天数回落到 1（昨天）
        IActionResult cancelToday = await CreateLifeService(user.ID).ToggleHabitCheckinAsync(habitId);
        Assert.IsFalse(ActionResultReader.Body(cancelToday).GetProperty("Data").GetProperty("Checked").GetBoolean());
        Assert.AreEqual(1, ActionResultReader.Body(cancelToday).GetProperty("Data").GetProperty("CurrentStreak").GetInt32());

        IActionResult editHabit = await CreateLifeService(user.ID).SaveHabitAsync(new HabitSaveDto
        {
            ID = habitId,
            Name = "早睡",
            Color = "#10b981",
            Sort = 2
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editHabit));
        Assert.AreEqual("早睡", _db.Context.Habits.AsNoTracking().Single(x => x.ID == habitId).Name);

        Assert.AreEqual(200, ActionResultReader.StatusCode(await CreateLifeService(user.ID).RemoveHabitAsync(habitId)));
        Assert.IsTrue(_db.Context.Habits.IgnoreQueryFilters().Single(x => x.ID == habitId).IsDeleted);
        Assert.AreEqual(0, await _db.Context.HabitCheckins.IgnoreQueryFilters().CountAsync(x => x.HabitID == habitId));
        Assert.AreEqual(0, ActionResultReader.Body(await CreateLifeService(user.ID).GetHabitListAsync()).GetProperty("Data").GetArrayLength());
    }

    [TestMethod]
    public async Task StudyService_LibraryAndQuestionCrud()
    {
        User user = _db.AddUser("学习用户");
        Assert.AreEqual(401, ActionResultReader.StatusCode(await CreateStudyService().GetLibraryListAsync()));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveLibraryAsync(new StudyLibrarySaveDto { Name = " " })));

        IActionResult libraryResult = await CreateStudyService(user.ID).SaveLibraryAsync(new StudyLibrarySaveDto { Name = "后端面试题库" });
        Assert.AreEqual(200, ActionResultReader.StatusCode(libraryResult));
        Guid libraryId = ActionResultReader.Body(libraryResult).GetProperty("Data").GetProperty("id").GetGuid();

        Assert.AreEqual(200, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveLibraryAsync(new StudyLibrarySaveDto
        {
            ID = libraryId,
            Name = "高级后端面试题库"
        })));
        Assert.AreEqual("高级后端面试题库", _db.Context.QuestionLibrarys.AsNoTracking().Single(x => x.ID == libraryId).QuestionLibraryName);
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveLibraryAsync(new StudyLibrarySaveDto
        {
            ID = Guid.NewGuid(),
            Name = "不存在"
        })));

        // 题目校验
        Assert.AreEqual(404, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = Guid.NewGuid(),
            Name = "题",
            Type = "single"
        })));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "题",
            Type = "single",
            Answers = [new StudyAnswerInputDto { Content = "只有一个选项", IsCorrect = true }]
        })));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "单选题",
            Type = "single",
            Answers =
            [
                new StudyAnswerInputDto { Content = "A", IsCorrect = true },
                new StudyAnswerInputDto { Content = "B", IsCorrect = true }
            ]
        })));

        IActionResult singleResult = await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "Redis 持久化方式有哪些？",
            Type = "single",
            Difficulty = 3,
            Analysis = "RDB 与 AOF 是 Redis 两种持久化方式。",
            Answers =
            [
                new StudyAnswerInputDto { Content = "RDB 和 AOF", IsCorrect = true },
                new StudyAnswerInputDto { Content = "只有内存", IsCorrect = false }
            ]
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(singleResult));
        Guid singleId = ActionResultReader.Body(singleResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult multipleResult = await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "以下哪些属于 HTTP 幂等方法？",
            Type = "multiple",
            Difficulty = 2,
            Answers =
            [
                new StudyAnswerInputDto { Content = "GET", IsCorrect = true },
                new StudyAnswerInputDto { Content = "PUT", IsCorrect = true },
                new StudyAnswerInputDto { Content = "POST", IsCorrect = false }
            ]
        });
        Guid multipleId = ActionResultReader.Body(multipleResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult shortResult = await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "谈谈你对索引失效的理解",
            Type = "short",
            Answers = [new StudyAnswerInputDto { Content = "避免隐式类型转换、函数、前导模糊匹配等。", IsCorrect = true }]
        });
        Guid shortId = ActionResultReader.Body(shortResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult listResult = await CreateStudyService(user.ID).GetQuestionListAsync(libraryId: libraryId);
        JsonElement data = ActionResultReader.Body(listResult).GetProperty("Data");
        Assert.AreEqual(3, data.GetProperty("total").GetInt32());

        IActionResult filtered = await CreateStudyService(user.ID).GetQuestionListAsync(keyword: "Redis");
        Assert.AreEqual(1, ActionResultReader.Body(filtered).GetProperty("Data").GetProperty("total").GetInt32());
        IActionResult byDifficulty = await CreateStudyService(user.ID).GetQuestionListAsync(difficulty: 2);
        Assert.AreEqual(1, ActionResultReader.Body(byDifficulty).GetProperty("Data").GetProperty("total").GetInt32());

        // 编辑题目会替换选项
        IActionResult editResult = await CreateStudyService(user.ID).SaveQuestionAsync(new StudyQuestionSaveDto
        {
            ID = singleId,
            LibraryID = libraryId,
            Name = "Redis 持久化方式有哪些？(已更新)",
            Type = "single",
            Difficulty = 4,
            Answers =
            [
                new StudyAnswerInputDto { Content = "RDB / AOF / 混合持久化", IsCorrect = true },
                new StudyAnswerInputDto { Content = "只有 AOF", IsCorrect = false }
            ]
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editResult));
        ExamQuestion updated = _db.Context.ExamQuestions.AsNoTracking().Single(x => x.ID == singleId);
        Assert.AreEqual(4, updated.Difficulty);
        Assert.AreEqual(2, await _db.Context.Answers.CountAsync(x => x.ExamQuestionID == singleId));

        // 删除题目与题库
        Assert.AreEqual(200, ActionResultReader.StatusCode(await CreateStudyService(user.ID).RemoveQuestionAsync(multipleId)));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).RemoveQuestionAsync(multipleId)));
        Assert.AreEqual(200, ActionResultReader.StatusCode(await CreateStudyService(user.ID).RemoveLibraryAsync(libraryId)));
        Assert.AreEqual(0, ActionResultReader.Body(await CreateStudyService(user.ID).GetLibraryListAsync()).GetProperty("Data").GetArrayLength());
        Assert.AreEqual(0, ActionResultReader.Body(await CreateStudyService(user.ID).GetQuestionListAsync()).GetProperty("Data").GetProperty("total").GetInt32());
        Assert.AreEqual(400, ActionResultReader.StatusCode(await CreateStudyService(user.ID).RemoveLibraryAsync(libraryId)));
        _ = shortId;
    }

    [TestMethod]
    public async Task StudyService_Practice_Submit_Mastery_WrongBook_AndStats()
    {
        User user = _db.AddUser("刷题用户");
        StudyService service = CreateStudyService(user.ID);
        Guid libraryId = ActionResultReader.Body(await service.SaveLibraryAsync(new StudyLibrarySaveDto { Name = "题库" }))
            .GetProperty("Data").GetProperty("id").GetGuid();
        Guid questionId = await AddSingleQuestion(service, libraryId, "HTTP 状态码 404 表示什么？", "未找到", "服务端错误");

        IActionResult invalidMode = await service.GetPracticeQuestionsAsync(libraryId, "unknown", 5);
        Assert.AreEqual(400, ActionResultReader.StatusCode(invalidMode));

        IActionResult practice = await service.GetPracticeQuestionsAsync(libraryId, "random", 5);
        JsonElement items = ActionResultReader.Body(practice).GetProperty("Data").GetProperty("items");
        Assert.AreEqual(1, items.GetArrayLength());
        JsonElement options = items[0].GetProperty("Options");
        Assert.AreEqual(2, options.GetArrayLength());
        Assert.IsFalse(options[0].TryGetProperty("IsCorrect", out _));

        Guid wrongOption = FindOption(options, "服务端错误");
        Guid rightOption = FindOption(options, "未找到");

        // 未选择选项
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
        {
            QuestionID = questionId
        })));

        // 答错进入错题本
        IActionResult wrongSubmit = await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
        {
            QuestionID = questionId,
            SelectedAnswerIDs = [wrongOption],
            Mode = "random"
        });
        JsonElement wrongData = ActionResultReader.Body(wrongSubmit).GetProperty("Data");
        Assert.IsFalse(wrongData.GetProperty("Correct").GetBoolean());
        Assert.AreEqual(0, wrongData.GetProperty("MasteryLevel").GetInt32());
        Assert.AreEqual(1, wrongData.GetProperty("CorrectAnswerIDs").GetArrayLength());

        IActionResult wrongBook = await service.GetWrongBookAsync(libraryId);
        Assert.AreEqual(1, ActionResultReader.Body(wrongBook).GetProperty("Data").GetArrayLength());
        IActionResult wrongPractice = await service.GetPracticeQuestionsAsync(libraryId, "wrong", 5);
        Assert.AreEqual(1, ActionResultReader.Body(wrongPractice).GetProperty("Data").GetProperty("items").GetArrayLength());

        // 连续答对 3 次达到掌握状态
        for (int i = 1; i <= 3; i++)
        {
            IActionResult rightSubmit = await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
            {
                QuestionID = questionId,
                SelectedAnswerIDs = [rightOption],
                Mode = "wrong"
            });
            JsonElement rightData = ActionResultReader.Body(rightSubmit).GetProperty("Data");
            Assert.IsTrue(rightData.GetProperty("Correct").GetBoolean());
            Assert.AreEqual(i, rightData.GetProperty("MasteryLevel").GetInt32());
            if (i == 3)
            {
                Assert.IsTrue(rightData.GetProperty("IsMastered").GetBoolean());
            }
        }
        Assert.AreEqual(0, ActionResultReader.Body(await service.GetWrongBookAsync()).GetProperty("Data").GetArrayLength());

        // 到期复习：将下次复习时间改到过去
        StudyRecord record = _db.Context.StudyRecords.AsTracking().Single(x => x.UserID == user.ID && x.QuestionID == questionId);
        record.IsMastered = false;
        record.NextReviewTime = DateTime.Now.AddDays(-1);
        _ = _db.Context.SaveChanges();
        IActionResult review = await service.GetPracticeQuestionsAsync(libraryId, "review", 5);
        Assert.AreEqual(1, ActionResultReader.Body(review).GetProperty("Data").GetProperty("items").GetArrayLength());

        // 简答题：先返回参考答案，再自评
        IActionResult shortResult = await service.SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "谈谈缓存穿透",
            Type = "short",
            Answers = [new StudyAnswerInputDto { Content = "布隆过滤器 / 缓存空值", IsCorrect = true }]
        });
        Guid shortId = ActionResultReader.Body(shortResult).GetProperty("Data").GetProperty("id").GetGuid();
        IActionResult selfCheck = await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
        {
            QuestionID = shortId,
            AnswerText = "使用布隆过滤器"
        });
        JsonElement selfData = ActionResultReader.Body(selfCheck).GetProperty("Data");
        Assert.IsTrue(selfData.GetProperty("RequiresSelfCheck").GetBoolean());
        Assert.AreEqual("布隆过滤器 / 缓存空值", selfData.GetProperty("ReferenceAnswer").GetString());
        IActionResult selfRated = await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
        {
            QuestionID = shortId,
            SelfCorrect = true
        });
        Assert.IsTrue(ActionResultReader.Body(selfRated).GetProperty("Data").GetProperty("Correct").GetBoolean());

        // 多选题部分正确判定为错误
        IActionResult multiResult = await service.SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = "幂等方法有哪些",
            Type = "multiple",
            Answers =
            [
                new StudyAnswerInputDto { Content = "GET", IsCorrect = true },
                new StudyAnswerInputDto { Content = "PUT", IsCorrect = true },
                new StudyAnswerInputDto { Content = "POST", IsCorrect = false }
            ]
        });
        Guid multiId = ActionResultReader.Body(multiResult).GetProperty("Data").GetProperty("id").GetGuid();
        IActionResult multiList = await service.GetPracticeQuestionsAsync(libraryId, "random", 10);
        JsonElement multiOptions = ActionResultReader.Body(multiList).GetProperty("Data").GetProperty("items")
            .EnumerateArray().First(x => x.GetProperty("ID").GetGuid() == multiId).GetProperty("Options");
        Guid getOption = FindOption(multiOptions, "GET");
        IActionResult partial = await service.SubmitAnswerAsync(new StudyAnswerSubmitDto
        {
            QuestionID = multiId,
            SelectedAnswerIDs = [getOption]
        });
        Assert.IsFalse(ActionResultReader.Body(partial).GetProperty("Data").GetProperty("Correct").GetBoolean());

        // 统计
        IActionResult statsResult = await service.GetStatsAsync(7);
        JsonElement stats = ActionResultReader.Body(statsResult).GetProperty("Data");
        Assert.AreEqual(3, stats.GetProperty("TotalQuestions").GetInt32());
        Assert.IsTrue(stats.GetProperty("PracticedQuestions").GetInt32() >= 2);
        Assert.IsTrue(stats.GetProperty("TotalAttempts").GetInt32() >= 5);
        Assert.IsTrue(stats.GetProperty("Accuracy").GetDouble() > 0);
        Assert.IsTrue(stats.GetProperty("TodayPracticed").GetInt32() > 0);
        Assert.IsTrue(stats.GetProperty("StreakDays").GetInt32() >= 1);
        Assert.AreEqual(7, stats.GetProperty("Trend").GetArrayLength());

        // 题库列表进度
        IActionResult libraries = await service.GetLibraryListAsync();
        JsonElement lib = ActionResultReader.Body(libraries).GetProperty("Data")[0];
        Assert.AreEqual(3, lib.GetProperty("QuestionCount").GetInt32());
        Assert.IsTrue(lib.GetProperty("PracticedCount").GetInt32() >= 2);
    }

    private async Task<Guid> AddSingleQuestion(StudyService service, Guid libraryId, string name, string right, string wrong)
    {
        IActionResult result = await service.SaveQuestionAsync(new StudyQuestionSaveDto
        {
            LibraryID = libraryId,
            Name = name,
            Type = "single",
            Difficulty = 2,
            Analysis = "解析",
            Answers =
            [
                new StudyAnswerInputDto { Content = right, IsCorrect = true },
                new StudyAnswerInputDto { Content = wrong, IsCorrect = false }
            ]
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        return ActionResultReader.Body(result).GetProperty("Data").GetProperty("id").GetGuid();
    }

    private static Guid FindOption(JsonElement options, string content)
    {
        return options.EnumerateArray()
            .First(x => x.GetProperty("Content").GetString() == content)
            .GetProperty("ID")
            .GetGuid();
    }

    [TestMethod]
    public async Task SystemStatusService_ReturnsRuntimeAndConfiguredFlags()
    {
        Article article = _db.AddArticle(title: "统计文章");
        _ = _db.AddComment(article.ID);
        ScheduledPublisherState state = new();
        DateTime runTime = DateTime.Now.AddMinutes(-2);
        state.RecordRun(runTime, 3);
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Mailbox:Host"] = "smtp.example.com",
                ["Mailbox:SendAddress"] = "sender@example.com",
                ["Mailbox:Password"] = "configured"
            })
            .Build();
        SystemStatusService service = new(_db.Context, null, configuration, state);

        IActionResult result = await service.GetStatusAsync();

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.IsTrue(data.GetProperty("DbConnected").GetBoolean());
        Assert.IsTrue(data.GetProperty("DbLatencyMs").GetDouble() >= 0);
        Assert.IsTrue(data.GetProperty("ArticleCount").GetInt32() >= 1);
        Assert.IsTrue(data.GetProperty("CommentCount").GetInt32() >= 1);
        Assert.IsTrue(data.GetProperty("UserCount").GetInt32() >= 1);
        Assert.IsTrue(data.GetProperty("MailConfigured").GetBoolean());
        Assert.AreEqual("Unknown", data.GetProperty("Environment").GetString());
        Assert.AreEqual(runTime, data.GetProperty("ScheduledPublisherLastRun").GetDateTime());
        Assert.AreEqual(3, data.GetProperty("ScheduledPublisherLastCount").GetInt32());
        Assert.IsTrue(data.GetProperty("WorkingSetMb").GetDouble() > 0);
        Assert.IsFalse(string.IsNullOrWhiteSpace(data.GetProperty("DbProvider").GetString()));
    }

    [TestMethod]
    public async Task AiInterviewService_ValidatesRequests_AndMissingSetting()
    {
        AiInterviewService service = new(_db.Context, null!, null!);

        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.EvaluateAnswerAsync(new AiInterviewEvaluateRequestDto
        {
            Question = "",
            Answer = "回答"
        })));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.EvaluateAnswerAsync(new AiInterviewEvaluateRequestDto
        {
            Question = "问题",
            Answer = " "
        })));

        IActionResult noSetting = await service.GenerateQuestionAsync(new AiInterviewGenerateRequestDto
        {
            Role = "后端工程师",
            Topic = "Redis"
        });
        Assert.AreEqual(400, ActionResultReader.StatusCode(noSetting));
        Assert.IsTrue(ActionResultReader.Body(noSetting).GetProperty("Message").GetString()!.Contains("AI", StringComparison.Ordinal));
    }
}

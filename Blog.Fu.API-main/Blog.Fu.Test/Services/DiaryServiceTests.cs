using System.Text.Json;

using Blog.Fu.API.Services.API;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-07 10:40
// 新增内容：DiaryService 的 SQLite 单测，覆盖筛选、分页、归档、随机、增删改与恢复。
[TestClass]
public sealed class DiaryServiceTests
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

    private DiaryService CreateService()
    {
        return new DiaryService(_db.Context);
    }

    [TestMethod]
    public async Task GetDiaryList_FiltersByKeywordMoodAndWeather()
    {
        _ = _db.AddDiary(title: "晴天散步", content: "公园里的猫", mood: "开心", weather: "晴");
        _ = _db.AddDiary(title: "雨天读书", content: "读完了第一章", mood: "平静", weather: "雨");
        _ = _db.AddDiary(title: "普通一天", content: "工作", mood: "平静", weather: "阴");

        IActionResult keywordResult = await CreateService().GetDiaryListAsync(keyword: "公园");
        Assert.AreEqual(1, ActionResultReader.Body(keywordResult).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult moodResult = await CreateService().GetDiaryListAsync(mood: "平静");
        Assert.AreEqual(2, ActionResultReader.Body(moodResult).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult weatherResult = await CreateService().GetDiaryListAsync(weather: "雨");
        Assert.AreEqual(1, ActionResultReader.Body(weatherResult).GetProperty("Data").GetProperty("total").GetInt32());
    }

    [TestMethod]
    public async Task GetDiaryList_ClampsPageAndSize()
    {
        _ = _db.AddDiary(title: "一");
        _ = _db.AddDiary(title: "二");

        IActionResult result = await CreateService().GetDiaryListAsync(page: 0, size: 0);

        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, data.GetProperty("total").GetInt32());
        Assert.AreEqual(1, data.GetProperty("items").GetArrayLength());
    }

    [TestMethod]
    public async Task GetDiaryDetail_Missing_ReturnsNotFound()
    {
        IActionResult result = await CreateService().GetDiaryDetailAsync(Guid.NewGuid());

        Assert.AreEqual(404, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task GetDiaryArchive_GroupsByYearAndMonthDescending()
    {
        DateTime now = DateTime.Now;
        DateTime previousMonth = now.AddMonths(-1);
        _ = _db.AddDiary(title: "本月一", createTime: now);
        _ = _db.AddDiary(title: "本月二", createTime: now);
        _ = _db.AddDiary(title: "上月", createTime: previousMonth);

        IActionResult result = await CreateService().GetDiaryArchiveAsync();

        JsonElement items = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, items.GetArrayLength());
        Assert.AreEqual(now.Year, items[0].GetProperty("Year").GetInt32());
        Assert.AreEqual(now.Month, items[0].GetProperty("Month").GetInt32());
        Assert.AreEqual(2, items[0].GetProperty("Count").GetInt32());
        Assert.AreEqual(previousMonth.Month, items[1].GetProperty("Month").GetInt32());
    }

    [TestMethod]
    public async Task GetDiaryOptions_ReturnsDistinctUsedValues()
    {
        _ = _db.AddDiary(mood: "开心", weather: "晴");
        _ = _db.AddDiary(mood: "开心", weather: "雨");
        _ = _db.AddDiary(mood: "平静", weather: "晴");

        IActionResult result = await CreateService().GetDiaryOptionsAsync();

        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, data.GetProperty("moods").GetArrayLength());
        Assert.AreEqual(2, data.GetProperty("weathers").GetArrayLength());
    }

    [TestMethod]
    public async Task GetRandomDiary_EmptyOrNonEmpty_ReturnsWithoutError()
    {
        IActionResult emptyResult = await CreateService().GetRandomDiaryAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(emptyResult));
        Assert.AreEqual(JsonValueKind.Null, ActionResultReader.Body(emptyResult).GetProperty("Data").ValueKind);

        _ = _db.AddDiary(title: "唯一日记");
        IActionResult filledResult = await CreateService().GetRandomDiaryAsync();
        Assert.AreEqual("唯一日记", ActionResultReader.Body(filledResult).GetProperty("Data").GetProperty("Title").GetString());
    }

    [TestMethod]
    public async Task AddDiary_EmptyTitleAndContent_ReturnsBadRequest()
    {
        IActionResult result = await CreateService().AddDiaryAsync(new DiarySaveDto
        {
            Title = " ",
            Content = " "
        });

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task AddEditDiary_PersistsChanges()
    {
        IActionResult addResult = await CreateService().AddDiaryAsync(new DiarySaveDto
        {
            Title = " 新日记 ",
            Content = "内容",
            Mood = "平静",
            Weather = "晴"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(addResult));
        Diary saved = _db.Context.Diarys.Single(x => x.Title == " 新日记 ");
        Assert.AreEqual("内容", saved.Content);

        IActionResult editResult = await CreateService().EditDiaryAsync(new DiarySaveDto
        {
            ID = saved.ID,
            Title = "修改后的日记",
            Content = "新内容",
            Mood = "开心",
            Weather = "雨"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editResult));
        Assert.AreEqual("修改后的日记", _db.Context.Diarys.Single(x => x.ID == saved.ID).Title);
    }

    [TestMethod]
    public async Task EditDiary_MissingId_ReturnsBadRequest()
    {
        IActionResult result = await CreateService().EditDiaryAsync(new DiarySaveDto { Title = "x" });

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task RemoveAndRestoreDiary_ChangesSoftDeleteFlag()
    {
        Diary diary = _db.AddDiary();

        IActionResult removeResult = await CreateService().RemoveDiaryAsync(diary.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removeResult));
        Assert.IsTrue(_db.Context.Diarys.IgnoreQueryFilters().Single(x => x.ID == diary.ID).IsDeleted);

        IActionResult restoreResult = await CreateService().RestoreDiaryAsync(diary.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(restoreResult));
        Assert.IsFalse(_db.Context.Diarys.IgnoreQueryFilters().Single(x => x.ID == diary.ID).IsDeleted);
    }
}

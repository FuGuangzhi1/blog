using System.Text.Json;

using Blog.Fu.API.Services.API;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-07 10:48
// 新增内容：SearchService 的 SQLite 单测，覆盖关键字校验、跨表搜索、软删除过滤与分页。
[TestClass]
public sealed class SearchServiceTests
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

    private SearchService CreateService()
    {
        return new SearchService(_db.Context);
    }

    [TestMethod]
    public async Task QueryGlobalSearch_EmptyKeyword_ReturnsBadRequest()
    {
        IActionResult result = await CreateService().QueryGlobalSearchAsync("  ");

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task QueryGlobalSearch_TooLongKeyword_ReturnsBadRequest()
    {
        IActionResult result = await CreateService().QueryGlobalSearchAsync(new string('a', 51));

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task QueryGlobalSearch_ReturnsArticlesDiariesAndComments()
    {
        _ = _db.AddArticle(title: "needle in article");
        _ = _db.AddDiary(title: "diary", content: "needle in diary");
        Article article = _db.AddArticle(title: "comment host");
        _ = _db.AddComment(article.ID, content: "needle in comment");

        IActionResult result = await CreateService().QueryGlobalSearchAsync("needle", page: 1, size: 10);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(3, data.GetProperty("Total").GetInt32());
        List<string> types = data.GetProperty("Items").EnumerateArray()
            .Select(x => x.GetProperty("Type").GetString()!)
            .ToList();
        CollectionAssert.AreEquivalent(new[] { "article", "diary", "comment" }, types);
    }

    [TestMethod]
    public async Task QueryGlobalSearch_ExcludesDeletedRows()
    {
        _ = _db.AddArticle(title: "needle live");
        _ = _db.AddArticle(title: "needle deleted", isDeleted: true);
        _ = _db.AddDiary(title: "needle diary", isDeleted: true);

        IActionResult result = await CreateService().QueryGlobalSearchAsync("needle");

        Assert.AreEqual(1, ActionResultReader.Body(result).GetProperty("Data").GetProperty("Total").GetInt32());
    }

    [TestMethod]
    public async Task QueryGlobalSearch_PaginatesAtDatabaseLevel()
    {
        _ = _db.AddArticle(title: "needle 1", createTime: DateTime.Now.AddMinutes(-3));
        _ = _db.AddArticle(title: "needle 2", createTime: DateTime.Now.AddMinutes(-2));
        _ = _db.AddArticle(title: "needle 3", createTime: DateTime.Now.AddMinutes(-1));

        IActionResult firstPage = await CreateService().QueryGlobalSearchAsync("needle", page: 1, size: 2);
        JsonElement firstData = ActionResultReader.Body(firstPage).GetProperty("Data");
        Assert.AreEqual(3, firstData.GetProperty("Total").GetInt32());
        Assert.AreEqual(2, firstData.GetProperty("Items").GetArrayLength());

        IActionResult secondPage = await CreateService().QueryGlobalSearchAsync("needle", page: 2, size: 2);
        JsonElement secondData = ActionResultReader.Body(secondPage).GetProperty("Data");
        Assert.AreEqual(1, secondData.GetProperty("Items").GetArrayLength());
    }

    [TestMethod]
    public async Task QueryGlobalSearch_TruncatesSummaryTo300Characters()
    {
        _ = _db.AddArticle(title: "needle", content: new string('x', 400));

        IActionResult result = await CreateService().QueryGlobalSearchAsync("needle");

        string? summary = ActionResultReader.Body(result)
            .GetProperty("Data")
            .GetProperty("Items")[0]
            .GetProperty("Summary")
            .GetString();
        Assert.AreEqual(300, summary?.Length);
    }

    [TestMethod]
    public async Task QueryGlobalSearch_NoMatch_ReturnsEmptyList()
    {
        _ = _db.AddArticle(title: "nothing here");

        IActionResult result = await CreateService().QueryGlobalSearchAsync("needle");

        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(0, data.GetProperty("Total").GetInt32());
        Assert.AreEqual(0, data.GetProperty("Items").GetArrayLength());
    }
}

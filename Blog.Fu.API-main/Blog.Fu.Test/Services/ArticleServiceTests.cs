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
// 新增时间：2026-12-07 10:25
// 新增内容：ArticleService 的 SQLite 单测，覆盖分页、筛选、热度、相邻/相关文章与作者权限。
[TestClass]
public sealed class ArticleServiceTests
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

    private ArticleService CreateService(Guid? userId = null)
    {
        return new ArticleService(_db.Context, ServiceTestDb.CreateAccessor(userId));
    }

    [TestMethod]
    public async Task GetArticleList_ClampsPaging_AndExcludesDeleted()
    {
        _ = _db.AddArticle(title: "较早文章", createTime: DateTime.Now.AddDays(-2));
        _ = _db.AddArticle(title: "较新文章", createTime: DateTime.Now.AddDays(-1));
        _ = _db.AddArticle(title: "已删除文章", isDeleted: true);

        IActionResult result = await CreateService().GetArticleListAsync(page: 0, size: 100);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, data.GetProperty("total").GetInt32());
        Assert.AreEqual(2, data.GetProperty("items").GetArrayLength());
    }

    [TestMethod]
    public async Task GetArticleList_FiltersByKeywordAndType()
    {
        Guid lifeType = _db.AddArticleType("生活");
        _ = _db.AddArticle(title: "Alpha 技术文");
        _ = _db.AddArticle(title: "Beta 技术文");
        _ = _db.AddArticle(title: "生活随笔", typeId: lifeType);

        IActionResult keywordResult = await CreateService().GetArticleListAsync(keyword: "Alpha");
        JsonElement keywordData = ActionResultReader.Body(keywordResult).GetProperty("Data");
        Assert.AreEqual(1, keywordData.GetProperty("total").GetInt32());
        Assert.AreEqual("Alpha 技术文", keywordData.GetProperty("items")[0].GetProperty("Title").GetString());

        IActionResult typeResult = await CreateService().GetArticleListAsync(typeId: lifeType);
        JsonElement typeData = ActionResultReader.Body(typeResult).GetProperty("Data");
        Assert.AreEqual(1, typeData.GetProperty("total").GetInt32());
        Assert.AreEqual("生活随笔", typeData.GetProperty("items")[0].GetProperty("Title").GetString());
    }

    [TestMethod]
    public async Task GetArticleDetail_IncreasesHeat_OnlyWhenRequested()
    {
        Article article = _db.AddArticle(heat: 5);

        IActionResult first = await CreateService().GetArticleDetailAsync(article.ID, increaseHeat: true);
        Assert.AreEqual(200, ActionResultReader.StatusCode(first));
        Assert.AreEqual(6L, ActionResultReader.Body(first).GetProperty("Data").GetProperty("Heat").GetInt64());

        IActionResult second = await CreateService().GetArticleDetailAsync(article.ID, increaseHeat: false);
        Assert.AreEqual(6L, ActionResultReader.Body(second).GetProperty("Data").GetProperty("Heat").GetInt64());
    }

    [TestMethod]
    public async Task GetArticleDetail_Missing_ReturnsNotFound()
    {
        IActionResult result = await CreateService().GetArticleDetailAsync(Guid.NewGuid());

        Assert.AreEqual(404, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task GetAdjacentArticle_ReturnsPreviousAndNextByCreateTime()
    {
        Article older = _db.AddArticle(title: "older", createTime: DateTime.Now.AddDays(-2));
        Article current = _db.AddArticle(title: "current", createTime: DateTime.Now.AddDays(-1));
        Article newer = _db.AddArticle(title: "newer", createTime: DateTime.Now);

        IActionResult result = await CreateService().GetAdjacentArticleAsync(current.ID);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(older.ID, data.GetProperty("previous").GetProperty("ID").GetGuid());
        Assert.AreEqual(newer.ID, data.GetProperty("next").GetProperty("ID").GetGuid());
    }

    [TestMethod]
    public async Task GetRelatedArticle_PrefersSameType_ThenFillsWithLatest()
    {
        Guid lifeType = _db.AddArticleType("生活");
        Article current = _db.AddArticle(title: "current", heat: 1);
        Article sameType = _db.AddArticle(title: "same-type", typeId: _db.ArticleTypeId, heat: 10);
        Article otherType = _db.AddArticle(title: "other-type", typeId: lifeType, heat: 5);

        IActionResult result = await CreateService().GetRelatedArticleListAsync(current.ID, size: 2);

        JsonElement items = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, items.GetArrayLength());
        Assert.AreEqual(sameType.ID, items[0].GetProperty("ID").GetGuid());
        Assert.AreEqual(otherType.ID, items[1].GetProperty("ID").GetGuid());
    }

    [TestMethod]
    public async Task AddArticle_RequiresLogin_AndFallsBackToFirstType()
    {
        IActionResult anonymousResult = await CreateService().AddArticleAsync(new ArticleSaveDto
        {
            Title = "匿名文章",
            Content = "内容",
            ArticleTypeID = Guid.Empty
        });
        Assert.AreEqual(401, ActionResultReader.StatusCode(anonymousResult));

        User author = _db.AddUser();
        IActionResult result = await CreateService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = " 新文章 ",
            Content = "内容",
            ArticleTypeID = Guid.Empty
        });

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        Article saved = _db.Context.Articles.Single(x => x.Title == "新文章");
        Assert.AreEqual(_db.ArticleTypeId, saved.ArticleTypeID);
        Assert.AreEqual(author.ID, saved.UserID);
    }

    [TestMethod]
    public async Task AddArticle_BlankTitle_ReturnsBadRequest()
    {
        User author = _db.AddUser();

        IActionResult result = await CreateService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "   ",
            Content = "内容",
            ArticleTypeID = _db.ArticleTypeId
        });

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task EditArticle_AuthorSucceeds_OtherUserForbidden()
    {
        User author = _db.AddUser("作者");
        User other = _db.AddUser("路人");
        Article article = _db.AddArticle(authorId: author.ID, title: "旧标题");

        IActionResult authorResult = await CreateService(author.ID).EditArticleAsync(new ArticleSaveDto
        {
            ID = article.ID,
            Title = "新标题",
            Content = "新内容",
            ArticleTypeID = _db.ArticleTypeId
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(authorResult));
        Assert.AreEqual("新标题", _db.Context.Articles.Single(x => x.ID == article.ID).Title);

        IActionResult otherResult = await CreateService(other.ID).EditArticleAsync(new ArticleSaveDto
        {
            ID = article.ID,
            Title = "越权修改",
            ArticleTypeID = _db.ArticleTypeId
        });
        Assert.AreEqual(403, ActionResultReader.StatusCode(otherResult));
    }

    [TestMethod]
    public async Task RemoveAndRestoreArticle_AdminCanManageOthersArticle()
    {
        User author = _db.AddUser("作者");
        User admin = _db.AddUser("管理员");
        _db.GrantGodRole(admin.ID);
        Article article = _db.AddArticle(authorId: author.ID);

        IActionResult removeResult = await CreateService(admin.ID).RemoveArticleAsync(article.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removeResult));
        Assert.IsTrue(_db.Context.Articles.IgnoreQueryFilters().Single(x => x.ID == article.ID).IsDeleted);

        IActionResult restoreResult = await CreateService(admin.ID).RestoreArticleAsync(article.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(restoreResult));
        Assert.IsFalse(_db.Context.Articles.IgnoreQueryFilters().Single(x => x.ID == article.ID).IsDeleted);
    }
}

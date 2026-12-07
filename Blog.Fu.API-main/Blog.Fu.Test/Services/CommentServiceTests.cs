using System.Text.Json;

using Blog.Fu.API.Services.API;
using Blog.Fu.Entities;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-07 10:32
// 新增内容：CommentService 的 SQLite 单测，覆盖分页、校验、匿名/回复、评论树和软删除。
[TestClass]
public sealed class CommentServiceTests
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

    private CommentService CreateService(Guid? userId = null)
    {
        return new CommentService(_db.Context, ServiceTestDb.CreateAccessor(userId));
    }

    [TestMethod]
    public async Task GetCommentList_FiltersByArticle_AndClampsPaging()
    {
        Article first = _db.AddArticle(title: "文章一");
        Article second = _db.AddArticle(title: "文章二");
        _ = _db.AddComment(first.ID, content: "评论 1");
        _ = _db.AddComment(first.ID, content: "评论 2");
        _ = _db.AddComment(second.ID, content: "其他文章评论");
        _ = _db.AddComment(first.ID, content: "已删除评论", isDeleted: true);

        IActionResult result = await CreateService().GetCommentListAsync(first.ID, page: 0, size: 200);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement data = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(2, data.GetProperty("total").GetInt32());
        Assert.AreEqual(2, data.GetProperty("items").GetArrayLength());
    }

    [TestMethod]
    public async Task AddComment_EmptyContent_ReturnsBadRequest()
    {
        Article article = _db.AddArticle();

        IActionResult result = await CreateService().AddCommentAsync(new CommentSaveDto
        {
            ArticleID = article.ID,
            CommentContent = "   "
        });

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task AddComment_MissingArticle_ReturnsNotFound()
    {
        IActionResult result = await CreateService().AddCommentAsync(new CommentSaveDto
        {
            ArticleID = Guid.NewGuid(),
            CommentContent = "评论"
        });

        Assert.AreEqual(404, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task AddComment_ParentFromAnotherArticle_ReturnsBadRequest()
    {
        Article first = _db.AddArticle(title: "文章一");
        Article second = _db.AddArticle(title: "文章二");
        Comment parent = _db.AddComment(first.ID);

        IActionResult result = await CreateService().AddCommentAsync(new CommentSaveDto
        {
            ArticleID = second.ID,
            ParentCommentID = parent.ID,
            CommentContent = "跨文章回复"
        });

        Assert.AreEqual(400, ActionResultReader.StatusCode(result));
    }

    [TestMethod]
    public async Task AddComment_Anonymous_SavesGuestUserAndLevelOne()
    {
        Article article = _db.AddArticle();

        IActionResult result = await CreateService().AddCommentAsync(new CommentSaveDto
        {
            ArticleID = article.ID,
            CommentContent = "匿名评论"
        });

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        Comment saved = _db.Context.Comments.Single(x => x.CommentContent == "匿名评论");
        Assert.AreEqual(SystemUsers.GuestId, saved.UserID);
        Assert.IsTrue(saved.IsAnonymity);
        Assert.AreEqual(1, saved.Level);
    }

    [TestMethod]
    public async Task AddComment_Reply_SetsLevelTwo()
    {
        Article article = _db.AddArticle();
        Comment parent = _db.AddComment(article.ID);
        User user = _db.AddUser();

        IActionResult result = await CreateService(user.ID).AddCommentAsync(new CommentSaveDto
        {
            ArticleID = article.ID,
            ParentCommentID = parent.ID,
            CommentContent = "回复内容"
        });

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        Comment saved = _db.Context.Comments.Single(x => x.CommentContent == "回复内容");
        Assert.AreEqual(2, saved.Level);
        Assert.AreEqual(user.ID, saved.UserID);
    }

    [TestMethod]
    public async Task GetCommentTree_BuildsTwoLevelTree()
    {
        Article article = _db.AddArticle();
        Comment root = _db.AddComment(article.ID, content: "根评论");
        _ = _db.AddComment(article.ID, content: "回复", parentId: root.ID);

        IActionResult result = await CreateService().GetCommentTreeAsync(article.ID);

        Assert.AreEqual(200, ActionResultReader.StatusCode(result));
        JsonElement roots = ActionResultReader.Body(result).GetProperty("Data");
        Assert.AreEqual(1, roots.GetArrayLength());
        Assert.AreEqual(1, roots[0].GetProperty("Children").GetArrayLength());
        Assert.AreEqual("回复", roots[0].GetProperty("Children")[0].GetProperty("CommentContent").GetString());
    }

    [TestMethod]
    public async Task GetCommentCount_ExcludesDeleted()
    {
        Article article = _db.AddArticle();
        _ = _db.AddComment(article.ID);
        _ = _db.AddComment(article.ID, isDeleted: true);

        IActionResult result = await CreateService().GetCommentCountAsync(article.ID);

        Assert.AreEqual(1, ActionResultReader.Body(result).GetProperty("Data").GetProperty("count").GetInt32());
    }

    [TestMethod]
    public async Task RemoveAndRestoreComment_ChangesSoftDeleteFlag()
    {
        Article article = _db.AddArticle();
        Comment comment = _db.AddComment(article.ID);

        IActionResult removeResult = await CreateService().RemoveCommentAsync(comment.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removeResult));
        Assert.IsTrue(_db.Context.Comments.IgnoreQueryFilters().Single(x => x.ID == comment.ID).IsDeleted);

        IActionResult restoreResult = await CreateService().RestoreCommentAsync(comment.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(restoreResult));
        Assert.IsFalse(_db.Context.Comments.IgnoreQueryFilters().Single(x => x.ID == comment.ID).IsDeleted);
    }
}

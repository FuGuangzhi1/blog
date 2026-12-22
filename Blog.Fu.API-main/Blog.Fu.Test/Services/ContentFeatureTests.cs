using System.Text.Json;

using Blog.Fu.API.Services;
using Blog.Fu.API.Services.AI;
using Blog.Fu.API.Services.Infrastructure;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Ai;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-21 17:55
// 新增内容：内容增强特性单测：草稿/定时发布/置顶/标签、互动与阅读历史、Markdown 导入导出、
//           友链、订阅、访问埋点、评论审核与定时发布后台服务。
[TestClass]
public sealed class ContentFeatureTests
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

    private ArticleService CreateArticleService(Guid? userId = null)
    {
        return new ArticleService(_db.Context, ServiceTestDb.CreateAccessor(userId));
    }

    [TestMethod]
    public async Task ArticleLifecycle_DraftScheduledPinned_AndVisibility()
    {
        User author = _db.AddUser("作者");
        IActionResult draftResult = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "草稿文章",
            Content = "草稿正文 needle-body",
            ArticleTypeID = _db.ArticleTypeId,
            Status = (int)ArticleStatus.Draft,
            TagNames = ["C#", "后端"]
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(draftResult));

        IActionResult scheduledResult = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "定时文章",
            Content = "定时正文",
            ArticleTypeID = _db.ArticleTypeId,
            Status = (int)ArticleStatus.Scheduled,
            PublishTime = DateTime.Now.AddDays(1)
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(scheduledResult));

        IActionResult anonymousList = await CreateArticleService().GetArticleListAsync();
        Assert.AreEqual(0, ActionResultReader.Body(anonymousList).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult authorList = await CreateArticleService(author.ID).GetArticleListAsync(authorId: author.ID);
        Assert.AreEqual(2, ActionResultReader.Body(authorList).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult draftOnly = await CreateArticleService(author.ID).GetArticleListAsync(authorId: author.ID, status: (int)ArticleStatus.Draft);
        Assert.AreEqual(1, ActionResultReader.Body(draftOnly).GetProperty("Data").GetProperty("total").GetInt32());

        _ = _db.AddArticle(title: "普通公开", content: "普通内容", createTime: DateTime.Now.AddDays(-1));
        Article pinned = _db.AddArticle(title: "置顶公开", content: "置顶内容 needle-body");
        pinned.IsPinned = true;
        _ = _db.Context.SaveChanges();
        _ = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "带标签公开",
            Content = "标签正文 unique-keyword-xyz",
            ArticleTypeID = _db.ArticleTypeId,
            TagNames = ["搜索标签"]
        });

        IActionResult publicList = await CreateArticleService().GetArticleListAsync();
        JsonElement publicItems = ActionResultReader.Body(publicList).GetProperty("Data").GetProperty("items");
        Assert.AreEqual(3, publicItems.GetArrayLength());
        Assert.AreEqual("置顶公开", publicItems[0].GetProperty("Title").GetString());

        IActionResult contentSearch = await CreateArticleService().GetArticleListAsync(keyword: "unique-keyword-xyz");
        Assert.AreEqual(1, ActionResultReader.Body(contentSearch).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult tagSearch = await CreateArticleService().GetArticleListAsync(keyword: "搜索标签");
        Assert.AreEqual(1, ActionResultReader.Body(tagSearch).GetProperty("Data").GetProperty("total").GetInt32());

        Guid searchTagId = _db.Context.Tags.AsNoTracking().Where(x => x.Name == "搜索标签").Select(x => x.ID).Single();
        IActionResult tagFilter = await CreateArticleService().GetArticleListAsync(tagId: searchTagId);
        Assert.AreEqual(1, ActionResultReader.Body(tagFilter).GetProperty("Data").GetProperty("total").GetInt32());

        // 过去的定时时间在新增时直接转为已发布
        IActionResult pastScheduled = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "已到期定时",
            Content = "正文",
            ArticleTypeID = _db.ArticleTypeId,
            Status = (int)ArticleStatus.Scheduled,
            PublishTime = DateTime.Now.AddMinutes(-5)
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(pastScheduled));
        Article savedScheduled = _db.Context.Articles.AsNoTracking().Single(x => x.Title == "已到期定时");
        Assert.AreEqual(ArticleStatus.Published, savedScheduled.Status);
    }

    [TestMethod]
    public async Task ArticleDetail_Visibility_Interactions_History_AndHeatDedup()
    {
        User author = _db.AddUser("作者");
        Article draft = _db.AddArticle(authorId: author.ID, title: "未发布草稿");
        draft.Status = ArticleStatus.Draft;
        _ = _db.Context.SaveChanges();

        IActionResult anonymousDraft = await CreateArticleService().GetArticleDetailAsync(draft.ID);
        Assert.AreEqual(404, ActionResultReader.StatusCode(anonymousDraft));

        IActionResult authorDraft = await CreateArticleService(author.ID).GetArticleDetailAsync(draft.ID, increaseHeat: false);
        Assert.AreEqual(200, ActionResultReader.StatusCode(authorDraft));

        Article published = _db.AddArticle(authorId: author.ID, title: "公开文章", heat: 10);
        User reader = _db.AddUser("读者");

        // 同一访客当天重复访问只增加一次热度
        _ = await CreateArticleService(reader.ID).GetArticleDetailAsync(published.ID);
        _ = await CreateArticleService(reader.ID).GetArticleDetailAsync(published.ID);
        _ = await CreateArticleService(reader.ID).GetArticleDetailAsync(published.ID);
        Assert.AreEqual(11L, _db.Context.Articles.AsNoTracking().Single(x => x.ID == published.ID).Heat);

        IActionResult likeResult = await CreateArticleService(reader.ID).ToggleLikeAsync(published.ID);
        JsonElement likeData = ActionResultReader.Body(likeResult).GetProperty("Data");
        Assert.IsTrue(likeData.GetProperty("Liked").GetBoolean());
        Assert.AreEqual(1, likeData.GetProperty("LikeCount").GetInt32());
        IActionResult unlikeResult = await CreateArticleService(reader.ID).ToggleLikeAsync(published.ID);
        Assert.AreEqual(0, ActionResultReader.Body(unlikeResult).GetProperty("Data").GetProperty("LikeCount").GetInt32());

        IActionResult anonymousLike = await CreateArticleService().ToggleLikeAsync(published.ID);
        Assert.AreEqual(401, ActionResultReader.StatusCode(anonymousLike));

        IActionResult favoriteResult = await CreateArticleService(reader.ID).ToggleFavoriteAsync(published.ID);
        Assert.IsTrue(ActionResultReader.Body(favoriteResult).GetProperty("Data").GetProperty("Favorited").GetBoolean());
        IActionResult favorites = await CreateArticleService(reader.ID).GetFavoriteArticleListAsync();
        JsonElement favoriteItems = ActionResultReader.Body(favorites).GetProperty("Data").GetProperty("items");
        Assert.AreEqual(1, favoriteItems.GetArrayLength());
        Assert.AreEqual(published.ID, favoriteItems[0].GetProperty("ID").GetGuid());

        IActionResult saveProgress = await CreateArticleService(reader.ID).SaveReadingProgressAsync(new ReadingProgressDto
        {
            ArticleID = published.ID,
            Progress = 150
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(saveProgress));
        IActionResult history = await CreateArticleService(reader.ID).GetReadingHistoryAsync();
        JsonElement historyItems = ActionResultReader.Body(history).GetProperty("Data").GetProperty("items");
        Assert.AreEqual(1, historyItems.GetArrayLength());
        Assert.AreEqual(100, historyItems[0].GetProperty("Progress").GetInt32());

        IActionResult removed = await CreateArticleService(reader.ID).RemoveReadingHistoryAsync(published.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removed));
        IActionResult emptyHistory = await CreateArticleService(reader.ID).GetReadingHistoryAsync();
        Assert.AreEqual(0, ActionResultReader.Body(emptyHistory).GetProperty("Data").GetProperty("total").GetInt32());
    }

    [TestMethod]
    public async Task ArticleMarkdown_ExportAndImport()
    {
        User author = _db.AddUser("作者");
        IActionResult addResult = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "导出: 测试/文章",
            Content = "# 标题\n\n正文内容",
            ArticleTypeID = _db.ArticleTypeId,
            CoverImg = "https://example.com/cover.png",
            Summary = "人工摘要",
            SeoDescription = "SEO 描述",
            TagNames = ["标签A", "标签B"]
        });
        Guid articleId = ActionResultReader.Body(addResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult exportResult = await CreateArticleService().ExportArticleMarkdownAsync(articleId);
        JsonElement exportData = ActionResultReader.Body(exportResult).GetProperty("Data");
        string markdown = exportData.GetProperty("Markdown").GetString()!;
        Assert.IsTrue(markdown.Contains("title: \"导出: 测试/文章\"", StringComparison.Ordinal));
        Assert.IsTrue(markdown.Contains("标签A", StringComparison.Ordinal));
        Assert.IsTrue(markdown.Contains("summary: \"人工摘要\"", StringComparison.Ordinal));

        IActionResult anonymousImport = await CreateArticleService().ImportArticleMarkdownAsync(new ArticleImportDto
        {
            Markdown = markdown
        });
        Assert.AreEqual(401, ActionResultReader.StatusCode(anonymousImport));

        IActionResult importResult = await CreateArticleService(author.ID).ImportArticleMarkdownAsync(new ArticleImportDto
        {
            FileName = "import.md",
            Markdown = markdown
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(importResult));
        Guid importedId = ActionResultReader.Body(importResult).GetProperty("Data").GetProperty("id").GetGuid();
        Article imported = _db.Context.Articles.AsNoTracking().Single(x => x.ID == importedId);
        Assert.AreEqual("导出: 测试/文章", imported.Title);
        Assert.AreEqual(ArticleStatus.Draft, imported.Status);
        Assert.AreEqual("人工摘要", imported.Summary);
        List<string> importedTags = await _db.Context.ArticleTags.AsNoTracking()
            .Where(x => x.ArticleID == importedId)
            .Join(_db.Context.Tags.AsNoTracking(), at => at.TagID, tag => tag.ID, (_, tag) => tag.Name!)
            .ToListAsync();
        CollectionAssert.AreEquivalent(new[] { "标签A", "标签B" }, importedTags);

        // 无 Front Matter 时按一级标题解析
        IActionResult headingImport = await CreateArticleService(author.ID).ImportArticleMarkdownAsync(new ArticleImportDto
        {
            Markdown = "# 来自标题\n\n正文"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(headingImport));
        Guid headingId = ActionResultReader.Body(headingImport).GetProperty("Data").GetProperty("id").GetGuid();
        Assert.AreEqual("来自标题", _db.Context.Articles.AsNoTracking().Single(x => x.ID == headingId).Title);
    }

    [TestMethod]
    public async Task TagService_Crud_Counts_AndValidation()
    {
        TagService service = new(_db.Context);
        CollectionAssert.AreEqual(
            new[] { 400 },
            new[] { ActionResultReader.StatusCode(await service.AddTagAsync(new TagSaveDto { Name = "   " })) });

        IActionResult addResult = await service.AddTagAsync(new TagSaveDto { Name = "C#", Color = "#2563eb", Sort = 1 });
        Assert.AreEqual(200, ActionResultReader.StatusCode(addResult));
        Guid tagId = ActionResultReader.Body(addResult).GetProperty("Data").GetProperty("id").GetGuid();

        IActionResult duplicate = await service.AddTagAsync(new TagSaveDto { Name = "c#" });
        Assert.AreEqual(400, ActionResultReader.StatusCode(duplicate));

        User author = _db.AddUser();
        _ = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "公开文章",
            Content = "正文",
            ArticleTypeID = _db.ArticleTypeId,
            Status = (int)ArticleStatus.Published,
            TagNames = ["C#"]
        });
        _ = await CreateArticleService(author.ID).AddArticleAsync(new ArticleSaveDto
        {
            Title = "草稿文章",
            Content = "正文",
            ArticleTypeID = _db.ArticleTypeId,
            Status = (int)ArticleStatus.Draft,
            TagNames = ["C#"]
        });

        IActionResult publicList = await service.GetTagListAsync();
        JsonElement publicTags = ActionResultReader.Body(publicList).GetProperty("Data");
        JsonElement csharp = publicTags.EnumerateArray().Single(x => x.GetProperty("Name").GetString() == "C#");
        Assert.AreEqual(1, csharp.GetProperty("ArticleCount").GetInt32());

        IActionResult adminList = await service.GetAllTagListAsync();
        JsonElement adminTags = ActionResultReader.Body(adminList).GetProperty("Data");
        JsonElement adminCsharp = adminTags.EnumerateArray().Single(x => x.GetProperty("Name").GetString() == "C#");
        Assert.AreEqual(2, adminCsharp.GetProperty("ArticleCount").GetInt32());

        IActionResult editResult = await service.EditTagAsync(new TagSaveDto { ID = tagId, Name = "DotNet", Color = "#000000", Sort = 2 });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editResult));
        Assert.AreEqual("DotNet", _db.Context.Tags.AsNoTracking().Single(x => x.ID == tagId).Name);

        IActionResult removeResult = await service.RemoveTagAsync(tagId);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removeResult));
        Assert.IsTrue(_db.Context.Tags.IgnoreQueryFilters().Single(x => x.ID == tagId).IsDeleted);
        Assert.AreEqual(0, await _db.Context.ArticleTags.IgnoreQueryFilters().CountAsync(x => x.TagID == tagId));
    }

    [TestMethod]
    public async Task FriendLinkService_Visibility_Validation_AndCrud()
    {
        FriendLinkService service = new(_db.Context);
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.AddFriendLinkAsync(new FriendLinkDto
        {
            Name = "危险站点",
            Url = "javascript:alert(1)"
        })));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.AddFriendLinkAsync(new FriendLinkDto
        {
            Name = "缺少地址",
            Url = ""
        })));

        IActionResult hiddenResult = await service.AddFriendLinkAsync(new FriendLinkDto
        {
            Name = "隐藏友链",
            Url = "https://hidden.example.com",
            Description = "简介",
            AvatarUrl = "/avatar.png",
            Sort = 5,
            IsVisible = false
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(hiddenResult));
        Guid hiddenId = ActionResultReader.Body(hiddenResult).GetProperty("Data").GetProperty("id").GetGuid();

        Assert.AreEqual(0, ActionResultReader.Body(await service.GetFriendLinkListAsync()).GetProperty("Data").GetArrayLength());
        Assert.AreEqual(1, ActionResultReader.Body(await service.GetAllFriendLinkListAsync()).GetProperty("Data").GetArrayLength());

        IActionResult editResult = await service.EditFriendLinkAsync(new FriendLinkDto
        {
            ID = hiddenId,
            Name = "公开友链",
            Url = "https://public.example.com",
            IsVisible = true,
            Sort = 1
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(editResult));
        JsonElement publicLinks = ActionResultReader.Body(await service.GetFriendLinkListAsync()).GetProperty("Data");
        Assert.AreEqual(1, publicLinks.GetArrayLength());
        Assert.AreEqual("公开友链", publicLinks[0].GetProperty("Name").GetString());
        Assert.AreEqual("https://public.example.com", publicLinks[0].GetProperty("Url").GetString());

        IActionResult removeResult = await service.RemoveFriendLinkAsync(hiddenId);
        Assert.AreEqual(200, ActionResultReader.StatusCode(removeResult));
        Assert.AreEqual(0, ActionResultReader.Body(await service.GetAllFriendLinkListAsync()).GetProperty("Data").GetArrayLength());
    }

    [TestMethod]
    public async Task NewsletterService_Subscribe_Unsubscribe_AndList()
    {
        NewsletterService service = new(_db.Context);
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.SubscribeAsync(new NewsletterSubscribeDto { Email = "not-an-email" })));

        IActionResult subscribe = await service.SubscribeAsync(new NewsletterSubscribeDto { Email = "Reader@Example.com" });
        Assert.AreEqual(200, ActionResultReader.StatusCode(subscribe));
        NewsletterSubscriber saved = _db.Context.NewsletterSubscribers.AsNoTracking().Single();
        Assert.AreEqual("reader@example.com", saved.Email);
        Assert.IsTrue(saved.IsActive);

        // 重复订阅不产生重复记录
        _ = await service.SubscribeAsync(new NewsletterSubscribeDto { Email = "reader@example.com" });
        Assert.AreEqual(1, await _db.Context.NewsletterSubscribers.CountAsync());

        IActionResult list = await service.GetSubscriberListAsync();
        Assert.AreEqual(1, ActionResultReader.Body(list).GetProperty("Data").GetProperty("total").GetInt32());

        IActionResult unsubscribe = await service.UnsubscribeAsync(saved.Token);
        Assert.AreEqual(200, ActionResultReader.StatusCode(unsubscribe));
        Assert.IsFalse(_db.Context.NewsletterSubscribers.AsNoTracking().Single().IsActive);

        IActionResult invalidToken = await service.UnsubscribeAsync("not-exists");
        Assert.AreEqual(400, ActionResultReader.StatusCode(invalidToken));

        IActionResult remove = await service.RemoveSubscriberAsync(saved.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(remove));
        Assert.AreEqual(0, await _db.Context.NewsletterSubscribers.CountAsync());

        await service.NotifyNewArticleAsync("测试文章", "摘要", Guid.NewGuid());
    }

    [TestMethod]
    public async Task AnalyticsService_TrackVisit_AndOverviewIncludesPvUv()
    {
        Article article = _db.AddArticle(title: "统计文章");
        string mobileUa = "Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) Mobile/15E148";
        DefaultHttpContext context = new();
        context.Request.Headers.UserAgent = mobileUa;
        IHttpContextAccessor accessor = new HttpContextAccessor { HttpContext = context };
        AnalyticsService service = new(_db.Context, accessor);

        IActionResult track = await service.TrackVisitAsync(new VisitTrackDto
        {
            Path = $"/blog/{article.ID}?from=home",
            Referrer = "https://www.google.com/search?q=test"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(track));
        VisitLog log = _db.Context.VisitLogs.AsNoTracking().Single();
        Assert.AreEqual($"/blog/{article.ID}", log.Path);
        Assert.AreEqual(article.ID, log.ArticleID);
        Assert.AreEqual("www.google.com", log.Referrer);
        Assert.AreEqual("mobile", log.Device);
        Assert.IsFalse(string.IsNullOrWhiteSpace(log.VisitorKey));

        _ = await service.TrackVisitAsync(new VisitTrackDto { Path = "/api/article/getArticleList" });
        Assert.AreEqual(1, await _db.Context.VisitLogs.CountAsync());

        IActionResult overview = await service.GetOverviewAsync(days: 7);
        Assert.AreEqual(200, ActionResultReader.StatusCode(overview));
        JsonElement data = ActionResultReader.Body(overview).GetProperty("Data");
        Assert.AreEqual(1, data.GetProperty("kpis").GetProperty("pv").GetInt32());
        Assert.AreEqual(1, data.GetProperty("kpis").GetProperty("uv").GetInt32());
        Assert.AreEqual(7, data.GetProperty("visitTrend").GetArrayLength());
        Assert.AreEqual($"/blog/{article.ID}", data.GetProperty("topPages")[0].GetProperty("path").GetString());
        Assert.AreEqual("www.google.com", data.GetProperty("referrers")[0].GetProperty("name").GetString());
        Assert.AreEqual("mobile", data.GetProperty("devices")[0].GetProperty("name").GetString());
    }

    [TestMethod]
    public async Task CommentModeration_SensitiveWords_PendingAuditFlow()
    {
        Article article = _db.AddArticle(title: "评论文章");
        IActionResult addResult = await new CommentService(_db.Context, ServiceTestDb.CreateAccessor()).AddCommentAsync(new CommentSaveDto
        {
            ArticleID = article.ID,
            CommentContent = "需要审核 加微信 领取"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(addResult));
        Assert.IsTrue(ActionResultReader.Body(addResult).GetProperty("Data").GetProperty("pending").GetBoolean());

        Comment saved = _db.Context.Comments.AsNoTracking().Single();
        Assert.AreEqual(CommentStatus.Pending, saved.Status);

        CommentService service = new(_db.Context, ServiceTestDb.CreateAccessor());
        IActionResult publicList = await service.GetCommentListAsync(article.ID);
        Assert.AreEqual(0, ActionResultReader.Body(publicList).GetProperty("Data").GetProperty("total").GetInt32());
        IActionResult pendingList = await service.GetPendingCommentListAsync();
        Assert.AreEqual(1, ActionResultReader.Body(pendingList).GetProperty("Data").GetProperty("total").GetInt32());
        Assert.AreEqual(0, ActionResultReader.Body(await service.GetCommentCountAsync(article.ID)).GetProperty("Data").GetProperty("count").GetInt32());

        _ = await service.ApproveCommentAsync(saved.ID);
        Assert.AreEqual(1, ActionResultReader.Body(await service.GetCommentCountAsync(article.ID)).GetProperty("Data").GetProperty("count").GetInt32());

        _ = await service.RejectCommentAsync(saved.ID);
        Assert.AreEqual(CommentStatus.Rejected, _db.Context.Comments.AsNoTracking().Single().Status);

        // 配置关闭审核后敏感词也直接通过
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["CommentModeration:Enabled"] = "false"
        }).Build();
        IActionResult disabledResult = await new CommentService(_db.Context, ServiceTestDb.CreateAccessor(), null, config)
            .AddCommentAsync(new CommentSaveDto
            {
                ArticleID = article.ID,
                CommentContent = "加微信 关闭审核后不拦截"
            });
        Assert.IsFalse(ActionResultReader.Body(disabledResult).GetProperty("Data").GetProperty("pending").GetBoolean());
    }

    [TestMethod]
    public async Task ScheduledArticlePublisher_PublishesDueArticles()
    {
        Article due = _db.AddArticle(title: "到期定时文章");
        Article notDue = _db.AddArticle(title: "未到期定时文章");
        Article dueTracked = _db.Context.Articles.Single(x => x.ID == due.ID);
        dueTracked.Status = ArticleStatus.Scheduled;
        dueTracked.PublishTime = DateTime.Now.AddMinutes(-1);
        Article notDueTracked = _db.Context.Articles.Single(x => x.ID == notDue.ID);
        notDueTracked.Status = ArticleStatus.Scheduled;
        notDueTracked.PublishTime = DateTime.Now.AddDays(1);
        _ = _db.Context.SaveChanges();

        ServiceCollection services = new();
        _ = services.AddSingleton(_db.Context);
        using ServiceProvider provider = services.BuildServiceProvider();
        ScheduledArticlePublisher publisher = new(
            provider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ScheduledArticlePublisher>.Instance);

        int published = await publisher.PublishDueArticlesAsync();

        Assert.AreEqual(1, published);
        Assert.AreEqual(ArticleStatus.Published, _db.Context.Articles.AsNoTracking().Single(x => x.ID == due.ID).Status);
        Assert.AreEqual(ArticleStatus.Scheduled, _db.Context.Articles.AsNoTracking().Single(x => x.ID == notDue.ID).Status);
    }

    [TestMethod]
    public async Task AiContentService_ValidatesInputs_AndMissingSetting()
    {
        AiContentService service = new(_db.Context, null!, null!);

        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.GenerateAsync(new AiContentRequestDto
        {
            Type = "summary",
            Title = "",
            Content = ""
        })));
        Assert.AreEqual(400, ActionResultReader.StatusCode(await service.GenerateAsync(new AiContentRequestDto
        {
            Type = "unknown",
            Title = "标题",
            Content = "正文"
        })));

        IActionResult noSetting = await service.GenerateAsync(new AiContentRequestDto
        {
            Type = "tags",
            Title = "标题",
            Content = "正文"
        });
        Assert.AreEqual(400, ActionResultReader.StatusCode(noSetting));
        Assert.IsTrue(ActionResultReader.Body(noSetting).GetProperty("Message").GetString()!.Contains("AI", StringComparison.Ordinal));
    }
}

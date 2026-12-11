using System.Text.Json;

using Blog.Fu.API.Services;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-10 18:55
// 新增内容：站点/仪表盘/分析/首页菜单服务的 SQLite 单测，补足内容模块覆盖率。
[TestClass]
public sealed class ContentServicesTests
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

    private static IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Site:Name"] = "测试博客",
                ["Site:Description"] = "测试描述",
                ["Site:Keywords"] = "blog,test",
                ["Site:AuthorName"] = "测试作者",
                ["Site:AuthorBio"] = "简介",
                ["Site:AuthorAvatar"] = "",
                ["Site:AuthorGithub"] = "https://github.com/example",
                ["Site:Location"] = "合肥",
                ["Site:Since"] = "2020",
                ["Site:Icp"] = "",
                ["Site:BaseUrl"] = "https://example.com"
            })
            .Build();
    }

    [TestMethod]
    public async Task SiteService_ReturnsInfoStatsRssAndSitemap()
    {
        _ = _db.AddArticle(title: "公开文章");
        SiteService service = new(_db.Context, CreateConfiguration());

        IActionResult info = await service.GetSiteInfoAsync();
        JsonElement infoData = ActionResultReader.Body(info).GetProperty("Data");
        Assert.AreEqual("测试博客", infoData.GetProperty("Name").GetString());

        IActionResult stats = await service.GetSiteStatsAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(stats));

        IActionResult announcements = await service.GetAnnouncementsAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(announcements));

        IActionResult rss = await service.GetRssAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(rss));

        IActionResult sitemap = await service.GetSitemapAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(sitemap));
    }

    [TestMethod]
    public async Task AnalyticsAndDashboard_ReturnAggregates()
    {
        _ = _db.AddArticle(title: "统计文章");
        _ = _db.AddDiary(title: "统计日记");

        AnalyticsService analytics = new(_db.Context);
        IActionResult overview = await analytics.GetOverviewAsync(days: 7);
        Assert.AreEqual(200, ActionResultReader.StatusCode(overview));

        DashboardService dashboard = new(_db.Context);
        IActionResult summary = await dashboard.GetSummaryAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(summary));
    }

    [TestMethod]
    public async Task HomeService_ReturnsMenusRolesAndDictionaries()
    {
        HomeService service = new(_db.Context, ServiceTestDb.CreateAccessor(_db.AdminId));

        IActionResult menu = await service.GetMenu();
        Assert.AreEqual(200, ActionResultReader.StatusCode(menu));

        IActionResult roles = await service.GetUserRoleAll();
        Assert.AreEqual(200, ActionResultReader.StatusCode(roles));

        IActionResult dictionary = await service.GetDataDictionaryAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(dictionary));
    }
}

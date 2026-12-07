using Blog.Fu.API.Services.API;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-07 19:35
// 新增内容：关注关系服务测试，覆盖关注、重复关注、列表、状态与取消关注。
[TestClass]
public sealed class UserRelationshipServiceTests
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

    [TestMethod]
    public async Task FollowListStatusAndUnfollow()
    {
        User current = _db.AddUser("当前用户");
        User target = _db.AddUser("目标用户");
        UserRelationshipService service = new(_db.Context, ServiceTestDb.CreateAccessor(current.ID));

        IActionResult follow = await service.FollowAsync(target.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(follow));
        Assert.IsTrue(_db.Context.UserRelationships.Any(x => x.UserID == current.ID && x.ObjectID == target.ID));

        IActionResult duplicate = await service.FollowAsync(target.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(duplicate));
        Assert.AreEqual(1, _db.Context.UserRelationships.Count(x => x.UserID == current.ID && x.ObjectID == target.ID));

        IActionResult following = await service.GetFollowingListAsync(page: 1, size: 10);
        Assert.AreEqual(200, ActionResultReader.StatusCode(following));
        Assert.IsTrue(ActionResultReader.Body(following).GetProperty("Data").GetProperty("total").GetInt32() >= 1);

        IActionResult followers = await service.GetFollowerListAsync(page: 1, size: 10);
        Assert.AreEqual(200, ActionResultReader.StatusCode(followers));

        IActionResult status = await service.GetFollowStatusAsync(target.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(status));
        Assert.IsTrue(ActionResultReader.Body(status).GetProperty("Data").GetProperty("isFollowing").GetBoolean());

        IActionResult unfollow = await service.RemoveFollowAsync(target.ID);
        Assert.AreEqual(200, ActionResultReader.StatusCode(unfollow));
        Assert.IsFalse(_db.Context.UserRelationships.Any(x => x.UserID == current.ID && x.ObjectID == target.ID));
    }

    [TestMethod]
    public async Task FollowSelf_IsRejected()
    {
        User current = _db.AddUser("自己");
        UserRelationshipService service = new(_db.Context, ServiceTestDb.CreateAccessor(current.ID));

        IActionResult result = await service.FollowAsync(current.ID);
        Assert.AreNotEqual(200, ActionResultReader.StatusCode(result));
    }
}

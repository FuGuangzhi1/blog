using Blog.Fu.API.Services;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.Test.Infrastructure;

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test.Services;

// 新增人：fgz
// 新增时间：2026-12-10 19:40
// 新增内容：聊天室查询与个人资料/改密服务测试，覆盖 Chat/Personal 模块主要分支。
[TestClass]
public sealed class ChatServiceTests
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
    public async Task ChatQueries_ReturnRoomsUsersAndMessages()
    {
        ChatService service = new(_db.Context, ServiceTestDb.CreateAccessor(_db.AdminId), null!);

        IActionResult rooms = await service.GetRoomsAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(rooms));
        Guid roomId = ActionResultReader.Body(rooms)
            .GetProperty("Data")[0].GetProperty("ID").GetGuid();

        IActionResult roomMessages = await service.GetRoomMessagesAsync(roomId);
        Assert.AreEqual(200, ActionResultReader.StatusCode(roomMessages));

        IActionResult users = await service.GetUsersAsync("测试");
        Assert.AreEqual(200, ActionResultReader.StatusCode(users));

        IActionResult unread = await service.GetUnreadCountsAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(unread));

        IActionResult privateMessages = await service.GetPrivateMessagesAsync(_db.GuestId);
        Assert.AreEqual(200, ActionResultReader.StatusCode(privateMessages));
    }

    [TestMethod]
    public async Task PersonalService_UpdatesProfileAndPassword()
    {
        using TestWebHostEnvironment environment = new();
        PersonalService service = new(_db.Context, ServiceTestDb.CreateAccessor(_db.AdminId), environment);

        IActionResult profile = await service.GetProfileAsync();
        Assert.AreEqual(200, ActionResultReader.StatusCode(profile));

        IActionResult updated = await service.UpdateProfileAsync(new UpdateProfileDto
        {
            Name = "新名字",
            NickName = "新昵称",
            Email = "admin@example.com",
            Hobby = "写代码"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(updated));

        IActionResult emptyOld = await service.ChangePasswordAsync(new ChangePasswordDto());
        Assert.AreEqual(400, ActionResultReader.StatusCode(emptyOld));

        IActionResult wrongOld = await service.ChangePasswordAsync(new ChangePasswordDto
        {
            OldPassword = "WrongPass123",
            NewPassword = "NewPass123"
        });
        Assert.AreEqual(400, ActionResultReader.StatusCode(wrongOld));

        IActionResult changed = await service.ChangePasswordAsync(new ChangePasswordDto
        {
            OldPassword = "Fgz123456",
            NewPassword = "NewPass123"
        });
        Assert.AreEqual(200, ActionResultReader.StatusCode(changed));
    }
}

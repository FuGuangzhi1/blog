using Blog.Fu.API.Utilities.Hubs;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Blog.Fu.Test;

// 新增人：fgz
// 新增时间：2026-12-05 15:48
// 新增内容：SignalR 分组名校验测试，确保聊天室只接受 room-{guid}，用户私有组不会被客户端写入。
[TestClass]
public sealed class HubGroupsTests
{
    [TestMethod]
    public void TryParseRoom_ValidRoomName_ReturnsTrue()
    {
        Guid roomID = Guid.NewGuid();

        bool parsed = HubGroups.TryParseRoom(HubGroups.Room(roomID), out Guid result);

        Assert.IsTrue(parsed);
        Assert.AreEqual(roomID, result);
    }

    [TestMethod]
    public void TryParseRoom_UserGroup_ReturnsFalse()
    {
        Assert.IsFalse(HubGroups.TryParseRoom(HubGroups.User(Guid.NewGuid()), out _));
    }

    [TestMethod]
    public void TryParseRoom_InvalidNames_ReturnsFalse()
    {
        Assert.IsFalse(HubGroups.TryParseRoom(null, out _));
        Assert.IsFalse(HubGroups.TryParseRoom("", out _));
        Assert.IsFalse(HubGroups.TryParseRoom("room-not-a-guid", out _));
        Assert.IsFalse(HubGroups.TryParseRoom("room-12345678", out _));
        Assert.IsFalse(HubGroups.TryParseRoom("room-" + new string('a', 31), out _));
    }
}

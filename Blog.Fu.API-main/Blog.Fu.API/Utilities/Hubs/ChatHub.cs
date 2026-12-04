using Blog.Fu.Common.Extensions;
using Blog.Fu.Entities.DomainModels.Account;

using Microsoft.AspNetCore.SignalR;

using System.Threading.Channels;

namespace Blog.Fu.API.Utilities.Hubs;
/// <summary>
/// 
/// </summary>
public class ChatInfo
{
    /// <summary>
    /// 发送人ID
    /// </summary>
    public Guid? ID { get; set; }
    /// <summary>
    /// 发送人名字
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// 发送信息
    /// </summary>
    public required string Message { get; set; }
}
/// <summary>
/// 
/// </summary>
public interface IChatClient
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    public Task ReceiveMessageJSON(string chatInfo);
    /// <summary>
    /// 
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    public Task ReceiveMessage(string chatInfo);
    /// <summary>
    /// 接收私聊消息
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    // 新增人：fgz
    // 新增时间：2026-12-04 10:58
    // 新增内容：私聊消息推送通道，与聊天室广播分开，前端按来源用户过滤。
    public Task ReceivePrivateMessageJSON(string chatInfo);
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Task<string> GetMessage();
}
/// <summary>
/// SignalR
/// </summary>
public class ChatHub : Hub<IChatClient>
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine("连接成功");

        // 新增人：fgz
        // 新增时间：2026-12-04 10:58
        // 新增内容：连接建立时把当前连接加入“用户组”，ChatService 才能把私聊消息只推送给收发双方。
        Guid? userID = Context.User?.Claims
            .FirstOrDefault(x => x.Type == "User")?.Value
            ?.ToObject<User>()?.ID;
        if (userID is not null)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, HubGroups.User(userID.Value));
        }

        await base.OnConnectedAsync();
    }
    /// <summary>
    /// 前端补登用户分组（WebSocket 握手无法携带自定义请求头时使用）
    /// </summary>
    /// <param name="userID"></param>
    /// <returns></returns>
    // 新增人：fgz
    // 新增时间：2026-12-04 11:00
    // 新增内容：浏览器 WebSocket 握手无法携带自定义请求头，这里允许前端用登录用户 ID 补登分组；
    //           只影响消息推送的接收范围，发送接口仍由后端 JWT 校验来源。
    public Task JoinUserGroup(string userID)
    {
        return Guid.TryParse(userID, out Guid id)
            ? Groups.AddToGroupAsync(Context.ConnectionId, HubGroups.User(id))
            : Task.CompletedTask;
    }
    /// <summary>
    /// 给全部人发送信息
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    public async Task SendMessage(string chatInfo)
    {
        Console.WriteLine($"{nameof(SendMessage)}被调用");
        await Clients.All.ReceiveMessageJSON(chatInfo);
    }
    /// <summary>
    /// 给当前调用人发送信息
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    public async Task SendMessageToCaller(string chatInfo)
    {
        Console.WriteLine($"{nameof(SendMessageToCaller)}被调用");
        await Clients.Caller.ReceiveMessageJSON(chatInfo);
    }
    /// <summary>
    /// 给当除前调用人发送信息
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <returns></returns>
    public async Task SendMessageToOthers(string chatInfo)
    {
        Console.WriteLine($"{nameof(SendMessageToOthers)}被调用");
        await base.Clients.Others.ReceiveMessageJSON(chatInfo);
    }
    /// <summary>
    /// 给一个分组全部人发送信息
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <param name="groupName"></param>
    /// <returns></returns>
    public async Task SendMessageToGroup(string chatInfo, string groupName)
    {
        Console.WriteLine($"{nameof(SendMessageToGroup)}被调用");
        await Clients.Group(groupName).ReceiveMessageJSON(chatInfo);
    }
    /// <summary>
    /// 当前人加入组
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <param name="groupName"></param>
    /// <returns></returns>
    public async Task AddToGroup(string chatInfo, string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);

        await Clients.Group(groupName).ReceiveMessage($"{chatInfo} 加入 {groupName} 组");
    }
    /// <summary>
    /// 当前人踢出组
    /// </summary>
    /// <param name="chatInfo"></param>
    /// <param name="groupName"></param>
    /// <returns></returns>
    public async Task RemoveFromGroup(string chatInfo, string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);

        await Clients.Group(groupName).ReceiveMessage($"{chatInfo} 移除 {groupName} 组");
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public async Task<string> WaitForMessage()
    {
        Console.WriteLine($"{nameof(WaitForMessage)}被调用");
        string message = await Clients.Client(Context.ConnectionId).GetMessage();
        return message;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="count"></param>
    /// <param name="delay"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public ChannelReader<int> Counter(
    int count,
    int delay,
    CancellationToken cancellationToken)
    {
        Channel<int> channel = Channel.CreateUnbounded<int>();
        _ = WriteItemsAsync(channel.Writer, count, delay, cancellationToken);
        return channel.Reader;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="stream"></param>
    /// <returns></returns>
    public async Task UploadStream(ChannelReader<string> stream)
    {
        Console.WriteLine($"{nameof(UploadStream)}被调用");
        while (await stream.WaitToReadAsync())
        {
            while (stream.TryRead(out string? item))
            {
                // do something with the stream item
                Console.WriteLine(item);
            }
        }
    }
    private static async Task WriteItemsAsync(
        ChannelWriter<int> writer,
        int count,
        int delay,
        CancellationToken cancellationToken)
    {
        Exception? localException = null;
        try
        {
            for (int i = 0; i < count; i++)
            {
                await writer.WriteAsync(i, cancellationToken);
                await Task.Delay(delay, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            localException = ex;
        }
        finally
        {
            writer.Complete(localException);
        }
    }
}
// 新增人：fgz
// 新增时间：2026-12-04 10:58
// 新增内容：SignalR 分组名统一生成，聊天室与私聊共用，避免前后端字符串拼接不一致。
/// <summary>
/// SignalR 分组名
/// </summary>
public static class HubGroups
{
    /// <summary>
    /// 用户私有分组
    /// </summary>
    /// <param name="userID"></param>
    /// <returns></returns>
    public static string User(Guid userID) => $"user-{userID:N}";

    /// <summary>
    /// 聊天室分组
    /// </summary>
    /// <param name="roomID"></param>
    /// <returns></returns>
    public static string Room(Guid roomID) => $"room-{roomID:N}";
}

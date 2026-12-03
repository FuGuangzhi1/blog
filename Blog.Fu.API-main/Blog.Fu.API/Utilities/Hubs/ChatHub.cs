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
    public override Task OnConnectedAsync()
    {
        Console.WriteLine("连接成功");
        return base.OnConnectedAsync();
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
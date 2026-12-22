using Blog.Fu.API.Services;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/newsletter")]
public sealed class NewsletterApiController(NewsletterService service) : ControllerBase
{
    /// <summary>
    /// 订阅新文章邮件通知
    /// </summary>
    [Anonymity]
    [Throttle(10, 10)]
    [HttpPost("subscribe")]
    public Task<IActionResult> SubscribeAsync([FromBody] NewsletterSubscribeDto dto) => service.SubscribeAsync(dto);

    /// <summary>
    /// 退订新文章邮件通知
    /// </summary>
    [Anonymity]
    [HttpGet("unsubscribe")]
    public Task<IActionResult> UnsubscribeAsync(string? token) => service.UnsubscribeAsync(token);

    /// <summary>
    /// 获取订阅者列表
    /// </summary>
    [Role("主角")]
    [HttpGet("getSubscriberList")]
    public Task<IActionResult> GetSubscriberListAsync(int page = 1, int size = 20) => service.GetSubscriberListAsync(page, size);

    /// <summary>
    /// 删除订阅者
    /// </summary>
    [Role("主角")]
    [HttpDelete("removeSubscriber")]
    public Task<IActionResult> RemoveSubscriberAsync(Guid id) => service.RemoveSubscriberAsync(id);
}

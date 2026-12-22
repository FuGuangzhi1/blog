using Blog.Fu.API.Services.AI;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/aiContent")]
public sealed class AiContentApiController(AiContentService service) : ControllerBase
{
    /// <summary>
    /// AI 生成文章摘要、SEO 描述或标签建议
    /// </summary>
    [Throttle(20, 10)]
    [HttpPost("generate")]
    public Task<IActionResult> GenerateAsync([FromBody] AiContentRequestDto request, CancellationToken cancellationToken)
        => service.GenerateAsync(request, cancellationToken);
}

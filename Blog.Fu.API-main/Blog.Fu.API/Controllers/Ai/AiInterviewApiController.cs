using Blog.Fu.API.Services.AI;
using Blog.Fu.Entities.DtoModels.Ai;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/aiInterview")]
[Role("主角")]
public sealed class AiInterviewApiController(AiInterviewService service) : ControllerBase
{
    /// <summary>
    /// AI 生成面试题
    /// </summary>
    [Throttle(20, 10)]
    [HttpPost("generateQuestion")]
    public Task<IActionResult> GenerateQuestionAsync([FromBody] AiInterviewGenerateRequestDto request,
        CancellationToken cancellationToken)
        => service.GenerateQuestionAsync(request, cancellationToken);

    /// <summary>
    /// AI 评估面试回答
    /// </summary>
    [Throttle(20, 10)]
    [HttpPost("evaluateAnswer")]
    public Task<IActionResult> EvaluateAnswerAsync([FromBody] AiInterviewEvaluateRequestDto request,
        CancellationToken cancellationToken)
        => service.EvaluateAnswerAsync(request, cancellationToken);
}

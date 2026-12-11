using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/answer")]
[Role("主角")]
public sealed class AnswerApiController(AnswerService service) : BaseAutoApiController<Answer>(service)
{
/// <summary>
/// 获取答案按考试题目ID
/// </summary>
[HttpGet("getAnswerByExamQuestionID")]
public Task<IActionResult> GetAnswerByExamQuestionID(Guid examQuestionID) => service.GetAnswerByExamQuestionID(examQuestionID);

}

using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/examQuestion")]
[Role("主角")]
public sealed class ExamQuestionApiController(ExamQuestionService service) : BaseAutoApiController<ExamQuestion>(service)
{
/// <summary>
/// 获取考试题目按题目题库ID
/// </summary>
[HttpGet("getExamQuestionByQuestionLibraryID")]
public Task<IActionResult> GetExamQuestionByQuestionLibraryID(Guid questionLibraryID) => service.GetExamQuestionByQuestionLibraryID(questionLibraryID);

}

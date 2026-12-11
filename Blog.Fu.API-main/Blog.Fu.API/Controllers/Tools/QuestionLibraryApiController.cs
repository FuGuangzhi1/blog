using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/questionLibrary")]
[Role("主角")]
public sealed class QuestionLibraryApiController(QuestionLibraryService service) : BaseAutoApiController<QuestionLibrary>(service)
{
/// <summary>
/// 获取考试题目And答案按题目题库D
/// </summary>
[HttpGet("getExamQuestionAndAnswerByQuestionLibraryD")]
public Task<IActionResult> GetExamQuestionAndAnswerByQuestionLibraryD(Guid questionLibraryD) => service.GetExamQuestionAndAnswerByQuestionLibraryD(questionLibraryD);

}

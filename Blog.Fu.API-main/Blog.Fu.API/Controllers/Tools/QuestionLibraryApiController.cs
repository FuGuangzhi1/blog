using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/questionLibrary")]
[Role("主角")]
public sealed class QuestionLibraryApiController(QuestionLibraryService service) : BaseAutoApiController<QuestionLibrary>(service)
{
[HttpGet("getExamQuestionAndAnswerByQuestionLibraryD")]
public Task<IActionResult> GetExamQuestionAndAnswerByQuestionLibraryD(Guid questionLibraryD) => service.GetExamQuestionAndAnswerByQuestionLibraryD(questionLibraryD);

}
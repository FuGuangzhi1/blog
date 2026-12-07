using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/examQuestion")]
[Role("主角")]
public sealed class ExamQuestionApiController(ExamQuestionService service) : BaseAutoApiController<ExamQuestion>(service)
{
[HttpGet("getExamQuestionByQuestionLibraryID")]
public Task<IActionResult> GetExamQuestionByQuestionLibraryID(Guid questionLibraryID) => service.GetExamQuestionByQuestionLibraryID(questionLibraryID);

}
using Blog.Fu.Entities.DomainModels.Log;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/diaryRecord")]
[Role("主角")]
public sealed class DiaryRecordApiController(DiaryRecordService service) : BaseAutoApiController<DiaryRecord>(service)
{
}
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/diary")]
public sealed class DiaryApiController(DiaryService service) : ControllerBase
{
[Anonymity]
[HttpGet("getDiaryList")]
public Task<IActionResult> GetDiaryListAsync(int page = 1, int size = 10,
        string? keyword = null, string? mood = null, string? weather = null,
        int? year = null, int? month = null) => service.GetDiaryListAsync(page, size, keyword, mood, weather, year, month);

[Anonymity]
[HttpGet("getDiaryDetail")]
public Task<IActionResult> GetDiaryDetailAsync(Guid id) => service.GetDiaryDetailAsync(id);

[Anonymity]
[HttpGet("getDiaryArchive")]
public Task<IActionResult> GetDiaryArchiveAsync() => service.GetDiaryArchiveAsync();

[Anonymity]
[HttpGet("getDiaryOptions")]
public Task<IActionResult> GetDiaryOptionsAsync() => service.GetDiaryOptionsAsync();

[Anonymity]
[HttpGet("getRandomDiary")]
public Task<IActionResult> GetRandomDiaryAsync() => service.GetRandomDiaryAsync();

[Role("主角")]
[HttpPost("addDiary")]
public Task<IActionResult> AddDiaryAsync([FromBody]DiarySaveDto dto) => service.AddDiaryAsync(dto);

[Role("主角")]
[HttpPut("editDiary")]
public Task<IActionResult> EditDiaryAsync([FromBody]DiarySaveDto dto) => service.EditDiaryAsync(dto);

[Role("主角")]
[HttpDelete("removeDiary")]
public Task<IActionResult> RemoveDiaryAsync(Guid id) => service.RemoveDiaryAsync(id);

[Role("主角")]
[HttpGet("getDeletedDiaryList")]
public Task<IActionResult> GetDeletedDiaryListAsync(int page = 1, int size = 20) => service.GetDeletedDiaryListAsync(page, size);

[Role("主角")]
[HttpPut("restoreDiary")]
public Task<IActionResult> RestoreDiaryAsync(Guid id) => service.RestoreDiaryAsync(id);

}
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/diary")]
public sealed class DiaryApiController(DiaryService service) : ControllerBase
{
/// <summary>
/// 获取日记列表
/// </summary>
[Anonymity]
[HttpGet("getDiaryList")]
public Task<IActionResult> GetDiaryListAsync(int page = 1, int size = 10,
        string? keyword = null, string? mood = null, string? weather = null,
        int? year = null, int? month = null) => service.GetDiaryListAsync(page, size, keyword, mood, weather, year, month);

/// <summary>
/// 获取日记详情
/// </summary>
[Anonymity]
[HttpGet("getDiaryDetail")]
public Task<IActionResult> GetDiaryDetailAsync(Guid id) => service.GetDiaryDetailAsync(id);

/// <summary>
/// 获取日记归档
/// </summary>
[Anonymity]
[HttpGet("getDiaryArchive")]
public Task<IActionResult> GetDiaryArchiveAsync() => service.GetDiaryArchiveAsync();

/// <summary>
/// 获取日记筛选项
/// </summary>
[Anonymity]
[HttpGet("getDiaryOptions")]
public Task<IActionResult> GetDiaryOptionsAsync() => service.GetDiaryOptionsAsync();

/// <summary>
/// 获取随机日记
/// </summary>
[Anonymity]
[HttpGet("getRandomDiary")]
public Task<IActionResult> GetRandomDiaryAsync() => service.GetRandomDiaryAsync();

/// <summary>
/// 新增日记
/// </summary>
[Role("主角")]
[HttpPost("addDiary")]
public Task<IActionResult> AddDiaryAsync([FromBody]DiarySaveDto dto) => service.AddDiaryAsync(dto);

/// <summary>
/// 修改日记
/// </summary>
[Role("主角")]
[HttpPut("editDiary")]
public Task<IActionResult> EditDiaryAsync([FromBody]DiarySaveDto dto) => service.EditDiaryAsync(dto);

/// <summary>
/// 删除日记
/// </summary>
[Role("主角")]
[HttpDelete("removeDiary")]
public Task<IActionResult> RemoveDiaryAsync(Guid id) => service.RemoveDiaryAsync(id);

/// <summary>
/// 获取已删除日记
/// </summary>
[Role("主角")]
[HttpGet("getDeletedDiaryList")]
public Task<IActionResult> GetDeletedDiaryListAsync(int page = 1, int size = 20) => service.GetDeletedDiaryListAsync(page, size);

/// <summary>
/// 恢复日记
/// </summary>
[Role("主角")]
[HttpPut("restoreDiary")]
public Task<IActionResult> RestoreDiaryAsync(Guid id) => service.RestoreDiaryAsync(id);

}

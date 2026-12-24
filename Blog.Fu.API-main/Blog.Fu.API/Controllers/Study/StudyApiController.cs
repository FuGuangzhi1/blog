using Blog.Fu.API.Services.Study;
using Blog.Fu.Entities.DtoModels.Study;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/study")]
[Role("主角")]
public sealed class StudyApiController(StudyService service) : ControllerBase
{
    /// <summary>
    /// 获取题库列表
    /// </summary>
    [HttpGet("getLibraryList")]
    public Task<IActionResult> GetLibraryListAsync() => service.GetLibraryListAsync();

    /// <summary>
    /// 新增/编辑题库
    /// </summary>
    [HttpPost("saveLibrary")]
    public Task<IActionResult> SaveLibraryAsync([FromBody] StudyLibrarySaveDto dto) => service.SaveLibraryAsync(dto);

    /// <summary>
    /// 删除题库
    /// </summary>
    [HttpDelete("removeLibrary")]
    public Task<IActionResult> RemoveLibraryAsync(Guid id) => service.RemoveLibraryAsync(id);

    /// <summary>
    /// 获取题目列表
    /// </summary>
    [HttpGet("getQuestionList")]
    public Task<IActionResult> GetQuestionListAsync(Guid? libraryId = null, string? keyword = null,
        int? difficulty = null, int page = 1, int size = 100)
        => service.GetQuestionListAsync(libraryId, keyword, difficulty, page, size);

    /// <summary>
    /// 新增/编辑题目
    /// </summary>
    [HttpPost("saveQuestion")]
    public Task<IActionResult> SaveQuestionAsync([FromBody] StudyQuestionSaveDto dto) => service.SaveQuestionAsync(dto);

    /// <summary>
    /// 删除题目
    /// </summary>
    [HttpDelete("removeQuestion")]
    public Task<IActionResult> RemoveQuestionAsync(Guid id) => service.RemoveQuestionAsync(id);

    /// <summary>
    /// 获取练习题目
    /// </summary>
    [HttpGet("getPracticeQuestions")]
    public Task<IActionResult> GetPracticeQuestionsAsync(Guid? libraryId = null, string? mode = "random", int size = 10)
        => service.GetPracticeQuestionsAsync(libraryId, mode, size);

    /// <summary>
    /// 提交作答
    /// </summary>
    [HttpPost("submitAnswer")]
    public Task<IActionResult> SubmitAnswerAsync([FromBody] StudyAnswerSubmitDto dto) => service.SubmitAnswerAsync(dto);

    /// <summary>
    /// 获取错题本
    /// </summary>
    [HttpGet("getWrongBook")]
    public Task<IActionResult> GetWrongBookAsync(Guid? libraryId = null) => service.GetWrongBookAsync(libraryId);

    /// <summary>
    /// 获取学习统计
    /// </summary>
    [HttpGet("getStats")]
    public Task<IActionResult> GetStatsAsync(int days = 14) => service.GetStatsAsync(days);
}

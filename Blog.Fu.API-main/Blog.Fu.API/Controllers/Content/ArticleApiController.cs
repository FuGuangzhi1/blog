using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/article")]
public sealed class ArticleApiController(ArticleService service) : ControllerBase
{
/// <summary>
/// 获取文章列表
/// </summary>
[Anonymity]
[HttpGet("getArticleList")]
public Task<IActionResult> GetArticleListAsync(int page = 1, int size = 10,
        Guid? typeId = null, string? keyword = null, int? year = null, int? month = null,
        Guid? authorId = null) => service.GetArticleListAsync(page, size, typeId, keyword, year, month, authorId);

/// <summary>
/// 获取文章详情
/// </summary>
[Anonymity]
[HttpGet("getArticleDetail")]
public Task<IActionResult> GetArticleDetailAsync(Guid id, bool increaseHeat = true) => service.GetArticleDetailAsync(id, increaseHeat);

/// <summary>
/// 获取文章类型
/// </summary>
[Anonymity]
[HttpGet("getArticleTypes")]
public Task<IActionResult> GetArticleTypesAsync() => service.GetArticleTypesAsync();

/// <summary>
/// 获取热门文章
/// </summary>
[Anonymity]
[HttpGet("getHotArticleList")]
public Task<IActionResult> GetHotArticleListAsync(int size = 10) => service.GetHotArticleListAsync(size);

/// <summary>
/// 获取文章归档
/// </summary>
[Anonymity]
[HttpGet("getArticleArchive")]
public Task<IActionResult> GetArticleArchiveAsync() => service.GetArticleArchiveAsync();

/// <summary>
/// 获取上一篇/下一篇
/// </summary>
[Anonymity]
[HttpGet("getAdjacentArticle")]
public Task<IActionResult> GetAdjacentArticleAsync(Guid id) => service.GetAdjacentArticleAsync(id);

/// <summary>
/// 获取相关文章
/// </summary>
[Anonymity]
[HttpGet("getRelatedArticleList")]
public Task<IActionResult> GetRelatedArticleListAsync(Guid id, int size = 5) => service.GetRelatedArticleListAsync(id, size);

/// <summary>
/// 新增文章
/// </summary>
[HttpPost("addArticle")]
public Task<IActionResult> AddArticleAsync([FromBody]ArticleSaveDto dto) => service.AddArticleAsync(dto);

/// <summary>
/// 修改文章
/// </summary>
[HttpPut("editArticle")]
public Task<IActionResult> EditArticleAsync([FromBody]ArticleSaveDto dto) => service.EditArticleAsync(dto);

/// <summary>
/// 删除文章
/// </summary>
[HttpDelete("removeArticle")]
public Task<IActionResult> RemoveArticleAsync(Guid id) => service.RemoveArticleAsync(id);

/// <summary>
/// 获取已删除文章
/// </summary>
[Role("主角")]
[HttpGet("getDeletedArticleList")]
public Task<IActionResult> GetDeletedArticleListAsync(int page = 1, int size = 20, string? keyword = null) => service.GetDeletedArticleListAsync(page, size, keyword);

/// <summary>
/// 恢复文章
/// </summary>
[Role("主角")]
[HttpPut("restoreArticle")]
public Task<IActionResult> RestoreArticleAsync(Guid id) => service.RestoreArticleAsync(id);

}

using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.API.Services.API;

namespace Blog.Fu.API.Controllers;

[Controller]
[Route("api/article")]
public sealed class ArticleApiController(ArticleService service) : ControllerBase
{
[Anonymity]
[HttpGet("getArticleList")]
public Task<IActionResult> GetArticleListAsync(int page = 1, int size = 10,
        Guid? typeId = null, string? keyword = null, int? year = null, int? month = null,
        Guid? authorId = null) => service.GetArticleListAsync(page, size, typeId, keyword, year, month, authorId);

[Anonymity]
[HttpGet("getArticleDetail")]
public Task<IActionResult> GetArticleDetailAsync(Guid id, bool increaseHeat = true) => service.GetArticleDetailAsync(id, increaseHeat);

[Anonymity]
[HttpGet("getArticleTypes")]
public Task<IActionResult> GetArticleTypesAsync() => service.GetArticleTypesAsync();

[Anonymity]
[HttpGet("getHotArticleList")]
public Task<IActionResult> GetHotArticleListAsync(int size = 10) => service.GetHotArticleListAsync(size);

[Anonymity]
[HttpGet("getArticleArchive")]
public Task<IActionResult> GetArticleArchiveAsync() => service.GetArticleArchiveAsync();

[Anonymity]
[HttpGet("getAdjacentArticle")]
public Task<IActionResult> GetAdjacentArticleAsync(Guid id) => service.GetAdjacentArticleAsync(id);

[Anonymity]
[HttpGet("getRelatedArticleList")]
public Task<IActionResult> GetRelatedArticleListAsync(Guid id, int size = 5) => service.GetRelatedArticleListAsync(id, size);

[HttpPost("addArticle")]
public Task<IActionResult> AddArticleAsync([FromBody]ArticleSaveDto dto) => service.AddArticleAsync(dto);

[HttpPut("editArticle")]
public Task<IActionResult> EditArticleAsync([FromBody]ArticleSaveDto dto) => service.EditArticleAsync(dto);

[HttpDelete("removeArticle")]
public Task<IActionResult> RemoveArticleAsync(Guid id) => service.RemoveArticleAsync(id);

[Role("主角")]
[HttpGet("getDeletedArticleList")]
public Task<IActionResult> GetDeletedArticleListAsync(int page = 1, int size = 20, string? keyword = null) => service.GetDeletedArticleListAsync(page, size, keyword);

[Role("主角")]
[HttpPut("restoreArticle")]
public Task<IActionResult> RestoreArticleAsync(Guid id) => service.RestoreArticleAsync(id);

}
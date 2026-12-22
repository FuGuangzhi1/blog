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
        Guid? authorId = null, Guid? tagId = null, int? status = null)
    => service.GetArticleListAsync(page, size, typeId, keyword, year, month, authorId, tagId, status);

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

// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：文章互动（点赞/收藏/阅读历史/进度）、Markdown 导入导出接口。
/// <summary>
/// 切换点赞状态
/// </summary>
[Anonymity]
[HttpPost("toggleLike")]
public Task<IActionResult> ToggleLikeAsync(Guid articleId) => service.ToggleLikeAsync(articleId);

/// <summary>
/// 切换收藏状态
/// </summary>
[Anonymity]
[HttpPost("toggleFavorite")]
public Task<IActionResult> ToggleFavoriteAsync(Guid articleId) => service.ToggleFavoriteAsync(articleId);

/// <summary>
/// 获取我的收藏列表
/// </summary>
[Anonymity]
[HttpGet("getFavoriteArticleList")]
public Task<IActionResult> GetFavoriteArticleListAsync(int page = 1, int size = 10) => service.GetFavoriteArticleListAsync(page, size);

/// <summary>
/// 获取我的阅读历史
/// </summary>
[Anonymity]
[HttpGet("getReadingHistory")]
public Task<IActionResult> GetReadingHistoryAsync(int page = 1, int size = 20) => service.GetReadingHistoryAsync(page, size);

/// <summary>
/// 保存阅读进度
/// </summary>
[Anonymity]
[HttpPost("saveReadingProgress")]
public Task<IActionResult> SaveReadingProgressAsync([FromBody]ReadingProgressDto dto) => service.SaveReadingProgressAsync(dto);

/// <summary>
/// 删除一条阅读历史
/// </summary>
[Anonymity]
[HttpDelete("removeReadingHistory")]
public Task<IActionResult> RemoveReadingHistoryAsync(Guid articleId) => service.RemoveReadingHistoryAsync(articleId);

/// <summary>
/// 导出文章 Markdown
/// </summary>
[Anonymity]
[HttpGet("exportMarkdown")]
public Task<IActionResult> ExportArticleMarkdownAsync(Guid id) => service.ExportArticleMarkdownAsync(id);

/// <summary>
/// 导入 Markdown 为文章
/// </summary>
[Anonymity]
[HttpPost("importMarkdown")]
public Task<IActionResult> ImportArticleMarkdownAsync([FromBody]ArticleImportDto dto) => service.ImportArticleMarkdownAsync(dto);

}

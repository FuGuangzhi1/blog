using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services;
[NonController]
// 修改人：fgz
// 修改时间：2026-12-08 11:15
// 修改内容：移除本类上不会执行的 MVC 过滤器特性（Role/Anonymity/Throttle/FileSize/FileFormat）：
//           这些特性只对控制器 Action 生效，标在 [NonController] 服务/SystemController 上无效，
//           实际鉴权与限流由对应 *ApiController 上的特性承担。

// 新增人：fgz
// 新增时间：2026-12-04 10:32
// 新增内容：站内全局搜索。文章、日记、评论统一按关键字检索，返回同一结构的结果列表。
// 修改人：fgz
// 修改时间：2026-12-05 15:30
// 修改内容：1) 三类结果改为 UNION ALL 后在数据库端分页，去掉 Take(200) 截断与内存分页；
//           2) 关键字限制 50 字符，并加 IP 维度限流，降低匿名接口被刷的风险。
/// <summary>
/// 全局搜索服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class SearchService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 全局搜索（公开）
    /// </summary>
    /// <param name="keyword">关键字</param>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <returns></returns>
    public async Task<IActionResult> QueryGlobalSearchAsync(string? keyword, int page = 1, int size = 10)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Error(message: "搜索关键字不能为空", state: 400);
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);
        string key = keyword.Trim();
        if (key.Length > 50)
        {
            return Error(message: "搜索关键字不能超过 50 个字符", state: 400);
        }

        // 修改人：fgz
        // 修改时间：2026-12-21 17:45
        // 修改内容：文章搜索仅匹配已发布文章，并支持按标签名命中；评论搜索排除待审核/已拒绝评论。
        DateTime now = DateTime.Now;
        IQueryable<SearchItemDto> articles = dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && x.Status == ArticleStatus.Published
                && (x.PublishTime == null || x.PublishTime <= now)
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))
                    || dBContext.ArticleTags.Any(at => at.ArticleID == x.ID
                        && dBContext.Tags.Any(t => t.ID == at.TagID && t.Name != null && t.Name.Contains(key)))))
            .Select(x => new SearchItemDto
            {
                Type = "article",
                ID = x.ID,
                Title = x.Title,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            });

        IQueryable<SearchItemDto> diaries = dBContext.Diaries
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))))
            .Select(x => new SearchItemDto
            {
                Type = "diary",
                ID = x.ID,
                Title = x.Title,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            });

        IQueryable<SearchItemDto> comments = dBContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.Status == CommentStatus.Approved
                && x.CommentContent != null && x.CommentContent.Contains(key))
            .Select(x => new SearchItemDto
            {
                Type = "comment",
                ID = x.ID,
                Title = "评论",
                Summary = x.CommentContent == null ? null : x.CommentContent.Substring(0, 300),
                CreateTime = x.CreateTime
            });

        IQueryable<SearchItemDto> query = articles.Concat(diaries).Concat(comments);
        long total = await query.LongCountAsync();
        List<SearchItemDto> items = await query
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return Success(data: new SearchResultDto
        {
            Keyword = key,
            Total = total,
            Items = items
        }, total: total);
    }
}

using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;

// 新增人：fgz
// 新增时间：2026-12-04 10:32
// 新增内容：站内全局搜索。文章、日记、评论统一按关键字检索，返回同一结构的结果列表。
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
    [Anonymity]
    public async Task<IActionResult> QueryGlobalSearchAsync(string? keyword, int page = 1, int size = 10)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return Error(message: "搜索关键字不能为空", state: 400);
        }

        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 50);
        string key = keyword.Trim();
        int takePerType = Math.Min(page * size, 200);

        int articleTotal = await dBContext.Articles
            .CountAsync(x => !x.IsDeleted
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))));
        int diaryTotal = await dBContext.Diarys
            .CountAsync(x => !x.IsDeleted
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))));
        int commentTotal = await dBContext.Comments
            .CountAsync(x => !x.IsDeleted && x.CommentContent != null && x.CommentContent.Contains(key));

        List<SearchItemDto> items = [];

        items.AddRange(await dBContext.Articles
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))))
            .OrderByDescending(x => x.CreateTime)
            .Take(takePerType)
            .Select(x => new SearchItemDto
            {
                Type = "article",
                ID = x.ID!.Value,
                Title = x.Title,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync());

        items.AddRange(await dBContext.Diarys
            .AsNoTracking()
            .Where(x => !x.IsDeleted
                && ((x.Title != null && x.Title.Contains(key))
                    || (x.Content != null && x.Content.Contains(key))))
            .OrderByDescending(x => x.CreateTime)
            .Take(takePerType)
            .Select(x => new SearchItemDto
            {
                Type = "diary",
                ID = x.ID!.Value,
                Title = x.Title,
                Summary = x.Content == null ? null : x.Content.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync());

        items.AddRange(await dBContext.Comments
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CommentContent != null && x.CommentContent.Contains(key))
            .OrderByDescending(x => x.CreateTime)
            .Take(takePerType)
            .Select(x => new SearchItemDto
            {
                Type = "comment",
                ID = x.ID!.Value,
                Title = "评论",
                Summary = x.CommentContent == null ? null : x.CommentContent.Substring(0, 300),
                CreateTime = x.CreateTime
            })
            .ToListAsync());

        List<SearchItemDto> pagedItems = items
            .OrderByDescending(x => x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .ToList();

        return Succee(data: new SearchResultDto
        {
            Keyword = key,
            Total = articleTotal + diaryTotal + commentTotal,
            Items = pagedItems
        }, total: articleTotal + diaryTotal + commentTotal);
    }
}

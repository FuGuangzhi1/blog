using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DtoModels.Blog;

namespace Blog.Fu.API.Services.API;

public sealed partial class ArticleService
{


    // 新增人：fgz
    // 新增时间：2026-12-04 11:20
    // 新增内容：文章回收站。软删除的文章可以分页查看并恢复，避免误删后只能改库。
    /// <summary>
    /// 已删除文章列表（管理员，回收站）
    /// </summary>
    /// <param name="page">页码</param>
    /// <param name="size">每页数量</param>
    /// <param name="keyword">标题关键字</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> GetDeletedArticleListAsync(int page = 1, int size = 20, string? keyword = null)
    {
        page = Math.Max(1, page);
        size = Math.Clamp(size, 1, 100);

        IQueryable<Article> query = dBContext.Articles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            string key = keyword.Trim();
            query = query.Where(x => x.Title != null && x.Title.Contains(key));
        }

        int total = await query.CountAsync();
        List<ArticleListDto> items = await query
            .OrderByDescending(x => x.UpdateTime ?? x.CreateTime)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(ArticleListProjection)
            .ToListAsync();

        await FillArticleListExtraAsync(items);
        return Succee(data: new { total, items }, total: total);
    }

}
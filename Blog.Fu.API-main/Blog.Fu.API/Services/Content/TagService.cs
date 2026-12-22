using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：标签服务。提供公开标签云（含已发布文章数量）与管理员标签增删改查。
/// <summary>
/// 标签服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class TagService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 公开标签列表（含已发布文章数量）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetTagListAsync()
    {
        DateTime now = DateTime.Now;
        List<Tag> tags = await dBContext.Tags
            .AsNoTracking()
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Name)
            .ToListAsync();
        var counts = await (
            from articleTag in dBContext.ArticleTags.AsNoTracking()
            join article in dBContext.Articles.AsNoTracking() on articleTag.ArticleID equals article.ID
            where !article.IsDeleted
                && article.Status == ArticleStatus.Published
                && (article.PublishTime == null || article.PublishTime <= now)
            group articleTag by articleTag.TagID into grouped
            select new { TagID = grouped.Key, Count = grouped.Count() }).ToListAsync();
        Dictionary<Guid, int> countMap = counts.ToDictionary(x => x.TagID, x => x.Count);
        List<TagDto> items = tags.Select(tag => ToDto(tag, countMap.GetValueOrDefault(tag.ID))).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 后台标签列表（含全部未删除文章数量）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> GetAllTagListAsync()
    {
        List<Tag> tags = await dBContext.Tags
            .AsNoTracking()
            .OrderBy(x => x.Sort)
            .ThenBy(x => x.Name)
            .ToListAsync();
        var counts = await (
            from articleTag in dBContext.ArticleTags.AsNoTracking()
            join article in dBContext.Articles.AsNoTracking() on articleTag.ArticleID equals article.ID
            where !article.IsDeleted
            group articleTag by articleTag.TagID into grouped
            select new { TagID = grouped.Key, Count = grouped.Count() }).ToListAsync();
        Dictionary<Guid, int> countMap = counts.ToDictionary(x => x.TagID, x => x.Count);
        List<TagDto> items = tags.Select(tag => ToDto(tag, countMap.GetValueOrDefault(tag.ID))).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增标签
    /// </summary>
    /// <param name="dto">标签名称、颜色与排序</param>
    [Role("主角")]
    public async Task<IActionResult> AddTagAsync(TagSaveDto dto)
    {
        string? name = NormalizeText(dto.Name, 50);
        if (name is null)
        {
            return Error(message: "标签名称不能为空", state: 400);
        }

        List<Tag> existing = await dBContext.Tags.AsNoTracking().ToListAsync();
        if (existing.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            return Error(message: "标签名称已存在", state: 400);
        }

        Tag tag = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Name = name,
            Color = NormalizeText(dto.Color, 20),
            Sort = dto.Sort
        };
        tag.InitDomainEntity();
        _ = await dBContext.Tags.AddAsync(tag);
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "添加成功", data: new { id = tag.ID });
    }

    /// <summary>
    /// 修改标签
    /// </summary>
    /// <param name="dto">标签 ID 与修改内容</param>
    [Role("主角")]
    public async Task<IActionResult> EditTagAsync(TagSaveDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "标签 ID 不能为空", state: 400);
        }
        string? name = NormalizeText(dto.Name, 50);
        if (name is null)
        {
            return Error(message: "标签名称不能为空", state: 400);
        }

        Tag? tag = await dBContext.Tags.AsTracking().FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (tag is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }

        List<Tag> existing = await dBContext.Tags.AsNoTracking().Where(x => x.ID != tag.ID).ToListAsync();
        if (existing.Any(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            return Error(message: "标签名称已存在", state: 400);
        }

        tag.Name = name;
        tag.Color = NormalizeText(dto.Color, 20);
        tag.Sort = dto.Sort;
        tag.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id = tag.ID });
    }

    /// <summary>
    /// 删除标签（软删除，同时解除文章关联）
    /// </summary>
    /// <param name="id">标签 ID</param>
    [Role("主角")]
    public async Task<IActionResult> RemoveTagAsync(Guid id)
    {
        Tag? tag = await dBContext.Tags.AsTracking().FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (tag is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        tag.IsDeleted = true;
        tag.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        _ = await dBContext.ArticleTags
            .IgnoreQueryFilters()
            .Where(x => x.TagID == id)
            .ExecuteDeleteAsync();
        return Success(message: "删除成功", data: new { id });
    }

    private static TagDto ToDto(Tag tag, int articleCount)
    {
        return new TagDto
        {
            ID = tag.ID,
            Name = tag.Name,
            Color = tag.Color,
            Sort = tag.Sort,
            ArticleCount = articleCount,
            CreateTime = tag.CreateTime
        };
    }

    private static string? NormalizeText(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string text = value.Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }
}

using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-21 17:45
// 新增内容：友情链接服务。前台公开读取可见链接，后台管理员维护增删改查。
/// <summary>
/// 友情链接服务
/// </summary>
/// <param name="dBContext"></param>
public sealed class FriendLinkService(BlogDBContext dBContext) : IAutoApi
{
    /// <summary>
    /// 公开友情链接列表（仅可见项）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetFriendLinkListAsync()
    {
        List<FriendLink> links = await dBContext.FriendLinks
            .AsNoTracking()
            .Where(x => x.IsVisible)
            .OrderBy(x => x.Sort)
            .ThenByDescending(x => x.CreateTime)
            .ToListAsync();
        List<FriendLinkDto> items = links.Select(ToDto).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 后台友情链接列表（含隐藏项）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> GetAllFriendLinkListAsync()
    {
        List<FriendLink> links = await dBContext.FriendLinks
            .AsNoTracking()
            .OrderBy(x => x.Sort)
            .ThenByDescending(x => x.CreateTime)
            .ToListAsync();
        List<FriendLinkDto> items = links.Select(ToDto).ToList();
        return Success(data: items, total: items.Count);
    }

    /// <summary>
    /// 新增友情链接
    /// </summary>
    /// <param name="dto">站点名称、地址、简介、头像与排序</param>
    [Role("主角")]
    public async Task<IActionResult> AddFriendLinkAsync(FriendLinkDto dto)
    {
        if (!Validate(dto, out string error))
        {
            return Error(message: error, state: 400);
        }

        FriendLink link = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Name = dto.Name!.Trim(),
            Url = dto.Url!.Trim(),
            Description = Normalize(dto.Description, 500),
            AvatarUrl = Normalize(dto.AvatarUrl, 500),
            Sort = dto.Sort,
            IsVisible = dto.IsVisible
        };
        link.InitDomainEntity();
        _ = await dBContext.FriendLinks.AddAsync(link);
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "添加成功", data: new { id = link.ID });
    }

    /// <summary>
    /// 修改友情链接
    /// </summary>
    /// <param name="dto">链接 ID 与修改内容</param>
    [Role("主角")]
    public async Task<IActionResult> EditFriendLinkAsync(FriendLinkDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "友链 ID 不能为空", state: 400);
        }
        if (!Validate(dto, out string error))
        {
            return Error(message: error, state: 400);
        }

        FriendLink? link = await dBContext.FriendLinks
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (link is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }

        link.Name = dto.Name!.Trim();
        link.Url = dto.Url!.Trim();
        link.Description = Normalize(dto.Description, 500);
        link.AvatarUrl = Normalize(dto.AvatarUrl, 500);
        link.Sort = dto.Sort;
        link.IsVisible = dto.IsVisible;
        link.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "修改成功", data: new { id = link.ID });
    }

    /// <summary>
    /// 删除友情链接（软删除）
    /// </summary>
    /// <param name="id">链接 ID</param>
    [Role("主角")]
    public async Task<IActionResult> RemoveFriendLinkAsync(Guid id)
    {
        FriendLink? link = await dBContext.FriendLinks
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (link is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id });
        }

        link.IsDeleted = true;
        link.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id });
    }

    private static bool Validate(FriendLinkDto dto, out string error)
    {
        error = string.Empty;
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            error = "站点名称不能为空";
            return false;
        }
        if (dto.Name.Trim().Length > 100)
        {
            error = "站点名称不能超过 100 个字符";
            return false;
        }
        if (!IsSafeLink(dto.Url, allowRelative: false))
        {
            error = "链接地址必须是 http/https 开头的有效地址";
            return false;
        }
        if (!string.IsNullOrWhiteSpace(dto.AvatarUrl) && !IsSafeLink(dto.AvatarUrl, allowRelative: true))
        {
            error = "头像地址必须是 http/https 开头的有效地址";
            return false;
        }
        return true;
    }

    private static bool IsSafeLink(string? value, bool allowRelative)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }
        string text = value.Trim();
        if (text.Length > 500)
        {
            return false;
        }
        if (allowRelative && text.StartsWith('/') && !text.StartsWith("//", StringComparison.Ordinal))
        {
            return true;
        }
        return Uri.TryCreate(text, UriKind.Absolute, out Uri? uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
    }

    private static FriendLinkDto ToDto(FriendLink link)
    {
        return new FriendLinkDto
        {
            ID = link.ID,
            Name = link.Name,
            Url = link.Url,
            Description = link.Description,
            AvatarUrl = link.AvatarUrl,
            Sort = link.Sort,
            IsVisible = link.IsVisible,
            CreateTime = link.CreateTime
        };
    }

    private static string? Normalize(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }
        string text = value.Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }
}

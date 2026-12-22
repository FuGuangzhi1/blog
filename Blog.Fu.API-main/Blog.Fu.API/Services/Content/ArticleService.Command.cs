using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefaultDataConfig;

namespace Blog.Fu.API.Services;

public sealed partial class ArticleService
{

    /// <summary>
    /// 新增文章（登录用户，作者为当前用户）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：原来只有“主角”能发文，普通登录用户在创作中心会被 403。改为登录即可发文，
    //           作者取当前用户；编辑/删除再按作者或管理员校验。
    // 修改人：fgz
    // 修改时间：2026-12-21 17:45
    // 修改内容：支持草稿/定时发布/置顶/摘要/SEO 描述与标签同步；首次发布时通知邮件订阅者。
    public async Task<IActionResult> AddArticleAsync(ArticleSaveDto dto)
    {
        Guid userId = GetCurrentUserID();
        if (userId == Guid.Empty)
        {
            return Error(message: "请先登录", state: 401);
        }
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Error(message: "文章标题不能为空", state: 400);
        }
        if (!TryParseStatus(dto.Status, ArticleStatus.Published, out ArticleStatus status))
        {
            return Error(message: "文章状态不正确", state: 400);
        }

        Guid typeId = await this.ResolveArticleTypeIdAsync(dto.ArticleTypeID);
        if (typeId == Guid.Empty)
        {
            return Error(message: "请选择文章类型", state: 400);
        }

        DateTime? publishTime = dto.PublishTime;
        if (status == ArticleStatus.Scheduled)
        {
            if (publishTime is null)
            {
                return Error(message: "定时发布必须设置发布时间", state: 400);
            }
            if (publishTime <= DateTime.Now)
            {
                status = ArticleStatus.Published;
                publishTime = DateTime.Now;
            }
        }
        else if (status == ArticleStatus.Published)
        {
            publishTime ??= DateTime.Now;
        }

        Article article = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            Title = dto.Title.Trim(),
            CoverImg = dto.CoverImg,
            Content = dto.Content,
            ArticleTypeID = typeId,
            UserID = userId,
            Heat = 0,
            Status = status,
            PublishTime = publishTime,
            IsPinned = dto.IsPinned ?? false,
            Summary = NormalizeText(dto.Summary, 500),
            SeoDescription = NormalizeText(dto.SeoDescription, 300)
        };
        article.InitDomainEntity();

        _ = await dBContext.Articles.AddAsync(article);
        _ = await dBContext.SaveChangesAsync();
        await SyncArticleTagsAsync(article.ID, dto.TagNames);
        if (status == ArticleStatus.Published && newsletterService is not null)
        {
            await newsletterService.NotifyNewArticleAsync(article.Title ?? string.Empty, article.Summary, article.ID);
        }
        return Success(message: "添加成功", data: new { id = article.ID });
    }


    /// <summary>
    /// 编辑文章（作者本人或管理员）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：增加作者校验，普通用户只能改自己的文章，避免任何登录用户凭 ID 越权修改。
    // 修改人：fgz
    // 修改时间：2026-12-21 17:45
    // 修改内容：同步更新状态/置顶/摘要/SEO/标签；从非发布状态变为发布时通知订阅者。
    public async Task<IActionResult> EditArticleAsync(ArticleSaveDto dto)
    {
        if (dto.ID is null || dto.ID == Guid.Empty)
        {
            return Error(message: "文章 ID 不能为空", state: 400);
        }
        if (string.IsNullOrWhiteSpace(dto.Title))
        {
            return Error(message: "文章标题不能为空", state: 400);
        }

        Article? article = await dBContext.Articles
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == dto.ID && !x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "修改失败，数据不存在", data: new { id = dto.ID.Value });
        }
        if (!await this.CanManageArticleAsync(article))
        {
            return Error(message: "只能修改自己的文章", state: 403);
        }

        ArticleStatus previousStatus = article.Status;
        ArticleStatus status = article.Status;
        if (dto.Status.HasValue)
        {
            if (!TryParseStatus(dto.Status, article.Status, out status))
            {
                return Error(message: "文章状态不正确", state: 400);
            }
        }
        DateTime? publishTime = dto.PublishTime ?? article.PublishTime;
        if (status == ArticleStatus.Scheduled)
        {
            if (publishTime is null)
            {
                return Error(message: "定时发布必须设置发布时间", state: 400);
            }
            if (publishTime <= DateTime.Now)
            {
                status = ArticleStatus.Published;
                publishTime = DateTime.Now;
            }
        }
        else if (status == ArticleStatus.Published && dto.PublishTime.HasValue)
        {
            publishTime = dto.PublishTime;
        }

        article.Title = dto.Title.Trim();
        article.CoverImg = dto.CoverImg;
        article.Content = dto.Content;
        Guid typeId = await this.ResolveArticleTypeIdAsync(dto.ArticleTypeID);
        if (typeId == Guid.Empty)
        {
            return Error(message: "请选择文章类型", state: 400);
        }
        article.ArticleTypeID = typeId;
        article.Status = status;
        article.PublishTime = publishTime;
        if (dto.IsPinned.HasValue)
        {
            article.IsPinned = dto.IsPinned.Value;
        }
        if (dto.Summary is not null)
        {
            article.Summary = NormalizeText(dto.Summary, 500);
        }
        if (dto.SeoDescription is not null)
        {
            article.SeoDescription = NormalizeText(dto.SeoDescription, 300);
        }
        article.UpdateTime = DateTime.Now;

        _ = await dBContext.SaveChangesAsync();
        if (dto.TagNames is not null)
        {
            await SyncArticleTagsAsync(article.ID, dto.TagNames);
        }
        if (previousStatus != ArticleStatus.Published
            && status == ArticleStatus.Published
            && newsletterService is not null)
        {
            await newsletterService.NotifyNewArticleAsync(article.Title ?? string.Empty, article.Summary, article.ID);
        }
        return Success(message: "修改成功", data: new { id = article.ID });
    }


    /// <summary>
    /// 删除文章（作者本人或管理员，软删除）
    /// </summary>
    // 修改人：fgz
    // 修改时间：2026-12-04 17:45
    // 修改内容：与编辑一致，增加作者校验；管理员（主角）仍可管理全部文章。
    public async Task<IActionResult> RemoveArticleAsync(Guid id)
    {
        Article? article = await dBContext.Articles
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }
        if (!await this.CanManageArticleAsync(article))
        {
            return Error(message: "只能删除自己的文章", state: 403);
        }

        article.IsDeleted = true;
        article.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "删除成功", data: new { id = id });
    }


    /// <summary>
    /// 恢复已删除文章（管理员）
    /// </summary>
    /// <param name="id">文章 ID</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> RestoreArticleAsync(Guid id)
    {
        Article? article = await dBContext.Articles
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (article is null)
        {
            return Warning(message: "文章不存在或未被删除", data: new { id });
        }

        article.IsDeleted = false;
        article.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Success(message: "恢复成功", data: new { id });
    }

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：文章状态入参解析与文本归一化工具。
    private static bool TryParseStatus(int? raw, ArticleStatus fallback, out ArticleStatus status)
    {
        if (raw is null)
        {
            status = fallback;
            return true;
        }
        if (Enum.IsDefined(typeof(ArticleStatus), raw.Value))
        {
            status = (ArticleStatus)raw.Value;
            return true;
        }
        status = fallback;
        return false;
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

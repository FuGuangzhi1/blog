using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DtoModels.Blog;
using Blog.Fu.EFCore.Data.DefautDataConfig;

namespace Blog.Fu.API.Services.API;

public sealed partial class CommentService
{

    /// <summary>
    /// 发表评论（公开，匿名评论以 Guid.Empty 记录）
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> AddCommentAsync(CommentSaveDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.CommentContent))
        {
            return Error(message: "评论内容不能为空", state: 400);
        }
        if (dto.ArticleID is null || dto.ArticleID == Guid.Empty)
        {
            return Error(message: "缺少文章 ID", state: 400);
        }

        bool articleExists = await dBContext.Articles
            .AnyAsync(x => x.ID == dto.ArticleID && !x.IsDeleted);
        if (!articleExists)
        {
            return Error(message: "文章不存在或已删除", state: 404);
        }

        // 新增人：fgz
        // 新增时间：2026-12-04 10:30
        // 新增内容：回复评论时校验父评论存在且属于同一篇文章，避免产生挂空的回复。
        if (dto.ParentCommentID.HasValue && dto.ParentCommentID != Guid.Empty)
        {
            bool parentExists = await dBContext.Comments.AnyAsync(x =>
                x.ID == dto.ParentCommentID && x.Article == dto.ArticleID && !x.IsDeleted);
            if (!parentExists)
            {
                return Error(message: "父评论不存在或不属于该文章", state: 400);
            }
        }

        Guid userId = GetCurrentUserID();
        Comment comment = new()
        {
            ID = GuidHelper.GetNewSqlGuid(),
            CommentContent = dto.CommentContent.Trim(),
            UserID = userId,
            Level = dto.ParentCommentID is null ? 1 : 2,
            Article = dto.ArticleID,
            ParentCommentID = dto.ParentCommentID,
            IsAnonymity = userId == Blog.Fu.Entities.SystemUsers.GuestId
        };
        comment.InitDomainEntity();

        _ = await dBContext.Comments.AddAsync(comment);
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "添加成功", data: new { id = comment.ID });
    }


    /// <summary>
    /// 删除评论（管理员，软删除）
    /// </summary>
    [Role("主角")]
    public async Task<IActionResult> RemoveCommentAsync(Guid id)
    {
        Comment? comment = await dBContext.Comments
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && !x.IsDeleted);
        if (comment is null)
        {
            return Warning(message: "数据不存在或已删除", data: new { id = id });
        }

        comment.IsDeleted = true;
        comment.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "删除成功", data: new { id = id });
    }


    /// <summary>
    /// 恢复已删除评论（管理员）
    /// </summary>
    /// <param name="id">评论 ID</param>
    /// <returns></returns>
    [Role("主角")]
    public async Task<IActionResult> RestoreCommentAsync(Guid id)
    {
        Comment? comment = await dBContext.Comments
            .IgnoreQueryFilters()
            .AsTracking()
            .FirstOrDefaultAsync(x => x.ID == id && x.IsDeleted);
        if (comment is null)
        {
            return Warning(message: "评论不存在或未被删除", data: new { id });
        }

        comment.IsDeleted = false;
        comment.UpdateTime = DateTime.Now;
        _ = await dBContext.SaveChangesAsync();
        return Succee(message: "恢复成功", data: new { id });
    }

}
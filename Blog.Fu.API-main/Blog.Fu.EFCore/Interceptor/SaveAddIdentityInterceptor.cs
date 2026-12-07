using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

using System.Security.Claims;

namespace Blog.Fu.EFCore.Interceptor;
/// <summary>
/// 保存过滤器
/// </summary>
public class SaveAddIdentityInterceptor(
    IHttpContextAccessor httpContextAccessor) : SaveChangesInterceptor
{
    // 修改人：fgz
    // 修改时间：2026-12-04 11:38
    // 修改内容：启动阶段/后台任务没有 HttpContext，原实现构造时直接抛 ArgumentNullException，
    //           导致启动期种子数据无法落库；改为允许为空，按匿名用户记录。
    private HttpContext? HttpContext => httpContextAccessor?.HttpContext;

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
                                                                          InterceptionResult<int> result,
                                                                          CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        ApplyAudit(eventData);
        return base.SavedChanges(eventData, result);
    }

    // 新增人：fgz
    // 新增时间：2026-12-07 14:30
    // 新增内容：合并重复的审计字段写入逻辑；用户 ID/名称改为标准 claim 优先、旧 User claim 回退，
    //           token 里不再默认携带完整 User JSON。
    private void ApplyAudit(DbContextEventData eventData)
    {
        IEnumerable<Claim> claims = HttpContext?.User.Claims ?? [];
        Guid? userId = GetUserId(claims);
        string? userName = GetUserName(claims);

        eventData.Context!.ChangeTracker.Entries()
             .MyForEach(delegate (EntityEntry e)
             {
                 if (e.Entity is BaseModel)
                 {
                     EntityEntry<BaseModel> entity = e.Context.Entry((BaseModel)e.Entity);
                     switch (e.State)
                     {
                         case EntityState.Added:
                             entity.Property(x => x.ID).CurrentValue = GuidHelper.GetNewSqlGuid();
                             entity.Property(x => x.CreateTime).CurrentValue = DateTime.Now;
                             entity.Property(x => x.IsDeleted).CurrentValue = false;
                             entity.Property(x => x.LastModified).CurrentValue = null;
                             entity.Property(x => x.LastModifiedID).CurrentValue = null;
                             entity.Property(x => x.CreatorID).CurrentValue = userId;
                             entity.Property(x => x.Creator).CurrentValue = userId is null ? "匿名用户" : userName;
                             break;
                         case EntityState.Modified:
                             entity.Property(x => x.CreateTime).IsModified = false;
                             entity.Property(x => x.Creator).IsModified = false;
                             entity.Property(x => x.CreatorID).IsModified = false;
                             entity.Property(x => x.LastModifiedID).CurrentValue = userId;
                             entity.Property(x => x.UpdateTime).CurrentValue = DateTime.Now;
                             entity.Property(x => x.LastModified).CurrentValue = userId is null ? "匿名用户" : userName;
                             break;
                     }
                 }
             });
    }

    private static Guid? GetUserId(IEnumerable<Claim> claims)
    {
        string? subject = claims.FirstOrDefault(x => x.Type == "sub")?.Value
            ?? claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value;
        if (Guid.TryParse(subject, out Guid id))
        {
            return id;
        }

        string? legacy = claims.FirstOrDefault(x => x.Type == "User")?.Value;
        return legacy?.ToObject<User>()?.ID;
    }

    private static string? GetUserName(IEnumerable<Claim> claims)
    {
        return claims.FirstOrDefault(x => x.Type == "name")?.Value
            ?? claims.FirstOrDefault(x => x.Type == ClaimTypes.Name)?.Value
            ?? claims.FirstOrDefault(x => x.Type == "User")?.Value?.ToObject<User>()?.Name;
    }
}

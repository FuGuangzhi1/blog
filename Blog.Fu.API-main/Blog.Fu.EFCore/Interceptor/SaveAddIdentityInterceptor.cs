using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.Entities.DomainModels;

using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Blog.Fu.EFCore.Interceptor;
/// <summary>
/// 保存过滤器
/// </summary>
// 修改人：fgz
// 修改时间：2026-12-08 12:45
// 修改内容：改为依赖 IAuditUserContext，移除对 Microsoft.AspNetCore.Http/IHttpContextAccessor
//           的直接依赖，使 EFCore 基础设施层不再绑定 Web 框架。
public class SaveAddIdentityInterceptor(
    IAuditUserContext auditUserContext) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData,
                                                                          InterceptionResult<int> result,
                                                                          CancellationToken cancellationToken = default)
    {
        ApplyAudit(eventData);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    // 新增人：fgz
    // 新增时间：2026-12-08 11:05
    // 新增内容：补上同步 SaveChanges 的拦截；原实现只在 SavedChanges（已经落库之后）执行审计，
    //           同步保存路径完全不会写入审计字段。
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ApplyAudit(eventData);
        return base.SavingChanges(eventData, result);
    }

    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        return base.SavedChanges(eventData, result);
    }

    // 新增人：fgz
    // 新增时间：2026-12-07 14:30
    // 新增内容：合并重复的审计字段写入逻辑；用户 ID/名称改为标准 claim 优先、旧 User claim 回退，
    //           token 里不再默认携带完整 User JSON。
    private void ApplyAudit(DbContextEventData eventData)
    {
        Guid? userId = auditUserContext.UserId;
        string? userName = auditUserContext.UserName;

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
}

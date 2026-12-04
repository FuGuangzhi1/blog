using Blog.Fu.Common.Extensions;
using Blog.Fu.Common.Helper.GuidTool;
using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;

using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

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
        IEnumerable<System.Security.Claims.Claim> claims = HttpContext?.User.Claims ?? [];
        User? user = claims.FirstOrDefault(x => x.Type == "User")?.Value.ToObject<User>();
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
                    entity.Property(x => x.CreatorID).CurrentValue = user?.ID;
                    entity.Property(x => x.Creator).CurrentValue = user?.ID is null ? "匿名用户" : user?.Name;
                    break;
                case EntityState.Modified:
                    entity.Property(x => x.CreateTime).IsModified = false;
                    entity.Property(x => x.Creator).IsModified = false;
                    entity.Property(x => x.CreatorID).IsModified = false;
                    entity.Property(x => x.LastModifiedID).CurrentValue = user?.ID;
                    entity.Property(x => x.UpdateTime).CurrentValue = DateTime.Now;
                    entity.Property(x => x.LastModified).CurrentValue = user?.ID is null ? "匿名用户" : user?.Name;
                    break;
            }
        }
    });

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
    public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
    {
        IEnumerable<System.Security.Claims.Claim> claims = HttpContext?.User.Claims ?? [];
        User? user = claims.FirstOrDefault(x => x.Type == "User")?.Value.ToObject<User>();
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
                             entity.Property(x => x.CreatorID).CurrentValue = user?.ID;
                             entity.Property(x => x.Creator).CurrentValue = user?.ID is null ? "匿名用户" : user?.Name;
                             break;
                         case EntityState.Modified:
                             entity.Property(x => x.CreateTime).IsModified = false;
                             entity.Property(x => x.Creator).IsModified = false;
                             entity.Property(x => x.CreatorID).IsModified = false;
                             entity.Property(x => x.LastModifiedID).CurrentValue = user?.ID;
                             entity.Property(x => x.UpdateTime).CurrentValue = DateTime.Now;
                             entity.Property(x => x.LastModified).CurrentValue = user?.ID is null ? "匿名用户" : user?.Name;
                             break;
                     }
                 }
             });
        return base.SavedChanges(eventData, result);
    }
}

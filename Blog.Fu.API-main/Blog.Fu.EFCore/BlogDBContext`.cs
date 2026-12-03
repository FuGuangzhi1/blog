using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Data.System;
using Blog.Fu.EFCore.Data.Test;
using Blog.Fu.EFCore.Extension;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;

namespace Blog.Fu.EFCore;

public partial class BlogDBContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region 注入种子数据
        _ = modelBuilder.AddSystemDefaultData();
        _ = modelBuilder.AddTestData();
        #endregion

        #region 多对多关系表
        _ = modelBuilder.Entity<UserRole>().HasKey(x => new { x.RoleId, x.UserId });
        _ = modelBuilder.Entity<RoleResource>().HasKey(x => new { x.RoleID, x.ResourceID });
        _ = modelBuilder.Entity<RoleAccessControl>().HasKey(x => new { x.RoleID, x.AccessControlID });
        _ = modelBuilder.Entity<ChatRoomMessageUser>().HasKey(x => new { x.ChatRoomMessageID, x.UserID });
        _ = modelBuilder.Entity<ChatRoomUser>().HasKey(x => new { x.ChatRoomId, x.UserId });
        _ = modelBuilder.Entity<UserRelationship>().HasKey(x => new { x.UserID, x.ObjectID });
        #endregion

        #region 全局过滤器
        modelBuilder.Model.GetEntityTypes()
           .Where(entityType => typeof(ISoftDelete).IsAssignableFrom(entityType.ClrType))
           .MyForEach(entityType => entityType.AddQueryFilter());
        #endregion

    }
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        //optionsBuilder.EnableThreadSafetyChecks(false);
        base.OnConfiguring(optionsBuilder);
    }

}


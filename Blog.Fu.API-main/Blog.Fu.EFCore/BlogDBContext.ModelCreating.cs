using Blog.Fu.Common.Helper.Linq;
using Blog.Fu.EFCore.Data.System;
using Blog.Fu.EFCore.Extension;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DomainModels.Life;

namespace Blog.Fu.EFCore;

public partial class BlogDBContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region 注入种子数据
        _ = modelBuilder.AddSystemDefaultData();
        // 修改人：fgz
        // 修改时间：2026-12-10 17:21
        // 修改内容：移除 TestTable 演示种子，生产/开发库不再自动写入 5 条无业务用途的测试数据。
        #endregion

        #region 多对多关系表
        _ = modelBuilder.Entity<UserRole>().HasKey(x => new { x.RoleId, x.UserId });
        _ = modelBuilder.Entity<RoleResource>().HasKey(x => new { x.RoleID, x.ResourceID });
        _ = modelBuilder.Entity<RoleAccessControl>().HasKey(x => new { x.RoleID, x.AccessControlID });
        _ = modelBuilder.Entity<ChatRoomMessageUser>().HasKey(x => new { x.ChatRoomMessageID, x.UserID });
        _ = modelBuilder.Entity<ChatRoomUser>().HasKey(x => new { x.ChatRoomId, x.UserId });
        _ = modelBuilder.Entity<UserRelationship>().HasKey(x => new { x.UserID, x.ObjectID });
        // 新增人：fgz
        // 新增时间：2026-12-21 17:45
        // 新增内容：文章标签、点赞、收藏、阅读历史与浏览去重的联合主键/唯一索引配置。
        _ = modelBuilder.Entity<ArticleTag>().HasKey(x => new { x.ArticleID, x.TagID });
        _ = modelBuilder.Entity<ArticleLike>().HasKey(x => new { x.UserID, x.ArticleID });
        _ = modelBuilder.Entity<ArticleFavorite>().HasKey(x => new { x.UserID, x.ArticleID });
        _ = modelBuilder.Entity<ArticleReadingHistory>().HasKey(x => new { x.UserID, x.ArticleID });
        _ = modelBuilder.Entity<ArticleViewLog>().HasKey(x => new { x.ArticleID, x.VisitorKey, x.ViewDate });
        #endregion


        #region 关系与索引（新增：fgz 2026-12-04）
        // 一对一：用户 - 密码
        _ = modelBuilder.Entity<User>()
            .HasOne(x => x.Password)
            .WithOne(x => x.User)
            .HasForeignKey<Password>(x => x.UserID)
            .OnDelete(DeleteBehavior.Cascade);

        // 用户 - 文章 / 评论
        // 新增人：fgz
        // 新增时间：2026-12-10 17:21
        // 新增内容：刷新令牌哈希唯一索引，配合轮换事务避免同一令牌产生多条记录。
        _ = modelBuilder.Entity<RefreshToken>()
            .HasIndex(x => x.TokenHash)
            .IsUnique();

        _ = modelBuilder.Entity<Article>()
            .HasOne(x => x.User)
            .WithMany(x => x.Articles)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Article>()
            .HasOne(x => x.ArticleType)
            .WithMany()
            .HasForeignKey(x => x.ArticleTypeID)
            .OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Comment>()
            .HasOne(x => x.User)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.UserID)
            .OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Comment>()
            .HasOne(x => x.ArticleInfo)
            .WithMany(x => x.Comments)
            .HasForeignKey(x => x.Article)
            .OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Comment>()
            .HasOne(x => x.ParentComment)
            .WithMany(x => x.Replies)
            .HasForeignKey(x => x.ParentCommentID)
            .OnDelete(DeleteBehavior.Restrict);

        // 角色 / 资源 / 权限
        _ = modelBuilder.Entity<UserRole>()
            .HasOne(x => x.User).WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<UserRole>()
            .HasOne(x => x.Role).WithMany(x => x.UserRoles)
            .HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<RoleResource>()
            .HasOne(x => x.Role).WithMany(x => x.RoleResources)
            .HasForeignKey(x => x.RoleID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<RoleResource>()
            .HasOne(x => x.Resource).WithMany(x => x.RoleResources)
            .HasForeignKey(x => x.ResourceID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<RoleAccessControl>()
            .HasOne(x => x.Role).WithMany()
            .HasForeignKey(x => x.RoleID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<RoleAccessControl>()
            .HasOne(x => x.AccessControl).WithMany(x => x.RoleAccessControls)
            .HasForeignKey(x => x.AccessControlID).OnDelete(DeleteBehavior.Restrict);

        // 资源树 / 字典树
        _ = modelBuilder.Entity<Resource>()
            .HasOne(x => x.Parent).WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<DataDictionary>()
            .HasOne(x => x.Parent).WithMany(x => x.Children)
            .HasForeignKey(x => x.ParentID).OnDelete(DeleteBehavior.Restrict);

        // 私聊：两个外键都指向 User
        _ = modelBuilder.Entity<Chat>()
            .HasOne(x => x.Sender).WithMany(x => x.SentChats)
            .HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Chat>()
            .HasOne(x => x.Receiver).WithMany(x => x.ReceivedChats)
            .HasForeignKey(x => x.ObjectID).OnDelete(DeleteBehavior.Restrict);

        // 聊天室
        _ = modelBuilder.Entity<ChatRoomMessage>()
            .HasOne(x => x.ChatRoom).WithMany(x => x.Messages)
            .HasForeignKey(x => x.ChatRoomID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<ChatRoomMessage>()
            .HasOne(x => x.SendUser).WithMany()
            .HasForeignKey(x => x.SendUserID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<ChatRoomUser>()
            .HasOne(x => x.ChatRoom).WithMany(x => x.Users)
            .HasForeignKey(x => x.ChatRoomId).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<ChatRoomUser>()
            .HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<ChatRoomMessageUser>()
            .HasOne(x => x.Message).WithMany(x => x.MessageUsers)
            .HasForeignKey(x => x.ChatRoomMessageID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<ChatRoomMessageUser>()
            .HasOne(x => x.User).WithMany()
            .HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Restrict);

        // 题库
        _ = modelBuilder.Entity<ExamQuestion>()
            .HasOne(x => x.QuestionLibrary).WithMany(x => x.Questions)
            .HasForeignKey(x => x.QuestionLibraryID).OnDelete(DeleteBehavior.Restrict);
        _ = modelBuilder.Entity<Answer>()
            .HasOne(x => x.ExamQuestion).WithMany(x => x.Answers)
            .HasForeignKey(x => x.ExamQuestionID).OnDelete(DeleteBehavior.Restrict);

        // 常用查询索引
        _ = modelBuilder.Entity<RefreshToken>().HasIndex(x => x.TokenHash).IsUnique();
        _ = modelBuilder.Entity<RefreshToken>().HasIndex(x => x.UserID);
        _ = modelBuilder.Entity<RefreshToken>()
            .HasOne<User>().WithMany()
            .HasForeignKey(x => x.UserID).OnDelete(DeleteBehavior.Cascade);
        _ = modelBuilder.Entity<User>().HasIndex(x => x.Account);
        _ = modelBuilder.Entity<User>().HasIndex(x => x.Email);
        _ = modelBuilder.Entity<Article>().HasIndex(x => new { x.IsDeleted, x.CreateTime });
        _ = modelBuilder.Entity<Article>().HasIndex(x => x.ArticleTypeID);
        _ = modelBuilder.Entity<Comment>().HasIndex(x => new { x.Article, x.CreateTime });
        _ = modelBuilder.Entity<Comment>().HasIndex(x => x.UserID);
        _ = modelBuilder.Entity<Diary>().HasIndex(x => new { x.IsDeleted, x.CreateTime });
        _ = modelBuilder.Entity<DataDictionary>().HasIndex(x => x.ParentID);
        _ = modelBuilder.Entity<DataDictionary>().HasIndex(x => x.Value);
        _ = modelBuilder.Entity<Resource>().HasIndex(x => new { x.ParentID, x.Sort });
        _ = modelBuilder.Entity<UserRole>().HasIndex(x => x.UserId);
        _ = modelBuilder.Entity<UserRole>().HasIndex(x => x.RoleId);
        _ = modelBuilder.Entity<RoleResource>().HasIndex(x => x.RoleID);
        _ = modelBuilder.Entity<RoleResource>().HasIndex(x => x.ResourceID);
        _ = modelBuilder.Entity<Chat>().HasIndex(x => new { x.UserID, x.ObjectID, x.CreateTime });
        _ = modelBuilder.Entity<ChatRoomMessage>().HasIndex(x => new { x.ChatRoomID, x.CreateTime });

        // 新增人：fgz
        // 新增时间：2026-12-21 17:45
        // 新增内容：内容增强特性的默认值、关系与常用查询索引。
        //           Status 默认 Published/Approved，确保新增列迁移到已有库时旧数据仍可见。
        // 修改人：fgz
        // 修改时间：2026-12-21 18:05
        // 修改内容：为 Status 指定哨兵值 -1，避免 EF 把枚举默认值 0（Draft/Pending）
        //           误判为“未赋值”而回退数据库默认值 Published/Approved。
        _ = modelBuilder.Entity<Article>().Property(x => x.Status)
            .HasDefaultValue(ArticleStatus.Published)
            .HasSentinel((ArticleStatus)(-1));
        _ = modelBuilder.Entity<Article>().Property(x => x.IsPinned).HasDefaultValue(false);
        _ = modelBuilder.Entity<Article>().HasIndex(x => new { x.Status, x.IsPinned, x.PublishTime });
        _ = modelBuilder.Entity<Comment>().Property(x => x.Status)
            .HasDefaultValue(CommentStatus.Approved)
            .HasSentinel((CommentStatus)(-1));
        _ = modelBuilder.Entity<Comment>().HasIndex(x => new { x.Status, x.Article });
        _ = modelBuilder.Entity<Tag>().HasIndex(x => x.Name).IsUnique();
        _ = modelBuilder.Entity<ArticleTag>()
            .HasOne(x => x.Article).WithMany()
            .HasForeignKey(x => x.ArticleID).OnDelete(DeleteBehavior.Cascade);
        _ = modelBuilder.Entity<ArticleTag>()
            .HasOne(x => x.Tag).WithMany(x => x.ArticleTags)
            .HasForeignKey(x => x.TagID).OnDelete(DeleteBehavior.Cascade);
        _ = modelBuilder.Entity<ArticleTag>().HasIndex(x => x.TagID);
        _ = modelBuilder.Entity<ArticleReadingHistory>().HasIndex(x => new { x.UserID, x.LastReadTime });
        _ = modelBuilder.Entity<VisitLog>().HasIndex(x => x.CreateTime);
        _ = modelBuilder.Entity<VisitLog>().HasIndex(x => x.VisitorKey);
        _ = modelBuilder.Entity<VisitLog>().HasIndex(x => x.Path);
        _ = modelBuilder.Entity<FriendLink>().HasIndex(x => new { x.IsVisible, x.Sort });
        _ = modelBuilder.Entity<NewsletterSubscriber>().HasIndex(x => x.Email).IsUnique();
        _ = modelBuilder.Entity<NewsletterSubscriber>().HasIndex(x => x.Token);

        // 新增人：fgz
        // 新增时间：2026-12-24 11:00
        // 新增内容：生活助手与刷题模块的默认值、唯一约束与常用查询索引。
        _ = modelBuilder.Entity<ExamQuestion>().Property(x => x.Difficulty).HasDefaultValue(1);
        _ = modelBuilder.Entity<TodoItem>().HasIndex(x => new { x.UserID, x.IsCompleted, x.DueDate });
        _ = modelBuilder.Entity<Habit>().HasIndex(x => x.UserID);
        _ = modelBuilder.Entity<HabitCheckin>().HasIndex(x => new { x.HabitID, x.CheckinDate }).IsUnique();
        _ = modelBuilder.Entity<HabitCheckin>().HasIndex(x => new { x.UserID, x.CheckinDate });
        _ = modelBuilder.Entity<StudyRecord>().HasIndex(x => new { x.UserID, x.QuestionID }).IsUnique();
        _ = modelBuilder.Entity<StudyRecord>().HasIndex(x => new { x.UserID, x.NextReviewTime });
        _ = modelBuilder.Entity<StudyPracticeLog>().HasIndex(x => new { x.UserID, x.CreateTime });
        _ = modelBuilder.Entity<StudyPracticeLog>().HasIndex(x => new { x.UserID, x.LibraryID });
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


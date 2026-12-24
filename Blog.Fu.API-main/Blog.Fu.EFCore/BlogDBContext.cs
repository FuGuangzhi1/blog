global using Microsoft.EntityFrameworkCore;

using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Ai;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Content;
using Blog.Fu.Entities.DomainModels.Examinations;
using Blog.Fu.Entities.DomainModels.Ip;
using Blog.Fu.Entities.DomainModels.Jurisdiction;
using Blog.Fu.Entities.DomainModels.Life;
using Blog.Fu.Entities.DomainModels.Log;

namespace Blog.Fu.EFCore;
/// <summary>
/// 数据库上下文
/// </summary>
public partial class BlogDBContext : DbContext
{
    public BlogDBContext() { }
    public BlogDBContext(DbContextOptions options)
        : base(options)
    {
    }
    /// <summary
    /// 用户表
    /// </summary>
    public virtual DbSet<User> Users => base.Set<User>();
    /// <summary>
    /// 用户密码表
    /// </summary>
    public virtual DbSet<Password> Passwords => base.Set<Password>();

    /// <summary>
    /// 刷新令牌表
    /// </summary>
    public virtual DbSet<RefreshToken> RefreshTokens => base.Set<RefreshToken>();
    /// <summary>
    /// 资源表
    /// </summary>
    public virtual DbSet<Resource> Resources => base.Set<Resource>();
    /// <summary>
    /// 角色表
    /// </summary>
    public virtual DbSet<Role> Roles => base.Set<Role>();
    /// <summary>
    /// 角色资源关系表
    /// </summary>
    public virtual DbSet<RoleResource> RoleResources => base.Set<RoleResource>();
    /// <summary>
    /// 角色用户表
    /// </summary>
    public virtual DbSet<UserRole> UserRoles => base.Set<UserRole>();
    /// <summary>
    /// 文件表
    /// </summary>
    public virtual DbSet<FileData> FileDatas => base.Set<FileData>();
    /// <summary>
    /// 测试表
    /// </summary>
    public virtual DbSet<TestTable> TestTables => base.Set<TestTable>();
    /// <summary>
    /// 用户聊天记录表
    /// </summary>
    public virtual DbSet<Chat> Chats => base.Set<Chat>();
    /// <summary>
    /// 聊天室
    /// </summary>
    public virtual DbSet<ChatRoom> ChatRooms => base.Set<ChatRoom>();
    /// <summary>
    /// 用户关系表
    /// </summary>
    public virtual DbSet<UserRelationship> UserRelationships => base.Set<UserRelationship>();
    /// <summary>
    /// 文章表
    /// </summary>
    public virtual DbSet<Article> Articles => base.Set<Article>();
    /// <summary>
    /// 评论表
    /// </summary>
    public virtual DbSet<Comment> Comments => base.Set<Comment>();
    /// <summary>
    /// 日志表
    /// </summary>
    public virtual DbSet<DiaryRecord> DiaryRecords => base.Set<DiaryRecord>();
    /// <summary>
    /// 日记表
    /// </summary>
    public virtual DbSet<Diary> Diaries => base.Set<Diary>();
    /// <summary>   
    /// IP管理
    /// </summary>
    public virtual DbSet<ManagementIP> ManagementIPs => base.Set<ManagementIP>();
    /// <summary>
    /// 字典表
    /// </summary>
    public virtual DbSet<DataDictionary> DataDictionaries => base.Set<DataDictionary>();
    /// <summary>
    /// 角色动作关系表
    /// </summary>
    public virtual DbSet<RoleAccessControl> RoleAccessControls => base.Set<RoleAccessControl>();
    /// <summary>
    /// 动作表
    /// </summary>
    public virtual DbSet<AccessControl> AccessControls => base.Set<AccessControl>();

    public virtual DbSet<ChatRoomMessage> ChatRoomMessages => base.Set<ChatRoomMessage>();

    public virtual DbSet<ChatRoomMessageUser> ChatRoomMessageUsers => base.Set<ChatRoomMessageUser>();

    public virtual DbSet<ChatRoomUser> ChatRoomUsers => base.Set<ChatRoomUser>();

    public virtual DbSet<Answer> Answers => base.Set<Answer>();

    public virtual DbSet<ExamQuestion> ExamQuestions => base.Set<ExamQuestion>();

    public virtual DbSet<QuestionLibrary> QuestionLibrarys => base.Set<QuestionLibrary>();

    /// <summary>
    /// AI 助手配置
    /// </summary>
    public virtual DbSet<AiSetting> AiSettings => base.Set<AiSetting>();
    /// <summary>
    /// 功能演示数据
    /// </summary>
    public virtual DbSet<Blog.Fu.Entities.DomainModels.Demo.DemoItem> DemoItems => base.Set<Blog.Fu.Entities.DomainModels.Demo.DemoItem>();

    // 新增人：fgz
    // 新增时间：2026-12-21 17:45
    // 新增内容：内容生命周期、标签、互动、访问统计、友链与订阅相关的数据表。
    /// <summary>
    /// 文章标签表
    /// </summary>
    public virtual DbSet<Tag> Tags => base.Set<Tag>();
    /// <summary>
    /// 文章标签关联表
    /// </summary>
    public virtual DbSet<ArticleTag> ArticleTags => base.Set<ArticleTag>();
    /// <summary>
    /// 文章点赞表
    /// </summary>
    public virtual DbSet<ArticleLike> ArticleLikes => base.Set<ArticleLike>();
    /// <summary>
    /// 文章收藏表
    /// </summary>
    public virtual DbSet<ArticleFavorite> ArticleFavorites => base.Set<ArticleFavorite>();
    /// <summary>
    /// 文章阅读历史表
    /// </summary>
    public virtual DbSet<ArticleReadingHistory> ArticleReadingHistories => base.Set<ArticleReadingHistory>();
    /// <summary>
    /// 文章浏览去重表
    /// </summary>
    public virtual DbSet<ArticleViewLog> ArticleViewLogs => base.Set<ArticleViewLog>();
    /// <summary>
    /// 前台访问日志表
    /// </summary>
    public virtual DbSet<VisitLog> VisitLogs => base.Set<VisitLog>();
    /// <summary>
    /// 友情链接表
    /// </summary>
    public virtual DbSet<FriendLink> FriendLinks => base.Set<FriendLink>();
    /// <summary>
    /// 邮件订阅表
    /// </summary>
    public virtual DbSet<NewsletterSubscriber> NewsletterSubscribers => base.Set<NewsletterSubscriber>();

    // 新增人：fgz
    // 新增时间：2026-12-24 11:00
    // 新增内容：生活助手（待办/习惯/打卡）与面试刷题（掌握度/流水）数据表。
    /// <summary>
    /// 待办事项表
    /// </summary>
    public virtual DbSet<TodoItem> TodoItems => base.Set<TodoItem>();
    /// <summary>
    /// 习惯表
    /// </summary>
    public virtual DbSet<Habit> Habits => base.Set<Habit>();
    /// <summary>
    /// 习惯打卡记录表
    /// </summary>
    public virtual DbSet<HabitCheckin> HabitCheckins => base.Set<HabitCheckin>();
    /// <summary>
    /// 刷题掌握度记录表
    /// </summary>
    public virtual DbSet<StudyRecord> StudyRecords => base.Set<StudyRecord>();
    /// <summary>
    /// 刷题作答流水表
    /// </summary>
    public virtual DbSet<StudyPracticeLog> StudyPracticeLogs => base.Set<StudyPracticeLog>();

}
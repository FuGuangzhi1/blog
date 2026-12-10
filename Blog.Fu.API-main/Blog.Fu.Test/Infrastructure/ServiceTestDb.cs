using System.Security.Claims;
using System.Text.Json;

using Blog.Fu.EFCore;
using Blog.Fu.Entities;
using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.Entities.DomainModels.Jurisdiction;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Blog.Fu.Test.Infrastructure;

// 新增人：fgz
// 新增时间：2026-12-07 10:15
// 新增内容：服务层单测的独立 SQLite 内存库。每个测试一份库，复用生产 EF 模型与种子，
//           避免 mock DbContext 导致的 LINQ/关系行为失真。
internal sealed class ServiceTestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public BlogDBContext Context { get; }

    public Guid AdminId { get; }

    public Guid GuestId { get; }

    public Guid ArticleTypeId { get; }

    public Guid GodRoleId { get; }

    public ServiceTestDb()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        DbContextOptions<BlogDBContext> options = new DbContextOptionsBuilder<BlogDBContext>()
            .UseSqlite(_connection)
            .Options;
        Context = new BlogDBContext(options);
        Context.Database.EnsureCreated();

        AdminId = Context.Users.Where(x => x.Account == "1314520").Select(x => x.ID).First();
        GuestId = SystemUsers.GuestId;
        GodRoleId = Context.Roles.Where(x => x.RoleName == "主角").Select(x => x.ID).First();
        ArticleTypeId = EnsureArticleType();
    }

    /// <summary>
    /// 确保“文章类型”下至少有一个子项，供新增文章的空类型回退逻辑使用。
    /// </summary>
    private Guid EnsureArticleType()
    {
        // 修改人：fgz 修改时间：2026-12-07 13:45
        // 修改内容：主键改为非空 Guid 后，FirstOrDefault 找不到会返回 Guid.Empty 而不是 null，
        //           这里显式判断空 Guid，避免把 Guid.Empty 当成存在的父级触发外键失败。
        Guid parentId = Context.DataDictionaries
            .Where(x => x.Value == "文章类型" && !x.IsDeleted)
            .Select(x => x.ID)
            .FirstOrDefault();
        if (parentId == Guid.Empty)
        {
            DataDictionary parent = new()
            {
                ID = Guid.NewGuid(),
                Value = "文章类型",
                Sort = 0,
                CreateTime = DateTime.Now
            };
            Context.DataDictionaries.Add(parent);
            _ = Context.SaveChanges();
            parentId = parent.ID;
        }

        Guid existing = Context.DataDictionaries
            .Where(x => x.ParentID == parentId && !x.IsDeleted)
            .OrderBy(x => x.Sort)
            .Select(x => x.ID)
            .FirstOrDefault();
        if (existing != Guid.Empty)
        {
            return existing;
        }

        DataDictionary type = new()
        {
            ID = Guid.NewGuid(),
            Value = "技术",
            ParentID = parentId,
            Sort = 0,
            CreateTime = DateTime.Now
        };
        Context.DataDictionaries.Add(type);
        _ = Context.SaveChanges();
        return type.ID;
    }

    public Guid AddArticleType(string value)
    {
        Guid? parentId = Context.DataDictionaries
            .Where(x => x.Value == "文章类型" && !x.IsDeleted)
            .Select(x => x.ID)
            .First();
        DataDictionary type = new()
        {
            ID = Guid.NewGuid(),
            Value = value,
            ParentID = parentId,
            Sort = 10,
            CreateTime = DateTime.Now
        };
        Context.DataDictionaries.Add(type);
        _ = Context.SaveChanges();
        return type.ID;
    }

    public User AddUser(string name = "测试用户")
    {
        User user = new()
        {
            ID = Guid.NewGuid(),
            Account = $"u{Guid.NewGuid():N}"[..12],
            Name = name,
            NickName = name,
            CreateTime = DateTime.Now
        };
        Context.Users.Add(user);
        _ = Context.SaveChanges();
        return user;
    }

    public void GrantGodRole(Guid userId)
    {
        UserRole userRole = new()
        {
            UserId = userId,
            RoleId = GodRoleId,
            CreateTime = DateTime.Now
        };
        Context.UserRoles.Add(userRole);
        _ = Context.SaveChanges();
    }

    public Article AddArticle(
        Guid? authorId = null,
        string title = "测试文章",
        string? content = "测试内容",
        DateTime? createTime = null,
        long heat = 0,
        Guid? typeId = null,
        bool isDeleted = false)
    {
        Article article = new()
        {
            ID = Guid.NewGuid(),
            Title = title,
            Content = content,
            Heat = heat,
            UserID = authorId ?? AdminId,
            ArticleTypeID = typeId ?? ArticleTypeId,
            CreateTime = createTime ?? DateTime.Now,
            IsDeleted = isDeleted
        };
        Context.Articles.Add(article);
        _ = Context.SaveChanges();
        return article;
    }

    public Comment AddComment(
        Guid articleId,
        Guid? userId = null,
        string content = "测试评论",
        Guid? parentId = null,
        DateTime? createTime = null,
        bool isDeleted = false)
    {
        Comment comment = new()
        {
            ID = Guid.NewGuid(),
            CommentContent = content,
            UserID = userId ?? AdminId,
            Level = parentId is null ? 1 : 2,
            Article = articleId,
            ParentCommentID = parentId,
            IsAnonymity = userId == GuestId,
            CreateTime = createTime ?? DateTime.Now,
            IsDeleted = isDeleted
        };
        Context.Comments.Add(comment);
        _ = Context.SaveChanges();
        return comment;
    }

    public Diary AddDiary(
        string title = "测试日记",
        string? content = "日记内容",
        string? mood = "平静",
        string? weather = "晴",
        DateTime? createTime = null,
        bool isDeleted = false)
    {
        Diary diary = new()
        {
            ID = Guid.NewGuid(),
            Title = title,
            Content = content,
            Mood = mood,
            Weather = weather,
            CreateTime = createTime ?? DateTime.Now,
            IsDeleted = isDeleted
        };
        Context.Diaries.Add(diary);
        _ = Context.SaveChanges();
        return diary;
    }

    public static IHttpContextAccessor CreateAccessor(Guid? userId = null, string name = "测试用户")
    {
        DefaultHttpContext context = new();
        if (userId.HasValue && userId != Guid.Empty)
        {
            User user = new() { ID = userId.Value, Name = name, NickName = name };
            context.User = new ClaimsPrincipal(new ClaimsIdentity(
                [
                    new Claim("sub", userId.Value.ToString()),
                    new Claim("unique_name", name),
                    new Claim("name", name),
                    new Claim("User", JsonSerializer.Serialize(user))
                ],
                "Test"));
        }
        return new HttpContextAccessor { HttpContext = context };
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}

// 新增人：fgz
// 新增时间：2026-12-07 10:18
// 新增内容：把 IActionResult 转成可断言的 JSON，避免测试里到处写匿名类型转换。
internal static class ActionResultReader
{
    public static int StatusCode(IActionResult result)
    {
        return result is ObjectResult { StatusCode: int code } ? code : StatusCodes.Status200OK;
    }

    public static JsonElement Body(IActionResult result)
    {
        object? value = (result as ObjectResult)?.Value;
        return JsonSerializer.SerializeToElement(value);
    }
}

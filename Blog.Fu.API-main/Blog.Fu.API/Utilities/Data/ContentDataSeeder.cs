using Blog.Fu.Entities.DomainModels;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.CommentsSection;
using Blog.Fu.EFCore.Data.DefautDataConfig;

namespace Blog.Fu.API.Utilities.Data;

// 新增人：fgz
// 新增时间：2026-12-04 01:00
// 新增内容：演示数据种子。为文章、评论、日记补齐可直接展示的测试数据，方便验证前端样式与国际化。
//           只在对应表为空时插入，重复调用不会产生重复数据。
internal static class ContentDataSeeder
{
    private static readonly (string Name, int Sort)[] ArticleTypes =
    [
        ("技术", 0),
        ("生活", 1),
        ("随笔", 2)
    ];

    /// <summary>
    /// 写入演示数据（幂等）
    /// </summary>
    /// <param name="dbContext"></param>
    /// <returns></returns>
    public static async Task SeedAsync(BlogDBContext dbContext)
    {
        Dictionary<string, Guid> typeIds = await EnsureArticleTypesAsync(dbContext);
        Guid adminId = await dbContext.Users
            .Where(x => !x.IsDeleted)
            .Select(x => x.ID)
            .FirstOrDefaultAsync() ?? Guid.Empty;

        if (await dbContext.Articles.CountAsync(x => !x.IsDeleted) < 3)
        {
            List<Article> articles = BuildArticles(adminId, typeIds);
            await dbContext.Articles.AddRangeAsync(articles);
            _ = await dbContext.SaveChangesAsync();
        }

        if (await dbContext.Diarys.CountAsync(x => !x.IsDeleted) < 3)
        {
            List<Diary> diaries = BuildDiaries();
            await dbContext.Diarys.AddRangeAsync(diaries);
            _ = await dbContext.SaveChangesAsync();
        }

        if (await dbContext.Comments.CountAsync(x => !x.IsDeleted) < 3)
        {
            Guid[] articleIds = await dbContext.Articles
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.CreateTime)
                .Select(x => x.ID!.Value)
                .Take(2)
                .ToArrayAsync();
            if (articleIds.Length > 0)
            {
                List<Comment> comments = BuildComments(articleIds, adminId);
                await dbContext.Comments.AddRangeAsync(comments);
                _ = await dbContext.SaveChangesAsync();
            }
        }
    }

    private static async Task<Dictionary<string, Guid>> EnsureArticleTypesAsync(BlogDBContext dbContext)
    {
        Dictionary<string, Guid> result = [];
        Guid? parentId = await dbContext.DataDictionaries
            .Where(x => x.Value == "文章类型" && !x.IsDeleted)
            .Select(x => x.ID)
            .FirstOrDefaultAsync();
        if (parentId is null)
        {
            return result;
        }

        foreach ((string name, int sort) in ArticleTypes)
        {
            DataDictionary? type = await dbContext.DataDictionaries
                .AsTracking()
                .FirstOrDefaultAsync(x => x.ParentID == parentId && x.Value == name && !x.IsDeleted);
            if (type is null)
            {
                type = new DataDictionary
                {
                    ID = GuidHelper.GetNewSqlGuid(),
                    ParentID = parentId,
                    Value = name,
                    Sort = sort
                };
                type.InitDomainEntity();
                _ = await dbContext.DataDictionaries.AddAsync(type);
                _ = await dbContext.SaveChangesAsync();
            }

            result[name] = type.ID!.Value;
        }

        return result;
    }

    private static List<Article> BuildArticles(Guid adminId, Dictionary<string, Guid> typeIds)
    {
        Guid tech = typeIds.GetValueOrDefault("技术", Guid.Empty);
        Guid life = typeIds.GetValueOrDefault("生活", Guid.Empty);
        Guid essay = typeIds.GetValueOrDefault("随笔", Guid.Empty);

        (string Title, string Type, int DaysAgo, string Content)[] source =
        [
            (
                "从零搭建 .NET 9 + Angular 17 全栈博客",
                "技术",
                0,
                """
                # 从零搭建全栈博客

                这个项目由三部分组成：

                - **API**：.NET 9 + EF Core + SQLite/SQL Server
                - **后台**：Angular 17 + ng-zorro-antd
                - **前台**：React 18 + Ant Design 5

                ## 为什么不用现成的博客系统？

                因为自己写一遍，才能真正理解鉴权、分页、动态 API、国际化这些细节。

                > 代码写得越简单，维护的人越轻松。
                """
            ),
            (
                "SQLite 到 SQL Server：数据库切换实践",
                "技术",
                1,
                """
                # 数据库切换

                开发阶段用 SQLite，部署时切到 SQL Server，是个人项目比较常见的做法。

                ## 关键配置

                ```json
                {
                  "UseSQL": "SQLSever",
                  "ConnectionStrings": {
                    "SQLSever": "Data Source=...;Initial Catalog=blog;..."
                  }
                }
                ```

                项目里还提供了 `scripts\switch-db.bat`，可以在开发库、测试库和正式库之间快速切换。
                """
            ),
            (
                "如何给老项目补上单元测试",
                "技术",
                2,
                """
                # 给老项目补测试

                老项目补测试不要一上来就追求覆盖率，先从**纯函数**开始：

                1. 密码哈希与校验
                2. URL 安全校验
                3. JWT 签发与验签

                这些不依赖数据库和网络，写起来最快，也最能防止回归。
                """
            ),
            (
                "周末的咖啡与代码",
                "生活",
                4,
                """
                # 周末的咖啡与代码

                周六上午，咖啡、键盘、还有一首循环播放的歌。

                把上周没写完的分页补完，把控制台里的黄色警告清掉，心情会莫名地好。

                生活大概就是这些小事拼起来的。
                """
            ),
            (
                "关于坚持写博客这件事",
                "随笔",
                6,
                """
                # 关于坚持写博客

                写博客最难的不是技术，而是**持续表达**。

                我的办法是：不追求长文，先把一个问题讲清楚，哪怕只有三百字。

                一年之后再回头看，这些短文就是自己的成长记录。
                """
            ),
            (
                "Building a Blog with React and Ant Design",
                "技术",
                8,
                """
                # Building a Blog with React

                This front end is built with **React 18** and **Ant Design 5**.

                ## Features

                - Article list and detail modal
                - Responsive card layout
                - Chinese / English switch

                The UI is intentionally simple: content first, decoration second.
                """
            )
        ];

        List<Article> articles = [];
        foreach ((string title, string typeName, int daysAgo, string content) in source)
        {
            Guid typeId = typeName switch
            {
                "技术" => tech,
                "生活" => life,
                "随笔" => essay,
                _ => Guid.Empty
            };

            Article article = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Title = title,
                CoverImg = string.Empty,
                Content = content,
                ArticleTypeID = typeId,
                UserID = adminId,
                Heat = Random.Shared.Next(10, 200)
            };
            article.InitDomainEntity();
            article.CreateTime = DateTime.Now.AddDays(-daysAgo).AddHours(-Random.Shared.Next(1, 8));
            articles.Add(article);
        }

        return articles;
    }

    private static List<Diary> BuildDiaries()
    {
        (string Title, string Weather, string Mood, int DaysAgo, string Content)[] source =
        [
            ("周一，重新开始", "晴", "平静", 0, "把本周的计划写在便签上，先完成最重要的三件事。"),
            ("下雨天适合读代码", "小雨", "放松", 1, "窗外下雨，泡了杯茶，把 Angular 的拦截器又读了一遍。"),
            ("跑步五公里", "多云", "开心", 3, "晚上沿着河边跑了五公里，回来洗个热水澡，整个人都轻松了。"),
            ("被一个空指针卡了两小时", "晴", "崩溃", 5, "最后发现是配置文件名大小写的问题，Linux 上才会暴露。"),
            ("给项目加上国际化", "晴", "满足", 7, "中英文切换终于跑通了，菜单、表格、提示都跟着变。")
        ];

        List<Diary> diaries = [];
        foreach ((string title, string weather, string mood, int daysAgo, string content) in source)
        {
            Diary diary = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Title = title,
                Weather = weather,
                Mood = mood,
                Content = content
            };
            diary.InitDomainEntity();
            diary.CreateTime = DateTime.Now.AddDays(-daysAgo);
            diaries.Add(diary);
        }

        return diaries;
    }

    private static List<Comment> BuildComments(Guid[] articleIds, Guid adminId)
    {
        (Guid ArticleId, Guid UserId, bool Anonymous, string Content, int HoursAgo)[] source =
        [
            (articleIds[0], Blog.Fu.Entities.SystemUsers.GuestId, true, "写得很清楚，收藏了，准备照着搭一个。", 1),
            (articleIds[0], adminId, false, "谢谢支持，有问题可以在评论区交流。", 2),
            (articleIds[0], Blog.Fu.Entities.SystemUsers.GuestId, true, "想看一篇讲 JWT 刷新令牌的。", 5),
            (articleIds[1], Blog.Fu.Entities.SystemUsers.GuestId, true, "SQLite 切 SQL Server 这段很有用。", 3),
            (articleIds[1], Blog.Fu.Entities.SystemUsers.GuestId, true, "生产环境记得把密码放到环境变量里。", 6)
        ];

        List<Comment> comments = [];
        foreach ((Guid articleId, Guid userId, bool anonymous, string content, int hoursAgo) in source)
        {
            Comment comment = new()
            {
                ID = GuidHelper.GetNewSqlGuid(),
                Article = articleId,
                UserID = userId,
                Level = 1,
                IsAnonymity = anonymous,
                CommentContent = content
            };
            comment.InitDomainEntity();
            comment.CreateTime = DateTime.Now.AddHours(-hoursAgo);
            comments.Add(comment);
        }

        return comments;
    }
}

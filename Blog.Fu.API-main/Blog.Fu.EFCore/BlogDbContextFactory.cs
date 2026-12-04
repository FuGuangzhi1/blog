using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Blog.Fu.EFCore;

// 新增人：fgz
// 新增时间：2026-12-04 10:30
// 新增内容：EF Core 设计时工厂，供 dotnet ef migrations 使用；默认使用 SQLite，可用环境变量覆盖连接串。
public sealed class BlogDbContextFactory : IDesignTimeDbContextFactory<BlogDBContext>
{
    /// <summary>
    /// 创建设计时 DbContext
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public BlogDBContext CreateDbContext(string[] args)
    {
        string connection = Environment.GetEnvironmentVariable("ConnectionStrings__Default")
            ?? "Data Source=blog.db";
        DbContextOptionsBuilder<BlogDBContext> builder = new();
        _ = builder.UseSqlite(connection);
        return new BlogDBContext(builder.Options);
    }
}

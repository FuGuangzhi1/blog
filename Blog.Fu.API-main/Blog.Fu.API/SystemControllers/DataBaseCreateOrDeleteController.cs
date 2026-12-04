using Blog.Fu.API.Config;
using Blog.Fu.Entities.DomainModels.Account;
using Blog.Fu.Entities.DomainModels.Jurisdiction;

namespace Blog.Fu.API.SystemControllers;

/// <summary>
///Database data creation and deletion
/// </summary>
/// <remarks>
/// 
/// </remarks>
/// <param name="dBContext"></param>
/// <param name="environment"></param>
/// <param name="httpContextAccessor"></param>
// 修改人：fgz
// 修改时间：2026-12-03 19:52
// 修改内容：原来只依赖 SystemFilter（需要公开的 TheKey）。TheKey 废弃后新环境无法建库，
//           改为：开发环境通过 /dev/database/init 初始化（见 WebApplicationExtensions），
//           本控制器保留给生产维护使用，必须同时具备有效登录态和 Security__BossKey。
public sealed class DataBaseCreateOrDeleteController(BlogDBContext dBContext,
    IWebHostEnvironment environment,
    IHttpContextAccessor httpContextAccessor) : IAutoApi
{
    private BlogDBContext DBContext { get; } = dBContext;
    private HttpContext HttpContext { get; } = httpContextAccessor?.HttpContext ?? new DefaultHttpContext();

    private bool IsAllowed()
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 22:23
        // 修改内容：测试环境（ASPNETCORE_ENVIRONMENT=Test）也可初始化数据库，与开发环境一致。
        if (environment.IsDevelopment() || environment.IsEnvironment("Test"))
        {
            return true;
        }

        Boss? boss = this.HttpContext.RequestServices.GetService<Boss>();
        string token = this.HttpContext.Request.Headers["AccessToken"].ToString();
        return boss?.IsBoss(token) == true;
    }

    /// <summary>
    /// Create dataBase
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> CreateDataBaseAsync()
    {
        if (!this.IsAllowed())
        {
            return Error(message: "无权操作", state: 403);
        }

        // 修改人：fgz 修改时间：2026-12-04 10:42
        // 修改内容：改用 EF 迁移（MigrateAsync），已有库会执行未应用的迁移。
        await DBContext.Database.MigrateAsync();
        await Blog.Fu.API.Utilities.Data.ContentMenuSeeder.SeedAsync(DBContext);
        return Succee(message: "迁移成功");
    }

    /// <summary>
    ///  Delete dataBase
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> DeleteDataBaseAsync()
    {
        if (!this.IsAllowed())
        {
            return Error(message: "无权操作", state: 403);
        }

        return await DBContext.Database.EnsureDeletedAsync() ?
            Succee(message: "删除成功") : Warning(message: "删除失败");
    }

    /// <summary>
    /// Init all controller name data add accessControl table
    /// </summary>
    /// <returns></returns>
    public async Task<IActionResult> InitAccessControlDataAsync()
    {
        if (!this.IsAllowed())
        {
            return Error(message: "无权操作", state: 403);
        }

        string actionNames = string.Empty;
        List<AccessControl> controls = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(c => c.IsClass && !c.IsAbstract)
            .Where(c => c.Namespace is "Blog.Fu.API.SystemControllers"
            or "Blog.Fu.API.Services")
            .Where(c => c.Name!.First() != '<')
            .Where(c => c.Name != "Equals")
            .Where(c => c.Name != "GetHashCode")
            .Where(c => c.Name != "GetType")
            .Where(c => c.Name != "ToString")
            .Where(c => c.Name != "MemberwiseClone")
            .Where(c => c.Name != "ReferenceEquals")
            .SelectMany(c => c.GetMethods()
                .Where(m => m.IsPublic)
                .Select(m => new AccessControl { ActionName = m.Name }))
            .ToList();

        // 修改人：fgz
        // 修改时间：2026-12-03 19:55
        // 修改内容：原来 AddRangeAsync 没有 await，actionNames 也永远是空字符串；改为正确等待并返回写入数量。
        await DBContext.AddRangeAsync(controls);
        _ = await DBContext.SaveChangesAsync();
        return Succee(data: controls.Count);
    }
    // 修改人：fgz
    // 修改时间：2026-12-03 19:57
    // 修改内容：删除 UpdateUserTest / UpdateOrCreateDataBase。这是未完成的实验代码：GetSchema 在 SQLite 下
    //           直接抛 NotSupportedException，且作为公开方法会被动态 API 暴露给任意登录用户。
}



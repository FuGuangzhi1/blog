using Blog.Fu.API.Utilities.Data;
using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.API.Utilities.Hubs;
using Blog.Fu.API.Utilities.Middleware;
using Blog.Fu.API.Utilities.Tus;
using Blog.Fu.Common.Helper.Security;
using Blog.Fu.Entities.DomainModels.Account;

using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;

using Scalar.AspNetCore;

using System.Net;

using IPNetwork = System.Net.IPNetwork;

using tusdotnet;
using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Concatenation;
using tusdotnet.Models.Configuration;
using tusdotnet.Models.Expiration;
using tusdotnet.Stores;

namespace Blog.Fu.API.Utilities.Extensions;

// 新增人：fgz
// 新增时间：2026-12-05 15:18
// 新增内容：专用的启动阻断异常，外层种子初始化 catch 会放行该异常，确保生产默认口令问题不会被吞掉。
internal sealed class InitialAdminPasswordNotConfiguredException(string message) : Exception(message);

// 新增人：fgz
// 新增时间：2026-12-08 12:55
// 新增内容：数据库 Provider 与内置迁移不匹配时阻断启动，避免 MigrateAsync 抛出的底层异常被外层
//           种子初始化 catch 吞掉，最终表现为“服务启动了但表不存在”。
internal sealed class UnsupportedDatabaseProviderException(string message) : Exception(message);

internal static class WebApplicationExtensions
{
    // 新增人：fgz
    // 新增时间：2026-12-04 11:32
    // 修改时间：2026-12-04 11:35
    // 新增内容：启动阶段幂等补齐菜单（含回收站），避免新增页面有路由但左侧菜单看不到。
    // 修改内容：不再依赖 Database:AutoCreate 开关，启动即尝试；失败只记警告，不影响应用启动。
    internal static async Task<WebApplication> SeedMenusAsync(this WebApplication app, IConfiguration configuration)
    {
        try
        {
            using IServiceScope scope = app.Services.CreateScope();
            BlogDBContext dbContext = scope.ServiceProvider.GetRequiredService<BlogDBContext>();
            // 修改人：fgz 修改时间：2026-12-04 11:15
            // 修改内容：开发/测试环境启动时先执行 EF 迁移，再补菜单；否则空库上种子会报“表不存在”。
            // 修改人：fgz
            // 修改时间：2026-12-05 17:51
            // 修改内容：容器化部署允许通过 Database:AutoCreate=true 在生产首次启动时自动迁移，
            //           否则空库只有警告、没有表，compose 起来后接口全部不可用。
            bool autoMigrate = app.Environment.IsDevelopment()
                || app.Environment.IsEnvironment("Test")
                || configuration.GetSection("Database:AutoCreate").Value.ToBool();
            if (autoMigrate)
            {
                // 修改人：fgz
                // 修改时间：2026-12-08 12:55
                // 修改内容：当前仓库只内置 SQLite 迁移。其他 Provider 需要独立迁移程序集，
                //           这里快速失败并给出提示，不再让 MigrateAsync 在启动时抛底层错误。
                string provider = configuration.GetSection("UseSQL").Value ?? "SQLite";
                if (!string.Equals(provider, "SQLite", StringComparison.OrdinalIgnoreCase))
                {
                    throw new UnsupportedDatabaseProviderException(
                        $"当前仓库只内置 SQLite 的 EF 迁移，UseSQL={provider} 无法自动迁移。" +
                        "请为该 Provider 生成独立迁移程序集，或关闭 Database:AutoCreate 并预先建表。");
                }

                await dbContext.Database.MigrateAsync();
            }
            await ContentMenuSeeder.SeedAsync(dbContext);
            // 新增人：fgz
            // 新增时间：2026-12-11 10:45
            // 新增内容：清理旧版自动限流写入的永久黑名单（Remark=拉黑的IP），
            //           避免升级后本机/共享 IP 继续被 429 拦截；管理员手工维护的黑名单不受影响。
            int removedBlacklistRows = await dbContext.ManagementIPs
                .Where(x => x.Remark == "拉黑的IP")
                .ExecuteDeleteAsync();
            if (removedBlacklistRows > 0)
            {
                app.Logger.LogWarning("已清理 {Count} 条旧版自动拉黑记录", removedBlacklistRows);
            }
            // 新增人：fgz
            // 新增时间：2026-12-04 17:45
            // 新增内容：允许通过 Security__InitialAdminPassword 在首次启动时替换默认管理员密码；
            //           若仍使用默认密码则记录警告，减少“默认口令上线”的风险。
            // 修改人：fgz
            // 修改时间：2026-12-05 15:18
            // 修改内容：生产/非测试环境若仍未覆盖默认密码，改为抛出阻断启动的专用异常；开发/测试保留警告。
            await EnsureInitialAdminPasswordAsync(dbContext, configuration, app.Logger, app.Environment);
        }
        catch (Exception ex) when (ex is not InitialAdminPasswordNotConfiguredException
                                       and not UnsupportedDatabaseProviderException)
        {
            app.Logger.LogWarning(ex, "菜单种子初始化失败，可稍后调用 /dev/database/init 重试");
        }

        return app;
    }

    // 修改人：fgz
    // 修改时间：2026-12-05 17:08
    // 修改内容：改为与种子哈希常量直接比较，代码里不再出现默认明文密码；
    //           已修改过密码的账号不会被覆盖。
    private const string DefaultAdminPasswordHash =
        "PBKDF2-SHA256$210000$YmxvZy1mdS1kZWZhdWx0LXNhbHQ=$gontZcxSyGPlTvVwmkVHrRSF5lvB9Z0dxd9yS8tdayQ=";

    private static async Task EnsureInitialAdminPasswordAsync(
        BlogDBContext dbContext, IConfiguration configuration, ILogger logger, IWebHostEnvironment environment)
    {
        User? admin = await dbContext.Users
            .AsTracking()
            .FirstOrDefaultAsync(x => x.Account == "1314520" && !x.IsDeleted);
        if (admin?.ID is null)
        {
            return;
        }

        Password? password = await dbContext.Passwords
            .AsTracking()
            .FirstOrDefaultAsync(x => x.UserID == admin.ID && !x.IsDeleted);
        if (password is null
            || !string.Equals(password.NewPassWord, DefaultAdminPasswordHash, StringComparison.Ordinal))
        {
            return;
        }

        string initialPassword = configuration.GetSection("Security:InitialAdminPassword").Value ?? string.Empty;
        bool isDevelopmentOrTest = environment.IsDevelopment() || environment.IsEnvironment("Test");
        if (string.IsNullOrWhiteSpace(initialPassword))
        {
            // 修改人：fgz
            // 修改时间：2026-12-05 15:18
            // 修改内容：生产环境不再只记警告，直接拒绝启动，避免默认口令被公开后仍可登录。
            if (!isDevelopmentOrTest)
            {
                throw new InitialAdminPasswordNotConfiguredException(
                    "默认管理员仍在使用公开的默认密码。请通过环境变量 Security__InitialAdminPassword 设置至少 8 位的新密码后重启。");
            }
            logger.LogWarning("默认管理员仍在使用默认密码，请设置 Security__InitialAdminPassword 或登录后立即修改");
            return;
        }
        if (initialPassword.Length < 8)
        {
            if (!isDevelopmentOrTest)
            {
                throw new InitialAdminPasswordNotConfiguredException(
                    "Security:InitialAdminPassword 长度不足 8 位，生产环境拒绝启动。");
            }
            logger.LogWarning("Security:InitialAdminPassword 长度不足 8 位，已忽略");
            return;
        }

        password.NewPassWord = PasswordHasher.Hash(initialPassword);
        password.UpdateTime = DateTime.Now;
        _ = await dbContext.SaveChangesAsync();
        logger.LogInformation("已根据 Security:InitialAdminPassword 更新默认管理员密码");
    }

    internal static WebApplication AddWebApplication
        (this WebApplication app,
        IConfiguration configuration)
    {
        // 新增人：fgz
        // 新增时间：2026-12-07 09:27
        // 新增内容：API 通常部署在 nginx 后面，TLS 在网关终止。启用 ForwardedHeaders 后
        //           Request.IsHttps / RemoteIpAddress 才能反映真实协议与客户端 IP，
        //           刷新 Cookie 的 Secure、限流和黑名单才能按真实来源工作。
        //           只信任 loopback 与 RFC1918 私网，避免公网伪造 X-Forwarded-*。
        _ = app.UseForwardedHeaders(new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
            KnownIPNetworks =
            {
                new IPNetwork(IPAddress.Loopback, 8),
                new IPNetwork(IPAddress.IPv6Loopback, 128),
                new IPNetwork(IPAddress.Parse("10.0.0.0"), 8),
                new IPNetwork(IPAddress.Parse("172.16.0.0"), 12),
                new IPNetwork(IPAddress.Parse("192.168.0.0"), 16)
            }
        });

        // 新增人：fgz
        // 新增时间：2026-12-11 09:37
        // 新增内容：业务控制器已统一挂到 /api/v1/；旧 /api/ 请求在路由前内部重写到 v1，
        //           已有前端/脚本无需同时升级，也不会产生 301 影响 POST 请求。
        _ = app.Use(async (context, next) =>
        {
            PathString path = context.Request.Path;
            if (path.StartsWithSegments("/api", out PathString remaining)
                && !path.StartsWithSegments("/api/v1", StringComparison.OrdinalIgnoreCase))
            {
                context.Request.Path = new PathString("/api/v1" + remaining.Value);
            }

            await next();
        });

        // 新增人：fgz 新增时间：2026-12-11 09:55 新增内容：显式 UseRouting，保证版本重写发生在路由匹配之前。
        _ = app.UseRouting();

        // 修改人：fgz
        // 修改时间：2026-12-03 17:32
        // 修改内容：1) 跨域改为只放行配置中的来源；2) Swagger 由 Swagger:Enabled 控制且开发环境默认开启，生产默认关闭；
        //           3) 补上 UseStaticFiles，wwwroot 资源不再绕过静态文件中间件。
        bool isCors = configuration.GetSection("IsCors").Value.ToBool();
        if (isCors)
        {
            _ = app.UseCors("Frontend");
        }

        _ = app.UseStaticFiles();

        // 修改人：fgz
        // 修改时间：2026-12-04 10:22
        // 修改内容：Swagger UI 替换为 Scalar 接口管理界面。OpenAPI 文档仍由 Swashbuckle 生成，
        //           继续保留 XML 注释、JWT 鉴权定义；旧 /swagger 地址重定向到新界面。
        bool swaggerEnabled = configuration.GetSection("Swagger:Enabled").Value.ToBool()
            || app.Environment.IsDevelopment();
        if (swaggerEnabled)
        {
            _ = app.UseSwagger();
            _ = app.MapScalarApiReference(options =>
                {
                    _ = options.WithTitle("Blog Fu API")
                        .WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
                        .WithTheme(ScalarTheme.Purple);
                })
                .WithMetadata(new AnonymityAttribute());
            _ = app.MapGet("/swagger", () => Results.Redirect("/scalar/v1"))
                .WithMetadata(new AnonymityAttribute());
        }
        // 修改人：fgz
        // 修改时间：2026-12-08 10:50
        // 修改内容：恢复全局限流中间件；Test 环境跳过，避免集成测试共用回环 IP 触发 429。
        if (!app.Environment.IsEnvironment("Test"))
        {
            _ = app.UseRateLimiter();
        }

        _ = app.UseResponseCompression();//响应压缩
        // _ = app.UseTus(httpContext => Task.FromResult(httpContext.RequestServices.GetService<DefaultTusConfiguration>()));
        // 修改人：fgz
        // 修改时间：2026-12-25 09:30
        // 修改内容：Hub 路由改为 api/v1/hub，与控制器版本前缀和前端 baseURL 保持一致；
        //           旧 api/hub 会被版本重写中间件内部重写为 api/v1/hub，仍向后兼容。
        _ = app.MapHub<ChatHub>("api/v1/hub").RequireAuthorization(); //websocket

        // 新增人：fgz
        // 新增时间：2026-12-04 11:20
        // 新增内容：公开健康检查端点，供容器/负载均衡探活；只返回状态，不暴露异常细节。
        _ = app.MapGet("/health", async (BlogDBContext dbContext) =>
            {
                try
                {
                    bool canConnect = await dbContext.Database.CanConnectAsync();
                    return canConnect
                        ? Results.Ok(new { status = "healthy", time = DateTime.Now })
                        : Results.Json(new { status = "unhealthy", time = DateTime.Now },
                            statusCode: StatusCodes.Status503ServiceUnavailable);
                }
                catch
                {
                    return Results.Json(new { status = "unhealthy", time = DateTime.Now },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
            })
            .WithMetadata(new AnonymityAttribute());

        // 新增人：fgz 新增时间：2026-12-10 22:02 新增内容：区分存活与就绪探针，编排系统可分别配置。
        _ = app.MapGet("/health/live", () => Results.Ok(new { status = "alive", time = DateTime.Now }))
            .WithMetadata(new AnonymityAttribute());
        _ = app.MapGet("/health/ready", async (BlogDBContext dbContext) =>
            {
                try
                {
                    return await dbContext.Database.CanConnectAsync()
                        ? Results.Ok(new { status = "ready", time = DateTime.Now })
                        : Results.Json(new { status = "not-ready", time = DateTime.Now },
                            statusCode: StatusCodes.Status503ServiceUnavailable);
                }
                catch
                {
                    return Results.Json(new { status = "not-ready", time = DateTime.Now },
                        statusCode: StatusCodes.Status503ServiceUnavailable);
                }
            })
            .WithMetadata(new AnonymityAttribute());

        // 修改人：fgz
        // 修改时间：2026-12-08 10:55
        // 修改内容：下载与 Tus 端点显式要求登录，避免仅依赖 FallbackPolicy 的隐式行为。
        app.MapGet(pattern: "/files/{fileId}", DownloadFileEndpoint.HandleRoute).RequireAuthorization();

        app.MapTus("/files", TusConfigurationFactory).RequireAuthorization();//大文件上传 断点续传

        // 新增人：fgz
        // 新增时间：2026-12-03 20:05
        // 修改时间：2026-12-03 22:22
        // 新增内容：开发/测试环境数据库初始化端点。建库时还没有任何用户，无法走 JWT/角色鉴权；
        //           仅在 Development/Test 注册，生产环境请使用 EF 迁移或带应急密钥的维护接口。
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
        {
            app.MapPost("/dev/database/init", async (BlogDBContext dbContext) =>
            {
                // 修改人：fgz 修改时间：2026-12-04 10:40
                // 修改内容：改用 EF 迁移创建/升级数据库，替代 EnsureCreated，保证生产可平滑升级。
                await dbContext.Database.MigrateAsync();
                await Blog.Fu.API.Utilities.Data.ContentMenuSeeder.SeedAsync(dbContext);
                await Blog.Fu.API.Utilities.Data.ContentDataSeeder.SeedAsync(dbContext);
                return Results.Ok(new { migrated = true, message = "数据库迁移完成" });
            })
            .WithMetadata(new AnonymityAttribute());

            // 新增人：fgz 新增时间：2026-12-04 01:06
            // 新增内容：单独提供演示数据补种端点，便于已有库手动补充测试数据。
            app.MapPost("/dev/database/seed-data", async (BlogDBContext dbContext) =>
            {
                await Blog.Fu.API.Utilities.Data.ContentDataSeeder.SeedAsync(dbContext);
                return Results.Ok(new { message = "演示数据已就绪" });
            })
            .WithMetadata(new AnonymityAttribute());
        }

        _ = app.UsePerformanceLog();
        _ = app.UseCustomExceptionMiddleware();
        _ = app.UseCustomResultMiddleware();
        _ = app.UseSecurityHeaders();
        // 修改人：fgz
        // 修改时间：2026-12-07 09:30
        // 修改内容：原来由 CustomAuthonizationMiddleware 手工解析 token 并拦截未登录请求；
        //           现改为 ASP.NET Core 标准 AuthenticationHandler + FallbackPolicy，
        //           匿名端点由 AnonymityAttribute(IAllowAnonymous) 放行，Boss 万能 key 已移除。
        _ = app.UseAuthentication();
        _ = app.UseAuthorization();
        // 新增人：fgz 新增时间：2026-12-05 09:20
        // 新增内容：AI SSE 对话端点（前台匿名限流 / 后台角色校验）。
        app.MapAiEndpoints();
        _ = app.MapControllers();
        return app;
    }

    // 修改人：fgz
    // 修改时间：2026-12-03 17:33
    // 修改内容：跨域改造后该方法已不再使用，删除以免误导成“必须配置三个前端 URL”。
    /// <summary>
    /// 耗时记录
    /// </summary>
    /// <param name="applicationBuilder"></param>
    /// <returns></returns>
    private static IApplicationBuilder UsePerformanceLog(this IApplicationBuilder applicationBuilder)
    {
        applicationBuilder.Use(async (context, next) =>
        {
            var watch = ValueStopwatch.StartNew();
            await next();
            var timeSpan = watch.GetElapsedTime();

            var logger = context.RequestServices.GetService<ILoggerFactory>()!
                .CreateLogger("PerformanceLog");
            logger.LogInformation("TraceId:{TraceId}, RequestMethod:{RequestMethod}, RequestPath:{RequestPath}, ElapsedMilliseconds:{ElapsedMilliseconds}, Response StatusCode: {StatusCode}",
                                    context.TraceIdentifier, context.Request.Method, context.Request.Path, timeSpan.ToString(@"hh\:mm\:ss\.fff"), context.Response.StatusCode);
        });
        return applicationBuilder;
    }

    internal static Task<DefaultTusConfiguration> TusConfigurationFactory(HttpContext httpContext)
    {
        ILogger<Program> logger = httpContext.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger<Program>();

        // Change the value of EnableOnAuthorize in appsettings.json to enable or disable
        // the new authorization event.
        //var enableAuthorize = httpContext.RequestServices.GetRequiredService<IOptions<OnAuthorizeOption>>().Value.EnableOnAuthorize;

        string diskStorePath = httpContext.RequestServices.GetRequiredService<TusDiskStorageOptionHelper>().StorageDiskPath;

        DefaultTusConfiguration config = new()
        {
            Store = new TusDiskStore(diskStorePath),
            //MetadataParsingStrategy = MetadataParsingStrategy.AllowEmptyValues,
            UsePipelinesIfAvailable = true,
            Events = new Events
            {
                OnAuthorizeAsync = ctx =>
                {
                    // 修改人：fgz
                    // 修改时间：2026-12-08 10:55
                    // 修改内容：显式校验登录状态；原实现六个分支全部为空，实际只靠端点授权兜底。
                    if (ctx.HttpContext.User.Identity?.IsAuthenticated != true)
                    {
                        ctx.FailRequest(HttpStatusCode.Unauthorized, "Authentication required");
                        return Task.CompletedTask;
                    }

                    // 修改人：fgz
                    // 修改时间：2026-12-08 12:25
                    // 修改内容：除创建/获取配置/合并外，写入、删除、查询信息都必须校验文件归属；
                    //           原实现只校验登录，任意登录用户可操作任意 fileId。
                    bool requiresOwnership = ctx.Intent is not (
                        IntentType.CreateFile or IntentType.GetOptions or IntentType.ConcatenateFiles);
                    if (requiresOwnership && !TusOwnership.IsAllowed(ctx.HttpContext, diskStorePath, ctx.FileId))
                    {
                        ctx.FailRequest(HttpStatusCode.Forbidden, "无权访问该文件");
                        return Task.CompletedTask;
                    }

                    // Note: This event is called even if RequireAuthorization is called on the endpoint.
                    // In that case this event is not required but can be used as fine-grained authorization control.
                    // This event can also be used as a "on request started" event to prefetch data or similar.

                    //if (!enableAuthorize)
                    //    return Task.CompletedTask;

                    //if (ctx.HttpContext.User.Identity?.IsAuthenticated != true)
                    //{
                    //    ctx.HttpContext.Response.Headers.Add("WWW-Authenticate", new StringValues("Basic realm=tusdotnet-test-net6.0"));
                    //    ctx.FailRequest(HttpStatusCode.Unauthorized);
                    //    return Task.CompletedTask;
                    //}

                    //if (ctx.HttpContext.User.Identity.Name != "test")
                    //{
                    //    ctx.FailRequest(HttpStatusCode.Forbidden, "'test' is the only allowed user");
                    //    return Task.CompletedTask;
                    //}

                    // Do other verification on the user; claims, roles, etc.

                    // Verify different things depending on the intent of the request.
                    // E.g.:
                    //   Does the file about to be written belong to this user?
                    //   Is the current user allowed to create new files or have they reached their quota?
                    //   etc etc
                    switch (ctx.Intent)
                    {
                        case IntentType.CreateFile:
                            break;
                        case IntentType.ConcatenateFiles:
                            break;
                        case IntentType.WriteFile:
                            break;
                        case IntentType.DeleteFile:
                            break;
                        case IntentType.GetFileInfo:
                            break;
                        case IntentType.GetOptions:
                            break;
                        default:
                            break;
                    }

                    return Task.CompletedTask;
                },

                OnBeforeCreateAsync = ctx =>
                {
                    // Partial files are not complete so we do not need to validate
                    // the metadata in our example.
                    if (ctx.FileConcatenation is FileConcatPartial)
                    {
                        return Task.CompletedTask;
                    }

                    if (!ctx.Metadata.TryGetValue("name", out Metadata? value) || value.HasEmptyValue)
                    {
                        ctx.FailRequest("name metadata must be specified. ");
                    }

                    if (!ctx.Metadata.TryGetValue("contentType", out Metadata? value1) || value1.HasEmptyValue)
                    {
                        ctx.FailRequest("contentType metadata must be specified. ");
                    }

                    return Task.CompletedTask;
                },
                OnCreateCompleteAsync = ctx =>
                {
                    logger.LogInformation("Created file {ctx.FileId} using {ctx.Store.GetType().FullName}", ctx.FileId, ctx.Store.GetType().FullName);
                    // 修改人：fgz
                    // 修改时间：2026-12-08 12:25
                    // 修改内容：记录上传者，后续按文件归属鉴权。
                    Guid userId = ctx.HttpContext.User.GetUserId();
                    if (userId != Guid.Empty && !string.IsNullOrEmpty(ctx.FileId))
                    {
                        TusOwnership.SaveOwner(diskStorePath, ctx.FileId, userId);
                    }
                    return Task.CompletedTask;
                },
                OnBeforeDeleteAsync = ctx =>
                {
                    // 修改人：fgz
                    // 修改时间：2026-12-08 12:25
                    // 修改内容：删除前再次校验归属，避免绕过 OnAuthorize 的路径。
                    if (!TusOwnership.IsAllowed(ctx.HttpContext, diskStorePath, ctx.FileId))
                    {
                        ctx.FailRequest(HttpStatusCode.Forbidden, "无权删除该文件");
                    }
                    return Task.CompletedTask;
                },
                OnDeleteCompleteAsync = ctx =>
                {
                    logger.LogInformation("Deleted file {ctx.FileId} using {ctx.Store.GetType().FullName}", ctx.FileId, ctx.Store.GetType().FullName);
                    // 修改人：fgz
                    // 修改时间：2026-12-08 12:25
                    // 修改内容：删除文件后清理归属记录。
                    TusOwnership.DeleteOwner(diskStorePath, ctx.FileId);
                    return Task.CompletedTask;
                },
                OnFileCompleteAsync = async ctx =>
                {
                    logger.LogInformation("Upload of {ctx.FileId} completed using {ctx.Store.GetType().FullName}", ctx.FileId, ctx.Store.GetType().FullName);
                    // If the store implements ITusReadableStore one could access the completed file here.
                    // The default TusDiskStore implements this interface:
                    ITusFile file = await ctx.GetFileAsync();
                    Dictionary<string, Metadata> metadata = await file.GetMetadataAsync(ctx.CancellationToken);

                    // 修改人：fgz
                    // 修改时间：2026-12-03 17:34
                    // 修改内容：原来直接 metadata["data"]，客户端不带 data 元数据时 KeyNotFoundException 会让上传回调 500，改为安全取值。
                    string data = metadata.TryGetValue("data", out Metadata? dataMetadata)
                        ? dataMetadata.GetString(Encoding.UTF8)
                        : string.Empty;
                    _ = data;
                    using Stream content = await file.GetContentAsync(ctx.CancellationToken);
                }
            },
            // Set an expiration time where incomplete files can no longer be updated.
            // This value can either be absolute or sliding.
            // Absolute expiration will be saved per file on create
            // Sliding expiration will be saved per file on create and updated on each patch/update.
            // 修改人：fgz
            // 修改时间：2026-12-08 10:55
            // 修改内容：5 分钟对慢网大文件过于紧张，放宽到 60 分钟；清理服务同步使用同一时长。
            Expiration = new AbsoluteExpiration(TimeSpan.FromMinutes(60))
        };

        return Task.FromResult(config);
    }
}

using Blog.Fu.API.Utilities.Hubs;
using Blog.Fu.API.Utilities.Middleware;
using Blog.Fu.API.Utilities.Tus;

using tusdotnet;
using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Concatenation;
using tusdotnet.Models.Configuration;
using tusdotnet.Models.Expiration;
using tusdotnet.Stores;

namespace Blog.Fu.API.Utilities.Extensions;

internal static class WebApplicationExtensions
{
    internal static WebApplication AddWebApplication
        (this WebApplication app,
        IConfiguration configuration)
    {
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

        bool swaggerEnabled = configuration.GetSection("Swagger:Enabled").Value.ToBool()
            || app.Environment.IsDevelopment();
        if (swaggerEnabled)
        {
            _ = app.UseSwagger();
            _ = app.UseSwaggerUI();
        }
        //app.UseRateLimiter(); // 限流

        _ = app.UseResponseCompression();//响应压缩
        // _ = app.UseTus(httpContext => Task.FromResult(httpContext.RequestServices.GetService<DefaultTusConfiguration>()));
        _ = app.MapHub<ChatHub>("api/hub"); //websocket

        // Handle downloads (must be set before MapTus)
        app.MapGet(pattern: "/files/{fileId}", DownloadFileEndpoint.HandleRoute);

        app.MapTus("/files", TusConfigurationFactory);//大文件上传 断点续传

        // 新增人：fgz
        // 新增时间：2026-12-03 20:05
        // 修改时间：2026-12-03 22:22
        // 新增内容：开发/测试环境数据库初始化端点。建库时还没有任何用户，无法走 JWT/角色鉴权；
        //           仅在 Development/Test 注册，生产环境请使用 EF 迁移或带应急密钥的维护接口。
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Test"))
        {
            app.MapPost("/dev/database/init", async (BlogDBContext dbContext) =>
            {
                bool created = await dbContext.Database.EnsureCreatedAsync();
                return Results.Ok(new { created, message = created ? "数据库已就绪" : "数据库已存在或创建失败" });
            })
            .WithMetadata(new AnonymityAttribute());
        }

        _ = app.UsePerformanceLog();
        _ = app.UseCustomExceptionMiddleware();
        _ = app.UseCustomResultMiddleware();
        _ = app.UseCustomAuthonizationMiddleware();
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
                    return Task.CompletedTask;
                },
                OnBeforeDeleteAsync = ctx =>
                {
                    // Can the file be deleted? If not call ctx.FailRequest(<message>);
                    return Task.CompletedTask;
                },
                OnDeleteCompleteAsync = ctx =>
                {
                    logger.LogInformation("Deleted file {ctx.FileId} using {ctx.Store.GetType().FullName}", ctx.FileId, ctx.Store.GetType().FullName);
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
            Expiration = new AbsoluteExpiration(TimeSpan.FromMinutes(5))
        };

        return Task.FromResult(config);
    }
}

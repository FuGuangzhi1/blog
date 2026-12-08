using Blog.Fu.API.Utilities.Auth;
using Blog.Fu.API.Utilities.Localization;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Mail;
using Blog.Fu.Common.Helper.Redis;
using Blog.Fu.EFCore.Interceptor;

using IP2Region.Net.Abstractions;
using IP2Region.Net.XDB;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Concurrent;
using System.Web;

namespace Blog.Fu.API.Utilities.Extensions;

internal static partial class Extensions
{
    /// <summary>
    /// 手动注入容器
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddIOC(this IServiceCollection services)
    {
        _ = services
                       .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                       .AddScoped<ILogInterface, LogService>()
                       .AddScoped<RefreshTokenService>()
                       .AddScoped<Blog.Fu.API.Services.Demo.DemoItemService>()
                       .AddScoped<JwtTokenIssuer>()
                       .AddScoped<ICurrentUser, CurrentUser>()
                       .AddSingleton<IAuditUserContext, HttpContextAuditUserContext>()
                       .AddSingleton<MailboxService>()
                       .AddSingleton<ISearcher>(new Searcher(CachePolicy.File, "./wwwroot/ipData/ip2region.xdb"))
#if DEBUG
                       .AddSingleton<DBLogCommandInterceptor>()
#endif
                       // 修改人：fgz
                       // 修改时间：2026-12-08 11:05
                       // 修改内容：EFCoreFactory 内部缓存了 PooledDbContextFactory，改为单例复用；
                       //           审计拦截器只依赖 IHttpContextAccessor，也改为单例。DbContext 仍按作用域创建。
                       .AddSingleton<SaveAddIdentityInterceptor>()
                       .AddSingleton<EFCoreFactory>()
                       .AddScoped(sp => sp.GetRequiredService<EFCoreFactory>().CreateDbContext<BlogDBContext>());

        // 新增人：fgz
        // 新增时间：2026-12-07 15:55
        // 新增内容：薄控制器通过构造函数注入业务服务；IAutoApi 实现类统一按 Scoped 注册。
        foreach (Type serviceType in typeof(IAutoApi).Assembly.GetTypes()
                     .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(IAutoApi).IsAssignableFrom(t)))
        {
            _ = services.AddScoped(serviceType);
        }

        return services;
    }

    /// <summary>
    /// 注入过滤器
    /// </summary>
    /// <param name="services"></param>
    /// <returns></returns>
    public static IServiceCollection AddFilter(this IServiceCollection services)
    {
        _ = services.AddMvc(options =>
        {
            _ = options.Filters.Add(typeof(BlacklistAttribute));
            //options.Filters.Add(typeof(CustomActionFilterAttribute));
            //options.Filters.Add(typeof(CustomExceptionFilterAttribute));
            //options.Filters.Add(typeof(CustomResultFilterAttribute));
            // options.Filters.Add(typeof(CustomResourceFilterAttribute));
            _ = options.Filters.Add(typeof(ValidateModelAttribute));
            // 新增人：fgz 新增时间：2026-12-08 09:10 新增内容：统一按 language 头翻译 AJAXResult.Message。
            _ = options.Filters.Add(typeof(MessageLocalizationFilter));
            //options.Filters.Add(new AuthorizeFilter());

        });

        return services;
    }
    /// <summary>
    /// 配置jwt
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddJWT(this IServiceCollection services, IConfiguration configuration)
    {
        _ = services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer",
                  new OpenApiSecurityScheme
                  {
                      Description = "Input JWT create token",
                      Name = "AccessToken",
                      In = ParameterLocation.Header,
                      Type = SecuritySchemeType.ApiKey,
                      BearerFormat = "JWT",
                      Scheme = "Bearer"
                  });
            options.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
                    {
                        new OpenApiSecurityScheme{Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                       Array.Empty<string>()
                    }
        });
        });
        JWTTokenOptions jWTTokenOptions = new();
        IConfigurationSection jwtValue = configuration.GetSection("JWTToken");
        _ = services.Configure<JWTTokenOptions>(jwtValue);
        configuration.Bind("JWTToken", jWTTokenOptions);

        // 修改人：fgz
        // 修改时间：2026-12-03 18:41
        // 修改内容：密钥原来允许为空（appsettings 里还是公开的固定值），任何人都能伪造 token；
        //           启动时强制校验长度，不通过直接启动失败，避免带着弱密钥上线。
        if (string.IsNullOrWhiteSpace(jWTTokenOptions.Secret)
            || System.Text.Encoding.UTF8.GetByteCount(jWTTokenOptions.Secret) < 32)
        {
            throw new InvalidOperationException(
                "JWTToken:Secret 未配置或长度不足 32 字节。请通过环境变量 JWTToken__Secret 配置一个随机长密钥。");
        }
        // 新增人：fgz
        // 新增时间：2026-12-05 15:12
        // 新增内容：JWT 已开启 Issuer/Audience 校验，启动时一并确认这两项非空，避免部署时漏配导致全部 token 失效。
        if (string.IsNullOrWhiteSpace(jWTTokenOptions.Issuer)
            || string.IsNullOrWhiteSpace(jWTTokenOptions.Audience))
        {
            throw new InvalidOperationException(
                "JWTToken:Issuer 或 JWTToken:Audience 未配置。请通过环境变量 JWTToken__Issuer / JWTToken__Audience 配置。");
        }

        _ = services.AddSingleton(typeof(JWTTokenHelper));
        _ = services.AddSingleton(jWTTokenOptions);

        // 新增人：fgz
        // 新增时间：2026-12-07 09:20
        // 新增内容：接入 ASP.NET Core 标准认证/授权。认证方案沿用 AccessToken 头与
        //           access_token 查询参数；FallbackPolicy 要求所有端点默认登录，
        //           公开端点通过 AnonymityAttribute（IAllowAnonymous）显式放行。
        _ = services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = AccessTokenAuthenticationHandler.SchemeName;
                options.DefaultChallengeScheme = AccessTokenAuthenticationHandler.SchemeName;
            })
            .AddScheme<AuthenticationSchemeOptions, AccessTokenAuthenticationHandler>(
                AccessTokenAuthenticationHandler.SchemeName,
                _ => { });

        _ = services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
            // 新增人：fgz 新增时间：2026-12-07 16:14 新增内容：管理员策略，替代 RoleAttribute 里的手写角色判断。
            options.AddPolicy(AuthPolicies.Admin, policy =>
                policy.Requirements.Add(new AdminRoleRequirement()));
        });
        _ = services.AddScoped<Microsoft.AspNetCore.Authorization.IAuthorizationHandler, AdminRoleHandler>();

        return services;
    }
    /// <summary>
    /// 注入邮箱配置
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddMailbox(this IServiceCollection services, IConfiguration configuration)
    {
        MailboxConfig mailboxConfig = new();
        IConfigurationSection mailboxValue = configuration.GetSection("Mailbox");
        _ = services.Configure<MailboxConfig>(mailboxValue);
        configuration.Bind("Mailbox", mailboxConfig);
        _ = services.AddSingleton(mailboxConfig).AddScoped<MailboxService>();
        return services;
    }
    /// <summary>
    /// 注入redis
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        if (configuration.GetSection("IsRedisRun").Value.ToBool())
        {
            CustomRedisConfig customRedisConfig = new();
            IConfigurationSection redisconfig = configuration.GetSection("Redis");
            IConfigurationSection defaultRedis = redisconfig.GetSection("Default");
            _ = services.Configure<CustomRedisConfig>(defaultRedis);
            configuration.Bind("Redis:Default", customRedisConfig);
            _ = services.AddSingleton(typeof(RedisClient));
        }
        return services;
    }
    /// <summary>
    /// 文件下载带进度
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="filePath">文件路径</param>
    /// <param name="fileName">文件名字</param>
    /// <param name="contentType">表头类型</param>
    /// <param name="bufferSize">速度</param>
    ///  <param name="speed">限速</param>
    /// <returns></returns>
    public static async Task DownloadAsync(this HttpContext httpContext,
                                           string filePath,
                                           string fileName,
                                           string contentType = "application/octet-stream",
                                           int bufferSize = 1024,
                                           int speed = 0)
    {
        using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        await DownloadConfig(httpContext, fileStream, fileName, contentType, bufferSize, speed);
    }
    /// <summary>
    /// 文件下载带进度 fileStream自己释放
    /// </summary>
    /// <param name="httpContext"></param>
    /// <param name="contentType">表头类型</param>
    /// <param name="fileStream">文件流</param>
    /// <param name="fileName">文件名字</param>
    /// <param name="bufferSize">速度</param>
    /// <param name="speed">限速</param>
    /// <returns></returns>
    public static async Task DownloadAsync(this HttpContext httpContext,
                                           Stream fileStream,
                                           string fileName,
                                           string contentType = "application/octet-stream",
                                           int bufferSize = 1024,
                                           int speed = 0)
    {
        await DownloadConfig(httpContext, fileStream, fileName, contentType, bufferSize, speed);
    }

    private static async Task DownloadConfig(HttpContext httpContext, Stream fileStream, string fileName, string contentType, int bufferSize, int speed = 0)
    {
        long contentLength = fileStream.Length;
        httpContext.Response.ContentType = contentType;
        httpContext.Response.Headers.Append("Content-Disposition", "attachment;filename=" + HttpUtility.UrlEncode(fileName));
        httpContext.Response.Headers.Append("Charset", "utf-8");
        httpContext.Response.Headers.Append("Access-Control-Expose-Headers", "Content-Disposition");
        httpContext.Response.ContentLength = contentLength;

        // 修改人：fgz
        // 修改时间：2026-12-08 11:05
        // 修改内容：原实现在 while 循环内 await using Response.Body，第一轮就把响应流释放，
        //           任何大于 bufferSize 的文件第二次写入即失败；同时每次循环都重新分配缓冲区、
        //           int 计数器对 >2GB 文件会溢出。改为循环外分配一次缓冲区、long 计数、
        //           ReadAsync 绑定 RequestAborted，并处理客户端取消。
        long hasRead = 0;
        byte[] buffer = new byte[Math.Max(bufferSize, 1)];
        try
        {
            while (hasRead < contentLength)
            {
                if (httpContext.RequestAborted.IsCancellationRequested)
                {
                    //取消下载
                    break;
                }

                int currentRead = await fileStream.ReadAsync(buffer.AsMemory(0, buffer.Length), httpContext.RequestAborted);
                if (currentRead <= 0)
                {
                    break;
                }

                await httpContext.Response.Body.WriteAsync(buffer.AsMemory(0, currentRead), httpContext.RequestAborted);
                await httpContext.Response.Body.FlushAsync(httpContext.RequestAborted);
                hasRead += currentRead;

                if (speed > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(speed), httpContext.RequestAborted);
                }
            }
        }
        catch (OperationCanceledException) when (httpContext.RequestAborted.IsCancellationRequested)
        {
            // 客户端主动取消下载，无需再写响应。
            return;
        }

        if (hasRead == contentLength)  //下载完成
        {
            httpContext.Response.StatusCode = System.Net.HttpStatusCode.OK.ToInt32();
        }
    }
    private static readonly ConcurrentDictionary<string, Lazy<IDictionary<string, string>>> LanguageDictionaries = new ConcurrentDictionary<string, Lazy<IDictionary<string, string>>>();
    private static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    public static string GetMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string filePath, string key)
    {
        // 修改人：fgz
        // 修改时间：2026-12-08 09:12
        // 修改内容：支持 de_DE / ja_JP，并统一做语言别名归一化；目标语言缺文件/缺 key 时
        //           依次回退英文、中文，避免新增语言时旧资源全部报 key。
        string language = LanguageResolver.Resolve(httpContext);
        foreach (string candidate in new[] { language, "en_GB", "zh_CN" }.Distinct(StringComparer.Ordinal))
        {
            string url = Path.Combine(hostingEnvironment.WebRootPath, "language", filePath, $"{candidate}.json");
            var dictionary = LanguageDictionaries.GetOrAdd(url, new Lazy<IDictionary<string, string>>(() =>
            {
                return ReadLanguageDictionary(url);
            }));
            if (dictionary.Value.TryGetValue(key, out var value))
            {
                return value;
            }
        }

        // 修改人：fgz
        // 修改时间：2026-12-03 19:02
        // 修改内容：缺 key 时原来直接抛 KeyNotFoundException，451 等状态码会导致 500；
        //           改为返回状态码本身做兜底。
        return key;
    }

    // 修改人：fgz
    // 修改时间：2026-12-05 15:42
    // 修改内容：由 async 改为同步读取，配合 Lazy 缓存使用；文件缺失时返回空字典，
    //           由调用方回退到 key 本身，不再抛 FileNotFoundException。
    private static IDictionary<string, string> ReadLanguageDictionary(string url)
    {
        // 使用 SemaphoreSlim 确保只有一个线程读取文件
        semaphore.Wait();
        try
        {
            if (!File.Exists(url))
            {
                return new Dictionary<string, string>();
            }

            string languageJson = File.ReadAllText(url);
            return languageJson.ToObject<IDictionary<string, string>>()
                ?? new Dictionary<string, string>();
        }
        finally
        {
            semaphore.Release();
        }
    }

    public static string GetUtilitiesMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string key)
    {
        return GetMultilingualMessage(httpContext, hostingEnvironment, "utilities", key);
    }

    public static string GetHttpCodeMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string key)
    {
        return GetMultilingualMessage(httpContext, hostingEnvironment, "httpCode", key);
    }

    public static string GetServiceMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string serviceName, string key)
    {
        // 修改人：fgz
        // 修改时间：2026-12-03 19:03
        // 修改内容：目录名写成单数 service，实际目录是 services，任何调用都会 FileNotFoundException。
        return GetMultilingualMessage(httpContext, hostingEnvironment, Path.Combine("services", serviceName), key);
    }
    public static string GetErrorMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string key)
    {
        return GetMultilingualMessage(httpContext, hostingEnvironment, "error", key);
    }
}


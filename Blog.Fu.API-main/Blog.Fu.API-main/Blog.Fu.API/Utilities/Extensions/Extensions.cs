using Blog.Fu.API.Config;
using Blog.Fu.Common.Helper.JWT;
using Blog.Fu.Common.Helper.Mail;
using Blog.Fu.Common.Helper.Redis;
using Blog.Fu.EFCore.Interceptor;

using IP2Region.Net.Abstractions;
using IP2Region.Net.XDB;

using Microsoft.AspNetCore.Mvc.ApplicationParts;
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
        return services
                       .AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
                       .AddScoped<ILogInterface, LogService>()
                       .AddSingleton<Boss>()
                       .AddSingleton<MailboxService>()
                       .AddSingleton<ISearcher>(new Searcher(CachePolicy.File, "./wwwroot/ipData/ip2region.xdb"))
#if DEBUG
                       .AddSingleton<DBLogCommandInterceptor>()
#endif
                       .AddSingleton<DbMasterSlaveCommandInterceptor>()
                       .AddScoped<SaveAddIdentityInterceptor>()
                       .AddScoped<EFCoreFactory>()
                       .AddScoped(sp => sp.GetRequiredService<EFCoreFactory>().CreateDbContext<BlogDBContext>());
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
            //options.Filters.Add(typeof(CustomAuthonizationFilterAttribute));
            //options.Filters.Add(typeof(CustomExceptionFilterAttribute));
            //options.Filters.Add(typeof(CustomResultFilterAttribute));
            // options.Filters.Add(typeof(CustomResourceFilterAttribute));
            _ = options.Filters.Add(typeof(ValidateModelAttribute));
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

        _ = services.AddSingleton(typeof(JWTTokenHelper));
        _ = services.AddSingleton(jWTTokenOptions);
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
    /// 使用动态api
    /// </summary>
    /// <param name="builder"></param>
    public static void AddDynamicApi(this IMvcCoreBuilder builder)
    {
        _ = builder.ConfigureApplicationPartManager(m =>
        {
            m.ApplicationParts.Add(new AssemblyPart(typeof(IAutoApi).Assembly));
            m.FeatureProviders.Add(new ApiFeatureProvider());
        });

        _ = builder.Services.Configure<MvcOptions>(o =>
        {
            o.Conventions.Add(new ApiConvention());
        });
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
        int hasRead = 0;
        while (hasRead < contentLength)
        {
            await using (httpContext.Response.Body)
            {
                if (httpContext.RequestAborted.IsCancellationRequested)
                {
                    //取消下载
                    httpContext.Response.StatusCode = System.Net.HttpStatusCode.OK.ToInt32();
                    break;
                }
                byte[] buffer = new byte[bufferSize];
                int currentRead = await fileStream.ReadAsync(buffer.AsMemory(0, bufferSize));
                await httpContext.Response.Body.WriteAsync(buffer.AsMemory(0, currentRead));
                await httpContext.Response.Body.FlushAsync();
                hasRead += currentRead;
                await Task.Delay(speed * 1000);
            }
        }
        if (hasRead == contentLength)  //下载完成
        {
            //下载完成
            httpContext.Response.StatusCode = System.Net.HttpStatusCode.OK.ToInt32();
            return;
        }
    }
    private static readonly ConcurrentDictionary<string, Lazy<IDictionary<string, string>>> LanguageDictionaries = new ConcurrentDictionary<string, Lazy<IDictionary<string, string>>>();
    private static readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);
    public static string GetMultilingualMessage(this HttpContext httpContext, IWebHostEnvironment hostingEnvironment, string filePath, string key)
    {
        string language = httpContext.Request.Headers["language"].ToString().IsNullOrEmptyToNewValue("zh_CN");
        string url = Path.Combine(hostingEnvironment.WebRootPath, "language", filePath, $"{language}.json");

        // 使用 ConcurrentDictionary 缓存语言文件
        var dictionary = LanguageDictionaries.GetOrAdd(url, new Lazy<IDictionary<string, string>>(() =>
        {
            return ReadLanguageDictionaryAsync(url).Result;
        }));

        // 修改人：fgz
        // 修改时间：2026-12-03 19:02
        // 修改内容：缺 key 时原来直接抛 KeyNotFoundException，451 等状态码会导致 500；
        //           改为返回状态码本身做兜底。
        return dictionary.Value.TryGetValue(key, out var value) ? value : key;
    }

    private static async Task<IDictionary<string, string>> ReadLanguageDictionaryAsync(string url)
    {
        // 使用 SemaphoreSlim 确保只有一个线程读取文件
        await semaphore.WaitAsync();
        try
        {
            if (!File.Exists(url))
            {
                throw new FileNotFoundException($"Language file not found: {url}");
            }

            string languageJson = await File.ReadAllTextAsync(url);
            return languageJson.ToObject<IDictionary<string, string>>()!;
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


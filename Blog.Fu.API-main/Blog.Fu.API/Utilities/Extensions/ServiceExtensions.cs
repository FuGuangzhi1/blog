using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.IO.Compression;
using System.Threading.RateLimiting;

using tusdotnet.Models.Expiration;
using tusdotnet.Models;
using tusdotnet.Stores;
using Blog.Fu.API.Services.AI;
using Blog.Fu.API.Utilities.Tus;

namespace Blog.Fu.API.Utilities.Extensions;

internal static class ServiceExtensions
{
    internal static readonly string[] second = ["application/json"];

    public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
    {
        //模型绑定 特性验证，自定义返回格式
        _ = services.Configure<ApiBehaviorOptions>(options =>
        {
            options.SuppressModelStateInvalidFilter = false;
            //options.InvalidModelStateResponseFactory = actionContext =>
            //{
            //    //获取验证失败的模型字段 
            //    //var errors = actionContext.ModelState.Where(e => e.Value?.Errors.Count>0)
            //    //    .Select(e => e.Value?.Errors.First().ErrorMessage)
            //    //    .ToList();
            //    throw new Exception("我是帅哥");
            //};

        });
        // Set the limit to 256 MB
        long maxFileLength = configuration.GetSection("MaxFileLength").Value.ToLong();
        _ = services.AddSignalR();
        _ = services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>()
               .AddEndpointsApiExplorer()
               .AddSwaggerGen(options =>
               {
                   string? basePath = Path.GetDirectoryName(typeof(Program).Assembly.Location);
                   // 修改人：fgz
                   // 修改时间：2026-12-08 15:40
                   // 修改内容：Linux 区分大小写，生成的是 Blog.Fu.API.xml；原来写死 .XML 会让 CI 启动失败。
                   //           先找小写，再兼容旧的大写输出；文件不存在时跳过 XML 注释而不是崩溃。
                   string commentsFileName = typeof(Program).Assembly.GetName().Name + ".xml";
                   string xmlPath = Path.Combine(basePath!, commentsFileName);
                   if (!File.Exists(xmlPath))
                   {
                       xmlPath = Path.Combine(basePath!, typeof(Program).Assembly.GetName().Name + ".XML");
                   }
                   if (File.Exists(xmlPath))
                   {
                       options.IncludeXmlComments(xmlPath);
                   }
                   options.DocInclusionPredicate((docName, description) => true);
                   // 新增人：fgz
                   // 新增时间：2026-12-04 10:22
                   // 新增内容：补充接口文档基础信息，Scalar 界面会直接展示标题与描述。
                   options.SwaggerDoc("v1", new OpenApiInfo
                   {
                       Title = "Blog Fu API",
                       Version = "v1",
                       Description = "博客系统后端接口，包含文章、评论、日记、聊天、用户与权限管理。"
                   });
               })
               .Configure<KestrelServerOptions>(options =>
               {
                   options.Limits.MaxRequestBodySize = maxFileLength;
               })
               .Configure<IISServerOptions>(options =>
               {
                   options.MaxRequestBodySize = maxFileLength;
               })
               .Configure<FormOptions>(x =>
               {
                   // 修改人：fgz
                   // 修改时间：2026-12-05 15:35
                   // 修改内容：原来把表单字段值和分段头部上限也设成 256MB，攻击者可用超长头部消耗内存；
                   //           这里只保留文件 body 的 256MB 上限，字段值/头部收紧到常规大小。
                   x.ValueLengthLimit = 64 * 1024;
                   x.MultipartBodyLengthLimit = maxFileLength;
                   x.MultipartHeadersLengthLimit = 1024 * 1024;
               })
               .AddIOC()
               .AddFilter()
               .AddMailbox(configuration)
               .AddJWT(configuration)
               .AddRedis(configuration);
        //bool isCors = configuration.GetSection("IsCors").Value.ToBool();
        //if (isCors)
        //{
        //    services.AddCors();
        //}
        // 修改人：fgz
        // 修改时间：2026-12-03 17:30
        // 修改内容：原来固定 AllowAnyOrigin，任何站点都能带 token 调用接口；改为只放行配置里列出的前端来源。
        string[] allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
            ?? [
                configuration.GetSection("AngularProjectURL").Value ?? "http://localhost:4200",
                configuration.GetSection("ReactProjectURL").Value ?? "http://localhost:3000"
            ];
        _ = services.AddCors(options =>
        {
            options.AddPolicy("Frontend",
                              policy =>
                              {
                                  // 新增人：fgz
                                  // 新增时间：2026-12-04 10:23
                                  // 新增内容：显式暴露验证码 key 与 token 续期响应头，React 前台才能读取 codeKey / AccessToken。
                                  // 修改人：fgz
                                  // 修改时间：2026-12-04 13:02
                                  // 修改内容：SignalR 浏览器客户端默认以 credentials=include 发起协商请求，
                                  //           缺少 AllowCredentials 会让预检通过但响应被浏览器丢弃，导致聊天室无法连接；
                                  //           这里对白名单来源开启凭据（不使用 AllowAnyOrigin，安全上仍然可控）。
                                  _ = policy.WithOrigins(allowedOrigins)
               .AllowAnyMethod()
               .AllowAnyHeader()
               .AllowCredentials()
               .WithExposedHeaders("codeKey", "AccessToken", "RefreshToken", "ExpireIn");
                              });
        });

        _ = services.AddHttpClient("github", x =>
         {
             x.BaseAddress = new Uri("https://github.com/");
         });

        // 新增人：fgz 新增时间：2026-12-05 09:20
        // 新增内容：AI 兼容客户端与上下文/加密服务。超时设长一些，兼容推理模型的首 token 延迟。
        _ = services.AddHttpClient("ai", x =>
        {
            x.Timeout = TimeSpan.FromMinutes(3);
        });
        _ = services.AddScoped<AiSecretProtector>();
        _ = services.AddScoped<AiProviderClient>();
        _ = services.AddScoped<AiContextBuilder>();
        _ = services.AddScoped<AiChatService>();


        _ = services.AddResponseCompression(options =>
        {
            //可以添加多种压缩类型，程序会根据级别自动获取最优方式
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
            //添加自定义压缩策略
            //options.Providers.Add<MyCompressionProvider>();
            //针对指定的MimeType来使用压缩策略
            options.MimeTypes =
                ResponseCompressionDefaults.MimeTypes.Concat(
                    second);
        });
        //针对不同的压缩类型，设置对应的压缩级别
        _ = services.Configure<GzipCompressionProviderOptions>(options =>
        {
            //使用最快的方式进行压缩，单不一定是压缩效果最好的方式
            options.Level = CompressionLevel.Fastest;

            //不进行压缩操作
            //options.Level = CompressionLevel.NoCompression;

            //即使需要耗费很长的时间，也要使用压缩效果最好的方式
            //options.Level = CompressionLevel.Optimal;
        });
        // 修改人：fgz
        // 修改时间：2026-12-08 10:50
        // 修改内容：恢复全局限流。原实现整段被注释，文档宣称的 600 次/分钟实际并不存在；
        //           这里按客户端 IP 做固定窗口限流，可用 RateLimit:PermitLimit 覆盖上限。
        int rateLimitPerMinute = int.TryParse(configuration.GetSection("RateLimit:PermitLimit").Value, out int configuredLimit)
            && configuredLimit > 0
            ? configuredLimit
            : 600;
        _ = services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                string partitionKey = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                return RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = rateLimitPerMinute,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0,
                    QueueProcessingOrder = QueueProcessingOrder.OldestFirst
                });
            });
        });
        services.AddSingleton<TusDiskStorageOptionHelper>();

        services.AddSingleton(CreateTusConfigurationForCleanupService);

        //后台任务删除文件碎片
        services.AddHostedService<ExpiredFilesCleanupService>();


        static DefaultTusConfiguration CreateTusConfigurationForCleanupService(IServiceProvider services)
        {
            string path = services.GetRequiredService<TusDiskStorageOptionHelper>().StorageDiskPath;

            // Simplified configuration just for the ExpiredFilesCleanupService to show load order of configs.
            return new DefaultTusConfiguration
            {
                Store = new TusDiskStore(path),
                Expiration = new AbsoluteExpiration(TimeSpan.FromMinutes(60))
            };
        }
        return services;
    }
}

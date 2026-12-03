using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using System.IO.Compression;

using tusdotnet.Models.Expiration;
using tusdotnet.Models;
using tusdotnet.Stores;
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
                   string commentsFileName = typeof(Program).Assembly.GetName().Name + ".XML";
                   string xmlPath = Path.Combine(basePath!, commentsFileName);
                   options.IncludeXmlComments(xmlPath);
                   options.DocInclusionPredicate((docName, description) => true);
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
                   x.ValueLengthLimit = maxFileLength.ToInt32();
                   x.MultipartBodyLengthLimit = maxFileLength;
                   x.MultipartHeadersLengthLimit = maxFileLength.ToInt32();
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
                                  _ = policy.WithOrigins(allowedOrigins)
               .AllowAnyMethod()
               .AllowAnyHeader();
                              });
        });

        _ = services.AddHttpClient("github", x =>
         {
             x.BaseAddress = new Uri("https://github.com/");
         });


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
        //.AddRateLimiter(_ => _.AddFixedWindowLimiter(policyName: "fixed", options =>
        //{
        //    options.PermitLimit = 4;
        //    options.Window = TimeSpan.FromMilliseconds(1);
        //    options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        //    options.QueueLimit = 2;
        //}));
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
                Expiration = new AbsoluteExpiration(TimeSpan.FromMinutes(5))
            };
        }
        return services;
    }
}

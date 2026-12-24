using Blog.Fu.Entities.DtoModels.Admin;

using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Blog.Fu.API.Services.Infrastructure;

[NonController]
// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：系统状态监控服务。汇总进程内存/GC、运行时长、数据库连接与延迟、业务数据量、
//           AI/邮件配置状态以及定时发布后台任务最近运行情况。
/// <summary>
/// 系统状态服务
/// </summary>
/// <param name="dBContext"></param>
/// <param name="environment"></param>
/// <param name="configuration"></param>
/// <param name="publisherState"></param>
public sealed class SystemStatusService(
    BlogDBContext dBContext,
    IHostEnvironment? environment = null,
    IConfiguration? configuration = null,
    ScheduledPublisherState? publisherState = null) : IAutoApi
{
    /// <summary>
    /// 获取系统状态概览
    /// </summary>
    [Anonymity]
    public async Task<IActionResult> GetStatusAsync()
    {
        DateTime now = DateTime.Now;
        using Process process = Process.GetCurrentProcess();
        long uptimeSeconds = 0;
        try
        {
            uptimeSeconds = (long)Math.Max(0, (now - process.StartTime).TotalSeconds);
        }
        catch (Exception)
        {
            // 某些受限环境无法读取进程启动时间，忽略即可
        }

        int threadCount = 0;
        try
        {
            threadCount = process.Threads.Count;
        }
        catch (Exception)
        {
            // 读取线程数失败不影响其他指标
        }

        bool aiConfigured = await dBContext.AiSettings
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.IsEnabled
                && x.BaseUrl != null && x.BaseUrl != ""
                && x.Model != null && x.Model != "");
        bool mailConfigured = !string.IsNullOrWhiteSpace(configuration?["Mailbox:Host"])
            && !string.IsNullOrWhiteSpace(configuration?["Mailbox:SendAddress"])
            && !string.IsNullOrWhiteSpace(configuration?["Mailbox:Password"]);

        bool dbConnected = false;
        double dbLatencyMs = 0;
        string? dbError = null;
        int articleCount = 0;
        int commentCount = 0;
        int userCount = 0;
        int diaryCount = 0;
        Stopwatch stopwatch = Stopwatch.StartNew();
        try
        {
            dbConnected = await dBContext.Database.CanConnectAsync();
            if (dbConnected)
            {
                _ = await dBContext.Users.AsNoTracking().Select(x => x.ID).FirstOrDefaultAsync();
                articleCount = await dBContext.Articles.CountAsync(x => !x.IsDeleted);
                commentCount = await dBContext.Comments.CountAsync(x => !x.IsDeleted);
                userCount = await dBContext.Users.CountAsync(x => !x.IsDeleted);
                diaryCount = await dBContext.Diaries.CountAsync(x => !x.IsDeleted);
            }
        }
        catch (Exception ex)
        {
            dbConnected = false;
            dbError = ex.Message.Length > 200 ? ex.Message[..200] : ex.Message;
        }
        finally
        {
            stopwatch.Stop();
            dbLatencyMs = Math.Round(stopwatch.Elapsed.TotalMilliseconds, 1);
        }

        (DateTime? lastRun, int lastCount) = publisherState?.Snapshot() ?? (null, 0);
        return Success(data: new SystemStatusDto
        {
            ServerTime = now,
            UptimeSeconds = uptimeSeconds,
            Environment = environment?.EnvironmentName ?? "Unknown",
            RuntimeVersion = RuntimeInformation.FrameworkDescription,
            AppVersion = Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0",
            WorkingSetMb = Math.Round(process.WorkingSet64 / 1024d / 1024d, 1),
            ManagedMemoryMb = Math.Round(GC.GetTotalMemory(false) / 1024d / 1024d, 1),
            Gen0Collections = GC.CollectionCount(0),
            Gen1Collections = GC.CollectionCount(1),
            Gen2Collections = GC.CollectionCount(2),
            ThreadCount = threadCount,
            DbProvider = dBContext.Database.ProviderName ?? string.Empty,
            DbConnected = dbConnected,
            DbLatencyMs = dbLatencyMs,
            DbError = dbError,
            ArticleCount = articleCount,
            CommentCount = commentCount,
            UserCount = userCount,
            DiaryCount = diaryCount,
            AiConfigured = aiConfigured,
            MailConfigured = mailConfigured,
            ScheduledPublisherLastRun = lastRun,
            ScheduledPublisherLastCount = lastCount
        });
    }
}

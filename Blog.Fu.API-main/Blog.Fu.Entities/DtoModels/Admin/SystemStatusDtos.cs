namespace Blog.Fu.Entities.DtoModels.Admin;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：系统状态监控 DTO，供后台系统状态页展示运行时与业务指标。
/// <summary>
/// 系统状态概览
/// </summary>
public sealed class SystemStatusDto
{
    public DateTime ServerTime { get; set; }
    public long UptimeSeconds { get; set; }
    public string Environment { get; set; } = string.Empty;
    public string RuntimeVersion { get; set; } = string.Empty;
    public string AppVersion { get; set; } = string.Empty;

    // 进程与内存
    public double WorkingSetMb { get; set; }
    public double ManagedMemoryMb { get; set; }
    public int Gen0Collections { get; set; }
    public int Gen1Collections { get; set; }
    public int Gen2Collections { get; set; }
    public int ThreadCount { get; set; }

    // 数据库
    public string DbProvider { get; set; } = string.Empty;
    public bool DbConnected { get; set; }
    public double DbLatencyMs { get; set; }
    public string? DbError { get; set; }

    // 业务数据量
    public int ArticleCount { get; set; }
    public int CommentCount { get; set; }
    public int UserCount { get; set; }
    public int DiaryCount { get; set; }

    // 外部能力配置
    public bool AiConfigured { get; set; }
    public bool MailConfigured { get; set; }

    // 后台任务
    public DateTime? ScheduledPublisherLastRun { get; set; }
    public int ScheduledPublisherLastCount { get; set; }
}

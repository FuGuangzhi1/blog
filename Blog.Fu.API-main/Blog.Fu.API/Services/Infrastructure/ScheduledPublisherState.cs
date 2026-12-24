namespace Blog.Fu.API.Services.Infrastructure;

// 新增人：fgz
// 新增时间：2026-12-24 11:00
// 新增内容：定时发布后台任务运行状态（最近执行时间与发布数量），供系统状态监控读取。
/// <summary>
/// 定时发布任务运行状态
/// </summary>
public sealed class ScheduledPublisherState
{
    private readonly object _sync = new();
    private DateTime? _lastRunTime;
    private int _lastPublishedCount;

    /// <summary>
    /// 记录一次定时发布扫描结果
    /// </summary>
    public void RecordRun(DateTime runTime, int publishedCount)
    {
        lock (_sync)
        {
            _lastRunTime = runTime;
            _lastPublishedCount = publishedCount;
        }
    }

    /// <summary>
    /// 读取最近一次运行状态快照
    /// </summary>
    public (DateTime? LastRunTime, int LastPublishedCount) Snapshot()
    {
        lock (_sync)
        {
            return (_lastRunTime, _lastPublishedCount);
        }
    }
}

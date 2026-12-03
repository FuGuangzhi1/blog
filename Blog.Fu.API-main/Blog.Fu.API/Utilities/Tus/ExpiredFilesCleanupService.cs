using tusdotnet.Interfaces;
using tusdotnet.Models;
using tusdotnet.Models.Expiration;

namespace Blog.Fu.API.Utilities.Tus;

internal sealed class ExpiredFilesCleanupService(ILogger<ExpiredFilesCleanupService> logger, DefaultTusConfiguration config) : IHostedService, IDisposable
{
    private readonly ITusExpirationStore _expirationStore = (ITusExpirationStore)config.Store;
    private readonly ExpirationBase _expiration = config.Expiration;
    private Timer? _timer;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (_expiration == null)
        {
            logger.LogInformation("Not running cleanup job as no expiration has been set.");
            return;
        }

        await RunCleanup(cancellationToken);
        _timer = new Timer(async (e) => await RunCleanup((CancellationToken)e!), cancellationToken, TimeSpan.Zero, _expiration.Timeout);
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _ = (_timer?.Change(Timeout.Infinite, 0));
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _timer?.Dispose();
    }

    private async Task RunCleanup(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Running cleanup job...");
            int numberOfRemovedFiles = await _expirationStore.RemoveExpiredFilesAsync(cancellationToken);
            logger.LogInformation("Removed {numberOfRemovedFiles} expired files. Scheduled to run again in {_expiration.Timeout.TotalMilliseconds} ms", numberOfRemovedFiles, _expiration.Timeout.TotalMilliseconds);
        }
        catch (Exception exception)
        {
            logger.LogWarning("Failed to run cleanup job: {exception.Message}", exception.Message);
        }
    }
}

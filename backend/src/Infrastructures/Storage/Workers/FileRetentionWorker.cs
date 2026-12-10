

using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Infrastructures.Storage.Workers;

internal sealed class FileRetentionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly StorageOptions _options;
    private readonly ILogger<FileRetentionWorker> _logger;

    public FileRetentionWorker(
        IServiceScopeFactory serviceScopeFactory,
        StorageOptions options,
        ILogger<FileRetentionWorker> logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _options = options;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(_options.Retention.WorkerIntervalMinutes);
        using var timer = new PeriodicTimer(interval);

        do
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "FileRetentionWorker: batch gagal diproses.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        await using var scope = _serviceScopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();
        var storageService = scope.ServiceProvider.GetRequiredService<IStorageService>();

        var now = DateTimeOffset.UtcNow;

        var pendingFiles = await db.PendingFileDeletions
            .Where(x =>
                x.ScheduledDeleteAt <= now &&
                x.RetryCount < _options.Retention.MaxRetryCount)
            .OrderBy(x => x.ScheduledDeleteAt)
            .Take(_options.Retention.BatchSize)
            .ToListAsync(ct);

        if (pendingFiles.Count == 0)
            return;

        foreach (var item in pendingFiles)
        {
            try
            {
                var result = await storageService.DeleteAsync(item.PublicId, ct);
                if (result.IsSuccess)
                {
                    db.PendingFileDeletions.Remove(item);
                    _logger.LogInformation("File '{PublicId}' berhasil dihapus dari storage.", item.PublicId);
                }
                else
                {
                    item.RecordFailure(result.Error.Description!);
                    _logger.LogWarning(
                        "Gagal menghapus file '{PublicId}' (retry {RetryCount}): {Error}",
                        item.PublicId,
                        item.RetryCount,
                        result.Error.Description);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                item.RecordFailure(ex.Message);
                _logger.LogWarning(
                    ex,
                    "Exception saat menghapus file '{PublicId}' (retry {RetryCount}).",
                    item.PublicId,
                    item.RetryCount);
            }
        }

        await db.SaveChangesAsync(ct);
    }
}

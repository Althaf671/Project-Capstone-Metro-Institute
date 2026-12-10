

using Handcraft.Api.SharedKernel.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Handcraft.Api.Infrastructures.Outbox;

internal sealed class OutboxRetentionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<OutboxRetentionWorker> _logger;
    private readonly OutboxOptions _options;

    public OutboxRetentionWorker(
        IServiceScopeFactory serviceScopeFactory,
        ILogger<OutboxRetentionWorker> logger,
        IOptions<OutboxOptions> options)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(_options.CleanupIntervalHours));

        do
        {
            try
            {
                await CleanUpAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogWarning(ex, "Outbox: pembersihan outbox messages gagal.");
            }
        } while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CleanUpAsync(CancellationToken ct)
    {
        await using var scope = _serviceScopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

        var cutOff = DateTimeOffset.UtcNow.AddDays(-_options.RetentionDays);

        var deleted = await db.OutboxMessages
            .Where(x => x.ProcessedAt != null && x.ProcessedAt < cutOff)
            .ExecuteDeleteAsync(ct);

        if (deleted > 0)
        {
            _logger.LogInformation(
                "Outbox retention: {DeletedCount} pesan outbox lama berhasil dihapus.",
                deleted);
        }
    }
}

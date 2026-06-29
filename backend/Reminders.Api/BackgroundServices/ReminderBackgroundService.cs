using Reminders.Application.Reminders;

namespace Reminders.Api.BackgroundServices;

public class ReminderBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReminderBackgroundService> _logger;
    private readonly TimeSpan _pollInterval;

    public ReminderBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<ReminderBackgroundService> logger,
        IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;

        var seconds = configuration.GetValue<int?>("ReminderProcessing:PollIntervalSeconds") ?? 10;
        _pollInterval = TimeSpan.FromSeconds(Math.Max(1, seconds));
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation(
            "Reminder background service started. Polling every {Seconds}s.",
            _pollInterval.TotalSeconds);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // A fresh DI scope per cycle gives us a fresh (scoped) DbContext,
                // avoiding the captive-dependency pitfall of a singleton hosted service.
                using var scope = _scopeFactory.CreateScope();

                var processor = scope.ServiceProvider
                    .GetRequiredService<ReminderProcessorService>();

                var processedCount = await processor.ProcessDueRemindersAsync(stoppingToken);

                if (processedCount > 0)
                {
                    _logger.LogInformation(
                        "Processed {ProcessedCount} due reminder(s).",
                        processedCount);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                // Isolate the cycle: a transient failure (e.g. "database is locked")
                // must not fault ExecuteAsync, which would stop the whole host.
                _logger.LogError(
                    ex,
                    "Unexpected error while processing due reminders. The service will continue on the next cycle.");
            }

            try
            {
                await Task.Delay(_pollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("Reminder background service stopping.");
    }
}

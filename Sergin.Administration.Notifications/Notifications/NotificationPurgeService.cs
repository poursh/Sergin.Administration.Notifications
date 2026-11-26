using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Sergin.Administration.Notifications.Application.Contracts;
using Sergin.Administration.Notifications.Infrastructure.Notifications;

namespace Sergin.Administration.Notifications.Notifications;

/// <summary>
/// Runs <see cref="NotificationPurger"/> every <see cref="NotificationOptions.PurgeInterval"/> for the life of the host,
/// like the outbox's purge loop: it waits first, a pass that throws is logged and retried after the same delay, and
/// cancellation on shutdown ends it quietly. Public so a test can find its registration and remove it.
/// </summary>
public sealed partial class NotificationPurgeService(
    IServiceProvider services,
    IOptions<NotificationOptions> options,
    ILogger<NotificationPurgeService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using PeriodicTimer timer = new(options.Value.PurgeInterval);

        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await using AsyncServiceScope scope = services.CreateAsyncScope();
                    int removed = await scope.ServiceProvider.GetRequiredService<NotificationPurger>().PurgeAsync(stoppingToken);

                    if (removed > 0)
                    {
                        LogPurged(removed);
                    }
                }
                catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
                {
                    LogFailed(exception);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Shutdown: the wait ends by throwing, which is the expected exit.
        }
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Notification purge removed {Count} notification(s).")]
    private partial void LogPurged(int count);

    [LoggerMessage(Level = LogLevel.Error, Message = "Notification purge failed; retrying after the purge interval.")]
    private partial void LogFailed(Exception exception);
}

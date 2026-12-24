using eShop.EventBus.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace eShop.IntegrationEventLogEF.Services;

public sealed class IntegrationEventLogRetryService(
    IServiceScopeFactory scopeFactory,
    ILogger<IntegrationEventLogRetryService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RetryFailedEventsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Failed to retry unpublished integration events");
            }

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }
    }

    private async Task RetryFailedEventsAsync(CancellationToken stoppingToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var eventLogService = scope.ServiceProvider.GetRequiredService<IIntegrationEventLogService>();
        var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();

        foreach (var logEvt in await eventLogService.RetrieveEventLogsToRetryAsync())
        {
            stoppingToken.ThrowIfCancellationRequested();

            try
            {
                await eventLogService.MarkEventAsInProgressAsync(logEvt.EventId);
                await eventBus.PublishAsync(logEvt.IntegrationEvent);
                await eventLogService.MarkEventAsPublishedAsync(logEvt.EventId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrying integration event {EventId}", logEvt.EventId);
                await eventLogService.MarkEventAsFailedAsync(logEvt.EventId);
            }
        }
    }
}

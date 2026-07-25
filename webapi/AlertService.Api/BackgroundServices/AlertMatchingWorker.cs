using AlertService.Application.Abstractions.Persistence;

namespace AlertService.Api.BackgroundServices;

public sealed class AlertMatchingWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<AlertMatchingWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingWorkAsync(stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Alert matching work processing failed.");
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
        }
    }

    private async Task ProcessPendingWorkAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var workRepository = scope.ServiceProvider.GetRequiredService<IBackgroundWorkRepository>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var pendingItems = await workRepository.GetPendingAsync(cancellationToken);

        foreach (var workItem in pendingItems)
        {
            logger.LogInformation("Alert matching work item {WorkItemId} received for event {EventId}.", workItem.Id, workItem.EventId);
            workItem.MarkCompleted();
        }

        if (pendingItems.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

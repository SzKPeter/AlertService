using AlertService.Application.Abstractions.Persistence;
using AlertService.Application.Notifications;
using System.Net;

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
        var eventRepository = scope.ServiceProvider.GetRequiredService<IWorldEventRepository>();
        var topicRepository = scope.ServiceProvider.GetRequiredService<IAlertTopicRepository>();
        var subscriptionRepository = scope.ServiceProvider.GetRequiredService<IUserTopicSubscriptionRepository>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailNotificationSender>();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        var pendingItems = await workRepository.GetPendingAsync(cancellationToken);

        foreach (var workItem in pendingItems)
        {
            var worldEvent = await eventRepository.GetByIdAsync(workItem.EventId, cancellationToken)
                ?? throw new InvalidOperationException($"Event {workItem.EventId} was not found.");
            var matchingTopics = await topicRepository.GetEnabledByCategoryAsync(worldEvent.Category, cancellationToken);
            var subscriptions = await subscriptionRepository.GetForTopicIdsAsync(matchingTopics.Select(topic => topic.Id), cancellationToken);
            var destinations = subscriptions
                .Where(subscription => !string.IsNullOrWhiteSpace(subscription.EmailAddress))
                .Select(subscription => subscription.EmailAddress!)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var destination in destinations)
            {
                await emailSender.SendAsync(new EmailNotification(
                    destination,
                    $"{worldEvent.Severity}: {worldEvent.Title}",
                    $"<h1>{WebUtility.HtmlEncode(worldEvent.Title)}</h1><p>{WebUtility.HtmlEncode(worldEvent.Description ?? string.Empty)}</p><p>Category: {worldEvent.Category} · Severity: {worldEvent.Severity}</p>"), cancellationToken);
            }

            logger.LogInformation("Alert matching work item {WorkItemId} processed {RecipientCount} email recipient(s).", workItem.Id, destinations.Count());
            workItem.MarkCompleted();
        }

        if (pendingItems.Count > 0)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

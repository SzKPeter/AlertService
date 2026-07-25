using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Channels;
using AlertService.Domain.Subscriptions;

namespace AlertService.Application.Subscriptions;

public sealed class UserSubscriptionService(
    IAlertTopicRepository topicRepository,
    INotificationChannelRepository channelRepository,
    IUserTopicSubscriptionRepository subscriptionRepository,
    IUnitOfWork unitOfWork) : IUserSubscriptionService
{
    public async Task<UserSubscriptionSettingsDto> GetAsync(Guid userId, CancellationToken cancellationToken)
    {
        var subscriptions = await subscriptionRepository.GetForUserAsync(userId, cancellationToken);
        return new UserSubscriptionSettingsDto(
            subscriptions.Select(subscription => subscription.TopicId).ToList(),
            subscriptions.Select(subscription => subscription.EmailAddress).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)),
            subscriptions.Select(subscription => subscription.SlackWebhookUrl).FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)));
    }

    public async Task SaveAsync(Guid userId, SaveUserSubscriptionSettingsCommand command, CancellationToken cancellationToken)
    {
        var topicIds = command.TopicIds.Distinct().ToList();
        if (topicIds.Count == 0) throw new ArgumentException("Select at least one topic.");
        if (string.IsNullOrWhiteSpace(command.EmailAddress) && string.IsNullOrWhiteSpace(command.SlackWebhookUrl))
            throw new ArgumentException("Provide an email address or a Slack webhook URL.");

        var topics = await topicRepository.GetByIdsAsync(topicIds, cancellationToken);
        if (topics.Count != topicIds.Count || topics.Any(topic => !topic.IsEnabled))
            throw new ArgumentException("One or more selected topics are unavailable.");

        var enabledChannels = await channelRepository.GetEnabledAsync(cancellationToken);
        if (!string.IsNullOrWhiteSpace(command.EmailAddress) && !enabledChannels.Any(channel => channel.Type == NotificationChannelType.Email))
            throw new ArgumentException("Email delivery is currently unavailable.");
        if (!string.IsNullOrWhiteSpace(command.SlackWebhookUrl) && !enabledChannels.Any(channel => channel.Type == NotificationChannelType.SlackWebhook))
            throw new ArgumentException("Slack delivery is currently unavailable.");

        var existing = await subscriptionRepository.GetForUserAsync(userId, cancellationToken);
        subscriptionRepository.RemoveRange(existing);
        var subscriptions = topicIds.Select(topicId => new UserTopicSubscription(
            userId,
            topicId,
            string.IsNullOrWhiteSpace(command.EmailAddress) ? null : command.EmailAddress.Trim(),
            string.IsNullOrWhiteSpace(command.SlackWebhookUrl) ? null : command.SlackWebhookUrl.Trim()));
        await subscriptionRepository.AddRangeAsync(subscriptions, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}

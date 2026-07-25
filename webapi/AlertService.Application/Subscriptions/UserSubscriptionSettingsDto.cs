namespace AlertService.Application.Subscriptions;

public sealed record UserSubscriptionSettingsDto(IReadOnlyList<Guid> TopicIds, string? EmailAddress, string? SlackWebhookUrl);

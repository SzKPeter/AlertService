namespace AlertService.Application.Subscriptions;

public sealed record SaveUserSubscriptionSettingsCommand(IReadOnlyList<Guid> TopicIds, string? EmailAddress, string? SlackWebhookUrl);

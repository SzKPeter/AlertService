using System.ComponentModel.DataAnnotations;

namespace AlertService.Api.Contracts.Subscriptions;

public sealed class SaveSubscriptionSettingsRequest
{
    [Required] public IReadOnlyList<Guid> TopicIds { get; init; } = [];
    [EmailAddress, MaxLength(254)] public string? EmailAddress { get; init; }
    [Url, MaxLength(2048)] public string? SlackWebhookUrl { get; init; }
}

using System.ComponentModel.DataAnnotations;
using AlertService.Domain.Channels;

namespace AlertService.Api.Contracts.Admin;

public sealed class SaveNotificationChannelRequest
{
    [Required, MaxLength(120)] public string Name { get; init; } = string.Empty;
    [Required] public NotificationChannelType? Type { get; init; }
    public bool IsEnabled { get; init; } = true;
}

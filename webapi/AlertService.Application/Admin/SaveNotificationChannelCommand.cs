using AlertService.Domain.Channels;

namespace AlertService.Application.Admin;

public sealed record SaveNotificationChannelCommand(string Name, NotificationChannelType Type, bool IsEnabled);

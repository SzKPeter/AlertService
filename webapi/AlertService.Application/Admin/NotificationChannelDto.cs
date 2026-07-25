namespace AlertService.Application.Admin;

public sealed record NotificationChannelDto(Guid Id, string Name, string Type, bool IsEnabled);

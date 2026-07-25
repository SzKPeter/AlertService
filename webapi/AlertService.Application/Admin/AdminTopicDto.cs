namespace AlertService.Application.Admin;

public sealed record AdminTopicDto(Guid Id, string Name, string Description, string Category, bool IsEnabled);

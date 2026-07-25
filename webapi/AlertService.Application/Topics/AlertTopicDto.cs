namespace AlertService.Application.Topics;

public sealed record AlertTopicDto(Guid Id, string Name, string Description, string Category);

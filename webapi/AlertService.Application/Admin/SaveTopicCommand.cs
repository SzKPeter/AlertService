using AlertService.Domain.Topics;

namespace AlertService.Application.Admin;

public sealed record SaveTopicCommand(string Name, string Description, EventCategory Category, bool IsEnabled);

using AlertService.Domain.Events;
using AlertService.Domain.Topics;

namespace AlertService.Application.Events;

public sealed record IngestEventCommand(
    string Source,
    string ExternalId,
    string Title,
    string? Description,
    EventCategory Category,
    EventSeverity Severity,
    DateTimeOffset OccurredUtc);

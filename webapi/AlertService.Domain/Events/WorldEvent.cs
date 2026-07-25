using AlertService.Domain.Topics;

namespace AlertService.Domain.Events;

public sealed class WorldEvent
{
    private WorldEvent()
    {
    }

    public WorldEvent(
        string source,
        string externalId,
        string title,
        string? description,
        EventCategory category,
        EventSeverity severity,
        DateTimeOffset occurredUtc)
    {
        Id = Guid.NewGuid();
        Source = source;
        ExternalId = externalId;
        Title = title;
        Description = description;
        Category = category;
        Severity = severity;
        OccurredUtc = occurredUtc;
        ReceivedUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Source { get; private set; } = string.Empty;
    public string ExternalId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public EventCategory Category { get; private set; }
    public EventSeverity Severity { get; private set; }
    public DateTimeOffset OccurredUtc { get; private set; }
    public DateTimeOffset ReceivedUtc { get; private set; }
}

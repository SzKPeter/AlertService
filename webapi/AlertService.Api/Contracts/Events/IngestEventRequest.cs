using System.ComponentModel.DataAnnotations;
using AlertService.Domain.Events;
using AlertService.Domain.Topics;

namespace AlertService.Api.Contracts.Events;

public sealed class IngestEventRequest
{
    [Required]
    [MaxLength(120)]
    public string Source { get; init; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string ExternalId { get; init; } = string.Empty;

    [Required]
    [MaxLength(300)]
    public string Title { get; init; } = string.Empty;

    [MaxLength(4000)]
    public string? Description { get; init; }

    [Required]
    public EventCategory? Category { get; init; }

    [Required]
    public EventSeverity? Severity { get; init; }

    [Required]
    public DateTimeOffset? OccurredUtc { get; init; }
}

using System.ComponentModel.DataAnnotations;
using AlertService.Domain.Topics;

namespace AlertService.Api.Contracts.Admin;

public sealed class SaveTopicRequest
{
    [Required, MaxLength(120)] public string Name { get; init; } = string.Empty;
    [Required, MaxLength(500)] public string Description { get; init; } = string.Empty;
    [Required] public EventCategory? Category { get; init; }
    public bool IsEnabled { get; init; } = true;
}

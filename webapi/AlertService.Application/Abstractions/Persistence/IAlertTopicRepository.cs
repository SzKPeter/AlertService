using AlertService.Domain.Topics;

namespace AlertService.Application.Abstractions.Persistence;

public interface IAlertTopicRepository
{
    Task<IReadOnlyList<AlertTopic>> GetEnabledAsync(CancellationToken cancellationToken);
}

using AlertService.Domain.Topics;

namespace AlertService.Application.Abstractions.Persistence;

public interface IAlertTopicRepository
{
    Task<IReadOnlyList<AlertTopic>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertTopic>> GetEnabledAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertTopic>> GetEnabledByCategoryAsync(EventCategory category, CancellationToken cancellationToken);
    Task<IReadOnlyList<AlertTopic>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
    Task<AlertTopic?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(AlertTopic topic, CancellationToken cancellationToken);
    void Remove(AlertTopic topic);
}

using AlertService.Domain.Subscriptions;

namespace AlertService.Application.Abstractions.Persistence;

public interface IUserTopicSubscriptionRepository
{
    Task<IReadOnlyList<UserTopicSubscription>> GetForUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserTopicSubscription>> GetForTopicIdsAsync(IEnumerable<Guid> topicIds, CancellationToken cancellationToken);
    Task AddRangeAsync(IEnumerable<UserTopicSubscription> subscriptions, CancellationToken cancellationToken);
    void RemoveRange(IEnumerable<UserTopicSubscription> subscriptions);
}

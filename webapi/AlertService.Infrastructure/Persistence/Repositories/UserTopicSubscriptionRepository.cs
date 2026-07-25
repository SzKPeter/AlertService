using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Subscriptions;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class UserTopicSubscriptionRepository(AlertServiceDbContext dbContext) : IUserTopicSubscriptionRepository
{
    public async Task<IReadOnlyList<UserTopicSubscription>> GetForUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await dbContext.UserTopicSubscriptions.Where(subscription => subscription.UserId == userId).ToListAsync(cancellationToken);

    public Task AddRangeAsync(IEnumerable<UserTopicSubscription> subscriptions, CancellationToken cancellationToken) =>
        dbContext.UserTopicSubscriptions.AddRangeAsync(subscriptions, cancellationToken);

    public void RemoveRange(IEnumerable<UserTopicSubscription> subscriptions) =>
        dbContext.UserTopicSubscriptions.RemoveRange(subscriptions);
}

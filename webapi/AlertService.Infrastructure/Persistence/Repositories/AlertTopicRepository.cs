using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Topics;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class AlertTopicRepository(AlertServiceDbContext dbContext) : IAlertTopicRepository
{
    public async Task<IReadOnlyList<AlertTopic>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.AlertTopics.OrderBy(topic => topic.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AlertTopic>> GetEnabledAsync(CancellationToken cancellationToken) =>
        await dbContext.AlertTopics
            .AsNoTracking()
            .Where(topic => topic.IsEnabled)
            .OrderBy(topic => topic.Name)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AlertTopic>> GetEnabledByCategoryAsync(EventCategory category, CancellationToken cancellationToken) =>
        await dbContext.AlertTopics
            .Where(topic => topic.IsEnabled && topic.Category == category)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<AlertTopic>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var topicIds = ids.ToList();
        return await dbContext.AlertTopics.Where(topic => topicIds.Contains(topic.Id)).ToListAsync(cancellationToken);
    }

    public Task<AlertTopic?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.AlertTopics.SingleOrDefaultAsync(topic => topic.Id == id, cancellationToken);

    public Task AddAsync(AlertTopic topic, CancellationToken cancellationToken) =>
        dbContext.AlertTopics.AddAsync(topic, cancellationToken).AsTask();

    public void Remove(AlertTopic topic) => dbContext.AlertTopics.Remove(topic);
}

using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Topics;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class AlertTopicRepository(AlertServiceDbContext dbContext) : IAlertTopicRepository
{
    public async Task<IReadOnlyList<AlertTopic>> GetEnabledAsync(CancellationToken cancellationToken) =>
        await dbContext.AlertTopics
            .AsNoTracking()
            .Where(topic => topic.IsEnabled)
            .OrderBy(topic => topic.Name)
            .ToListAsync(cancellationToken);
}

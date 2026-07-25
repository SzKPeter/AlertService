using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Processing;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class BackgroundWorkRepository(AlertServiceDbContext dbContext) : IBackgroundWorkRepository
{
    public Task AddAsync(BackgroundWorkItem workItem, CancellationToken cancellationToken) =>
        dbContext.BackgroundWorkItems.AddAsync(workItem, cancellationToken).AsTask();

    public async Task<IReadOnlyList<BackgroundWorkItem>> GetPendingAsync(CancellationToken cancellationToken) =>
        await dbContext.BackgroundWorkItems
            .Where(workItem => workItem.Status == BackgroundWorkStatus.Pending)
            .Take(25)
            .ToListAsync(cancellationToken);
}

using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class WorldEventRepository(AlertServiceDbContext dbContext) : IWorldEventRepository
{
    public Task AddAsync(WorldEvent worldEvent, CancellationToken cancellationToken) =>
        dbContext.WorldEvents.AddAsync(worldEvent, cancellationToken).AsTask();

    public Task<WorldEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.WorldEvents.SingleOrDefaultAsync(worldEvent => worldEvent.Id == id, cancellationToken);
}

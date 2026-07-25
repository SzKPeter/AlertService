using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Events;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class WorldEventRepository(AlertServiceDbContext dbContext) : IWorldEventRepository
{
    public Task AddAsync(WorldEvent worldEvent, CancellationToken cancellationToken) =>
        dbContext.WorldEvents.AddAsync(worldEvent, cancellationToken).AsTask();
}

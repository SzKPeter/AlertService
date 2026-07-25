using AlertService.Domain.Events;

namespace AlertService.Application.Abstractions.Persistence;

public interface IWorldEventRepository
{
    Task AddAsync(WorldEvent worldEvent, CancellationToken cancellationToken);
}

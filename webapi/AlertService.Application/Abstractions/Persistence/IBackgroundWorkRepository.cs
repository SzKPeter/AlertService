using AlertService.Domain.Processing;

namespace AlertService.Application.Abstractions.Persistence;

public interface IBackgroundWorkRepository
{
    Task AddAsync(BackgroundWorkItem workItem, CancellationToken cancellationToken);
    Task<IReadOnlyList<BackgroundWorkItem>> GetPendingAsync(CancellationToken cancellationToken);
}

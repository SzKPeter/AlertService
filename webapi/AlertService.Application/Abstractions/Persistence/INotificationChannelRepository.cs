using AlertService.Domain.Channels;

namespace AlertService.Application.Abstractions.Persistence;

public interface INotificationChannelRepository
{
    Task<IReadOnlyList<NotificationChannel>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<NotificationChannel>> GetEnabledAsync(CancellationToken cancellationToken);
    Task<NotificationChannel?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(NotificationChannel channel, CancellationToken cancellationToken);
    void Remove(NotificationChannel channel);
}

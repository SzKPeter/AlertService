using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Channels;
using Microsoft.EntityFrameworkCore;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class NotificationChannelRepository(AlertServiceDbContext dbContext) : INotificationChannelRepository
{
    public async Task<IReadOnlyList<NotificationChannel>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.NotificationChannels.OrderBy(channel => channel.Name).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<NotificationChannel>> GetEnabledAsync(CancellationToken cancellationToken) =>
        await dbContext.NotificationChannels.Where(channel => channel.IsEnabled).OrderBy(channel => channel.Name).ToListAsync(cancellationToken);

    public Task<NotificationChannel?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.NotificationChannels.SingleOrDefaultAsync(channel => channel.Id == id, cancellationToken);

    public Task AddAsync(NotificationChannel channel, CancellationToken cancellationToken) =>
        dbContext.NotificationChannels.AddAsync(channel, cancellationToken).AsTask();

    public void Remove(NotificationChannel channel) => dbContext.NotificationChannels.Remove(channel);
}

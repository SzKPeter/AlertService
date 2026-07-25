using AlertService.Application.Abstractions.Persistence;

namespace AlertService.Infrastructure.Persistence.Repositories;

public sealed class UnitOfWork(AlertServiceDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken) =>
        await dbContext.SaveChangesAsync(cancellationToken);
}

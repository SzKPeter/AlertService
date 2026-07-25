using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Events;
using AlertService.Domain.Processing;

namespace AlertService.Application.Events;

public sealed class EventIngestionService(
    IWorldEventRepository eventRepository,
    IBackgroundWorkRepository workRepository,
    IUnitOfWork unitOfWork) : IEventIngestionService
{
    public async Task<IngestEventResult> IngestAsync(IngestEventCommand command, CancellationToken cancellationToken)
    {
        var worldEvent = new WorldEvent(
            command.Source.Trim(),
            command.ExternalId.Trim(),
            command.Title.Trim(),
            command.Description?.Trim(),
            command.Category,
            command.Severity,
            command.OccurredUtc);

        await eventRepository.AddAsync(worldEvent, cancellationToken);
        await workRepository.AddAsync(new BackgroundWorkItem(worldEvent.Id), cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new IngestEventResult(worldEvent.Id);
    }
}

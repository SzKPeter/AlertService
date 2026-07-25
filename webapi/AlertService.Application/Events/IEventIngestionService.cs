namespace AlertService.Application.Events;

public interface IEventIngestionService
{
    Task<IngestEventResult> IngestAsync(IngestEventCommand command, CancellationToken cancellationToken);
}

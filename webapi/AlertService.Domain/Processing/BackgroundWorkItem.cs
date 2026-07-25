namespace AlertService.Domain.Processing;

public sealed class BackgroundWorkItem
{
    private BackgroundWorkItem()
    {
    }

    public BackgroundWorkItem(Guid eventId)
    {
        Id = Guid.NewGuid();
        EventId = eventId;
        Status = BackgroundWorkStatus.Pending;
        CreatedUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid EventId { get; private set; }
    public BackgroundWorkStatus Status { get; private set; }
    public DateTimeOffset CreatedUtc { get; private set; }
    public DateTimeOffset? CompletedUtc { get; private set; }

    public void MarkCompleted() =>
        (Status, CompletedUtc) = (BackgroundWorkStatus.Completed, DateTimeOffset.UtcNow);
}

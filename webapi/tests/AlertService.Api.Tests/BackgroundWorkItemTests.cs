using AlertService.Domain.Processing;

namespace AlertService.Api.Tests;

public sealed class BackgroundWorkItemTests
{
    [Fact]
    public void MarkCompleted_sets_the_completed_status_and_timestamp()
    {
        var workItem = new BackgroundWorkItem(Guid.NewGuid());

        workItem.MarkCompleted();

        Assert.Equal(BackgroundWorkStatus.Completed, workItem.Status);
        Assert.NotNull(workItem.CompletedUtc);
    }
}

namespace AlertService.Application.Topics;

public interface IAlertTopicService
{
    Task<IReadOnlyList<AlertTopicDto>> GetEnabledAsync(CancellationToken cancellationToken);
}

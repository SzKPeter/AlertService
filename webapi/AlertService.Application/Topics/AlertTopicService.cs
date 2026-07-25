using AlertService.Application.Abstractions.Persistence;

namespace AlertService.Application.Topics;

public sealed class AlertTopicService(IAlertTopicRepository repository) : IAlertTopicService
{
    public async Task<IReadOnlyList<AlertTopicDto>> GetEnabledAsync(CancellationToken cancellationToken)
    {
        var topics = await repository.GetEnabledAsync(cancellationToken);

        return topics
            .Select(topic => new AlertTopicDto(
                topic.Id,
                topic.Name,
                topic.Description,
                topic.Category.ToString()))
            .ToList();
    }
}

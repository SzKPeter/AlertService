using AlertService.Application.Abstractions.Persistence;
using AlertService.Domain.Channels;
using AlertService.Domain.Topics;

namespace AlertService.Application.Admin;

public sealed class AdminCatalogService(
    IAlertTopicRepository topicRepository,
    INotificationChannelRepository channelRepository,
    IUnitOfWork unitOfWork) : IAdminCatalogService
{
    public async Task<IReadOnlyList<AdminTopicDto>> GetTopicsAsync(CancellationToken cancellationToken) =>
        (await topicRepository.GetAllAsync(cancellationToken)).Select(Map).ToList();

    public async Task<AdminTopicDto> CreateTopicAsync(SaveTopicCommand command, CancellationToken cancellationToken)
    {
        var topic = new AlertTopic(command.Name.Trim(), command.Description.Trim(), command.Category);
        if (!command.IsEnabled)
        {
            topic.Update(topic.Name, topic.Description, topic.Category, false);
        }

        await topicRepository.AddAsync(topic, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(topic);
    }

    public async Task<bool> UpdateTopicAsync(Guid id, SaveTopicCommand command, CancellationToken cancellationToken)
    {
        var topic = await topicRepository.GetByIdAsync(id, cancellationToken);
        if (topic is null) return false;
        topic.Update(command.Name.Trim(), command.Description.Trim(), command.Category, command.IsEnabled);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteTopicAsync(Guid id, CancellationToken cancellationToken)
    {
        var topic = await topicRepository.GetByIdAsync(id, cancellationToken);
        if (topic is null) return false;
        topicRepository.Remove(topic);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<IReadOnlyList<NotificationChannelDto>> GetChannelsAsync(CancellationToken cancellationToken) =>
        (await channelRepository.GetAllAsync(cancellationToken)).Select(Map).ToList();

    public async Task<NotificationChannelDto> CreateChannelAsync(SaveNotificationChannelCommand command, CancellationToken cancellationToken)
    {
        var channel = new NotificationChannel(command.Name.Trim(), command.Type);
        if (!command.IsEnabled) channel.Update(channel.Name, channel.Type, false);
        await channelRepository.AddAsync(channel, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(channel);
    }

    public async Task<bool> UpdateChannelAsync(Guid id, SaveNotificationChannelCommand command, CancellationToken cancellationToken)
    {
        var channel = await channelRepository.GetByIdAsync(id, cancellationToken);
        if (channel is null) return false;
        channel.Update(command.Name.Trim(), command.Type, command.IsEnabled);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteChannelAsync(Guid id, CancellationToken cancellationToken)
    {
        var channel = await channelRepository.GetByIdAsync(id, cancellationToken);
        if (channel is null) return false;
        channelRepository.Remove(channel);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static AdminTopicDto Map(AlertTopic topic) => new(topic.Id, topic.Name, topic.Description, topic.Category.ToString(), topic.IsEnabled);
    private static NotificationChannelDto Map(NotificationChannel channel) => new(channel.Id, channel.Name, channel.Type.ToString(), channel.IsEnabled);
}

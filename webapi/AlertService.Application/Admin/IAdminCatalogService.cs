namespace AlertService.Application.Admin;

public interface IAdminCatalogService
{
    Task<IReadOnlyList<AdminTopicDto>> GetTopicsAsync(CancellationToken cancellationToken);
    Task<AdminTopicDto> CreateTopicAsync(SaveTopicCommand command, CancellationToken cancellationToken);
    Task<bool> UpdateTopicAsync(Guid id, SaveTopicCommand command, CancellationToken cancellationToken);
    Task<bool> DeleteTopicAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<NotificationChannelDto>> GetChannelsAsync(CancellationToken cancellationToken);
    Task<NotificationChannelDto> CreateChannelAsync(SaveNotificationChannelCommand command, CancellationToken cancellationToken);
    Task<bool> UpdateChannelAsync(Guid id, SaveNotificationChannelCommand command, CancellationToken cancellationToken);
    Task<bool> DeleteChannelAsync(Guid id, CancellationToken cancellationToken);
}

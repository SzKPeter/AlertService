namespace AlertService.Application.Subscriptions;

public interface IUserSubscriptionService
{
    Task<UserSubscriptionSettingsDto> GetAsync(Guid userId, CancellationToken cancellationToken);
    Task SaveAsync(Guid userId, SaveUserSubscriptionSettingsCommand command, CancellationToken cancellationToken);
}

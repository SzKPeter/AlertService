namespace AlertService.Application.Notifications;

public interface IEmailNotificationSender
{
    Task SendAsync(EmailNotification notification, CancellationToken cancellationToken);
}

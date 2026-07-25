using AlertService.Application.Notifications;
using Microsoft.Extensions.Options;
using Resend;

namespace AlertService.Api.Notifications;

public sealed class ResendEmailNotificationSender(IResend resend, IOptions<ResendOptions> options) : IEmailNotificationSender
{
    public async Task SendAsync(EmailNotification notification, CancellationToken cancellationToken)
    {
        var configuration = options.Value;
        if (string.IsNullOrWhiteSpace(configuration.ApiKey) || configuration.ApiKey == "REPLACE_WITH_RESEND_API_KEY")
        {
            throw new InvalidOperationException("Configure Resend:ApiKey before sending email notifications.");
        }

        var message = new EmailMessage
        {
            From = $"{configuration.FromName} <{configuration.FromEmail}>",
            Subject = notification.Subject,
            HtmlBody = notification.HtmlBody
        };
        message.To.Add(notification.To);
        await resend.EmailSendAsync(message, cancellationToken);
    }
}

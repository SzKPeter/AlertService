namespace AlertService.Application.Notifications;

public sealed record EmailNotification(string To, string Subject, string HtmlBody);

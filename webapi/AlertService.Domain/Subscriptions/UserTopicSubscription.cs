namespace AlertService.Domain.Subscriptions;

public sealed class UserTopicSubscription
{
    private UserTopicSubscription()
    {
    }

    public UserTopicSubscription(Guid userId, Guid topicId, string? emailAddress, string? slackWebhookUrl)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        TopicId = topicId;
        EmailAddress = emailAddress;
        SlackWebhookUrl = slackWebhookUrl;
        CreatedUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TopicId { get; private set; }
    public string? EmailAddress { get; private set; }
    public string? SlackWebhookUrl { get; private set; }
    public DateTimeOffset CreatedUtc { get; private set; }
}

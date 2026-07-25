namespace AlertService.Domain.Topics;

public sealed class AlertTopic
{
    private AlertTopic()
    {
    }

    public AlertTopic(string name, string description, EventCategory category)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Category = category;
        IsEnabled = true;
        CreatedUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public EventCategory Category { get; private set; }
    public bool IsEnabled { get; private set; }
    public DateTimeOffset CreatedUtc { get; private set; }

    public void Update(string name, string description, EventCategory category, bool isEnabled)
    {
        Name = name;
        Description = description;
        Category = category;
        IsEnabled = isEnabled;
    }
}

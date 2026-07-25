namespace AlertService.Domain.Channels;

public sealed class NotificationChannel
{
    private NotificationChannel()
    {
    }

    public NotificationChannel(string name, NotificationChannelType type)
    {
        Id = Guid.NewGuid();
        Name = name;
        Type = type;
        IsEnabled = true;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public NotificationChannelType Type { get; private set; }
    public bool IsEnabled { get; private set; }

    public void Update(string name, NotificationChannelType type, bool isEnabled)
    {
        Name = name;
        Type = type;
        IsEnabled = isEnabled;
    }
}

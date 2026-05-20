using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Requests;

public class SendNotificationRequest
{
    public NotificationChannel Channel { get; set; }
    public string Recipient { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}

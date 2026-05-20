using StrategyPattern.Notifications.Api.Contracts;
using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Strategies;

public class WhatsAppNotificationStrategy : INotificationStrategy
{
    public NotificationChannel Channel => NotificationChannel.WhatsApp;

    public Task<NotificationResult> SendAsync(string recipient, string message)
    {
        return Task.FromResult(new NotificationResult
        {
            Channel = "WhatsApp",
            Recipient = recipient,
            Message = message,
            SentAtUtc = DateTime.UtcNow
        });
    }
}

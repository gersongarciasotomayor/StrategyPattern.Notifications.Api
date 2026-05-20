using StrategyPattern.Notifications.Api.Contracts;
using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Strategies;

public class EmailNotificationStrategy : INotificationStrategy
{
    public NotificationChannel Channel => NotificationChannel.Email;

    public Task<NotificationResult> SendAsync(string recipient, string message)
    {
        return Task.FromResult(new NotificationResult
        {
            Channel = "Email",
            Recipient = recipient,
            Message = message,
            SentAtUtc = DateTime.UtcNow
        });
    }
}

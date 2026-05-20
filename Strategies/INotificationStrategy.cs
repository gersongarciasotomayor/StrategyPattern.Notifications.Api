using StrategyPattern.Notifications.Api.Contracts;
using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Strategies;

public interface INotificationStrategy
{
    NotificationChannel Channel { get; }
    Task<NotificationResult> SendAsync(string recipient, string message);
}

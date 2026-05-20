using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Strategies;

public interface INotificationStrategyResolver
{
    INotificationStrategy Resolve(NotificationChannel channel);
}

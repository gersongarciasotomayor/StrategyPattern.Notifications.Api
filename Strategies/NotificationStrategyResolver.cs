using StrategyPattern.Notifications.Api.Enums;

namespace StrategyPattern.Notifications.Api.Strategies;

public class NotificationStrategyResolver : INotificationStrategyResolver
{
    private readonly IEnumerable<INotificationStrategy> _strategies;

    public NotificationStrategyResolver(IEnumerable<INotificationStrategy> strategies)
    {
        _strategies = strategies;
    }

    public INotificationStrategy Resolve(NotificationChannel channel)
    {
        var strategy = _strategies.FirstOrDefault(s => s.Channel == channel);

        if (strategy is null)
        {
            throw new InvalidOperationException($"No strategy was found for channel '{channel}'.");
        }

        return strategy;
    }
}

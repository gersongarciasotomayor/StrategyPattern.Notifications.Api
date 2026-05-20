using StrategyPattern.Notifications.Api.Contracts;
using StrategyPattern.Notifications.Api.Requests;
using StrategyPattern.Notifications.Api.Strategies;

namespace StrategyPattern.Notifications.Api.Services;

public class NotificationApplicationService : INotificationApplicationService
{
    private readonly INotificationStrategyResolver _notificationStrategyResolver;

    public NotificationApplicationService(INotificationStrategyResolver notificationStrategyResolver)
    {
        _notificationStrategyResolver = notificationStrategyResolver;
    }

    public async Task<NotificationResult> SendAsync(SendNotificationRequest request)
    {
        var strategy = _notificationStrategyResolver.Resolve(request.Channel);

        return await strategy.SendAsync(request.Recipient, request.Message);
    }
}

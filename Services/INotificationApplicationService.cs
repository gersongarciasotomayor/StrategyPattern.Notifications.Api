using StrategyPattern.Notifications.Api.Contracts;
using StrategyPattern.Notifications.Api.Requests;

namespace StrategyPattern.Notifications.Api.Services;

public interface INotificationApplicationService
{
    Task<NotificationResult> SendAsync(SendNotificationRequest request);
}

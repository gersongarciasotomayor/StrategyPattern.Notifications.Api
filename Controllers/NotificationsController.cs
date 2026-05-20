using Microsoft.AspNetCore.Mvc;
using StrategyPattern.Notifications.Api.Requests;
using StrategyPattern.Notifications.Api.Services;

namespace StrategyPattern.Notifications.Api.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationApplicationService _notificationApplicationService;

    public NotificationsController(INotificationApplicationService notificationApplicationService)
    {
        _notificationApplicationService = notificationApplicationService;
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendNotificationRequest request)
    {
        var response = await _notificationApplicationService.SendAsync(request);

        return Ok(response);
    }
}

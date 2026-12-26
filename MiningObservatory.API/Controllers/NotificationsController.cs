using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MiningObservatory.BLL.Services;
using System.Security.Claims;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notificationService;

    public NotificationsController(NotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    // GET: api/notifications/unread
    [HttpGet("unread")]
    public async Task<IActionResult> GetUnreadNotifications()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var notifications = await _notificationService.GetUnreadNotificationsAsync(userId);
        return Ok(notifications);
    }

    // GET: api/notifications/all?pageNumber=1&pageSize=10
    [HttpGet("all")]
    public async Task<IActionResult> GetAllNotifications(int pageNumber = 1, int pageSize = 10)
    {
        var userId = User.FindFirstValue("uid");
        var notifications = await _notificationService.GetAllNotificationsForUserAsync(userId, pageNumber, pageSize);
        var totalCount = await _notificationService.GetTotalCount(userId);
        return Ok(new {
            totalCount= totalCount,
            notifications = notifications
        });
    }

    // PUT: api/notifications/read/{notificationId}
    [HttpPut("read/{notificationId}")]
    public async Task<IActionResult> MarkAsRead(int notificationId)
    {
        var userId = User.FindFirstValue("uid");
        await _notificationService.MarkAsReadAsync(notificationId, userId);
        return NoContent();
    }
    // PUT: api/notifications/readall
    [HttpPut("readall")]
    public async Task<IActionResult> MarkAllAsRead()
    {
        var userId = User.FindFirstValue("uid");
        if (string.IsNullOrEmpty(userId))
            return Unauthorized();

        await _notificationService.MarkAllAsReadAsync(userId);
        return NoContent();
    }


    [HttpGet("unread/count")]
    public async Task<IActionResult> GetUnreadNotificationCount()
    {
        var userId = User.FindFirstValue("uid");
        var count = await _notificationService.GetUnreadNotificationCountAsync(userId);
        return Ok(new { count });
    }



}

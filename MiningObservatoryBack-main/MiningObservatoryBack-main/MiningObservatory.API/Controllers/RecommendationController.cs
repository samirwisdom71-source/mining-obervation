using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MiningObservatory.API.notifications;
using MiningObservatory.BLL.DTOs.Recommendation;
using MiningObservatory.BLL.Interfaces;
using MiningObservatory.BLL.Services;
using MiningObservatory.DAL.Entities;

namespace MiningObservatory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecommendationController : Controller
    {
        public RecommendationController(IRecommendationService recommendationService, UserManager<ApplicationUser> userManager, IHubContext<AppHub> hubContext, NotificationService notificationService)

        {
            _recommendationService = recommendationService;
            _userManager = userManager;
            _hubContext = hubContext;
            _notificationService = notificationService;
        }

        public IRecommendationService _recommendationService { get; }
        public UserManager<ApplicationUser> _userManager { get; }
        public IHubContext<AppHub> _hubContext { get; }
        public NotificationService _notificationService { get; }

        [HttpPost]
        public async Task<IActionResult> Add(RecommendationDto recommendationDto)
        {
            await _recommendationService.AddRecommendationAsync(recommendationDto);

            // إعداد بيانات الإشعار
            var title = "استفسار جديد من زائر";
            var message = $"تم إرسال استفسار جديد بعنوان: {recommendationDto.Title}";
            var type = "Inquiry";
            var actionUrl = "/admin/inquiries"; // حدّد الصفحة المناسبة
            var timestamp = DateTime.UtcNow;

            // إشعار فوري عبر SignalR للمجموعة
            await _hubContext.Clients.Group("AdminsOnly").SendAsync("ReceiveNotification", new
            {
                Title = title,
                Message = message,
                SenderUserId = (string?)null,
                CreatedAt = timestamp,
                ActionUrl = actionUrl,
                Type = type,
                IsRead = false
            });

            var adminUsers = await _userManager.GetUsersInRoleAsync("admin");
            var accountManagers = await _userManager.GetUsersInRoleAsync("accountManager");

            var recipients = adminUsers
                .Concat(accountManagers)
                .Select(u => u.Id)
                .Distinct()
                .ToList();

            // حفظ الإشعار في قاعدة البيانات
            await _notificationService.SendNotificationToUsersAsync(
                title,
                message,
                type,
                actionUrl,
                null, // لأنه زائر وليس مستخدم مسجل
                recipients);

            return Ok();
        }




        [HttpGet]
        public async Task<IActionResult> getPagedInQuires(int pageNumber = 1, int pageSize = 10)
        {
            var inQuires = await _recommendationService.Getpaged(pageNumber, pageSize);
            return Ok(new { data = inQuires.data, PageSize = inQuires.PageSize, TotalPages = inQuires.TotalPages, TotalRecords = inQuires.TotalRecords, Page = inQuires.Page });

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteQuires(int id)
        {
            await _recommendationService.delete(id);
            return Ok();

        }
    }
}

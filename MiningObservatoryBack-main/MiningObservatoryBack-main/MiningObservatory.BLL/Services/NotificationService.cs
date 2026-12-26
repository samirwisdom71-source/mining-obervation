using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiningObservatory.DAL.Data;
using MiningObservatory.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiningObservatory.BLL.Services
{
    public class NotificationService
    {
        private readonly ApplicationContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NotificationService(ApplicationContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task SendNotificationToUsersAsync(
            string title,
            string message,
            string? type,
            string? actionUrl,
            string? senderUserId,
            List<string> receiverUserIds)
        {
            var notification = new Notification
            {
                Title = title,
                Message = message,
                Type = type,
                ActionUrl = actionUrl,
                SenderUserId = senderUserId,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var userId in receiverUserIds.Distinct())
            {
                notification.UserNotifications.Add(new UserNotification
                {
                    UserId = userId
                });
            }

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task MarkAsReadAsync(int notificationId, string userId)
        {
            var record = await _context.UserNotifications
                .FirstOrDefaultAsync(x => x.NotificationId == notificationId && x.UserId == userId);

            if (record != null)
            {
                record.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Notification>> GetUnreadNotificationsAsync(string userId)
        {
            return await _context.UserNotifications
                .Where(un => un.UserId == userId && !un.IsRead)
                .Select(un => un.Notification)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<NotificationDto>> GetAllNotificationsForUserAsync(string userId, int pageNumber = 1, int pageSize = 10)
        {
            var notifications = await _context.UserNotifications
                .Where(un => un.UserId == userId)
                .Select(un => new NotificationDto()
                {
                    Id = un.Notification.Id,
                    SenderUserId=un.Notification.SenderUserId,
                    Title = un.Notification.Title,
                    Message = un.Notification.Message,
                    Type = un.Notification.Type,
                    CreatedAt = un.Notification.CreatedAt,
                    ActionUrl = un.Notification.ActionUrl,
                    IsRead = un.IsRead,

                })
                .OrderByDescending(n => n.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return notifications;
        }
        public async Task<int> GetUnreadNotificationCountAsync(string userId)
        {
            return await _context.UserNotifications
                .Where(un => un.UserId == userId && !un.IsRead)
                .CountAsync();
        }

        public async Task<int> GetTotalCount(string userId)
        {
            return await _context.UserNotifications
                .Where(un => un.UserId == userId)
                .CountAsync();
        }

        public async Task MarkAllAsReadAsync(string userId)
        {
            var notifications = await _context.UserNotifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _context.SaveChangesAsync();
        }
    }
}

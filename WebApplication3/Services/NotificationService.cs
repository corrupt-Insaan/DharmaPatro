using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class NotificationService
    {
        private readonly ApplicationDbContext _db;

        public NotificationService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task CreateAsync(string? userId, string title, string message, string? link = null, string? recipientType = null, bool isSystem = false)
        {
            var n = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Link = link,
                RecipientType = recipientType,
                IsSystem = isSystem,
                IsRead = false
            };
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Notification>> GetUserNotificationsAsync(string userId)
        {
            return await _db.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(20)
                .ToListAsync();
        }

        public async Task<int> UnreadCountAsync(string userId)
        {
            return await _db.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        public async Task MarkAllReadAsync(string userId)
        {
            var items = await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();
            foreach (var i in items) i.IsRead = true;
            await _db.SaveChangesAsync();
        }

        public async Task MarkReadAsync(int id, string userId)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (n != null)
            {
                n.IsRead = true;
                await _db.SaveChangesAsync();
            }
        }
    }
}

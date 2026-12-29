using System.Security.Claims;
using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    [Authorize(Roles = "User")]
    public class UserDashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserDashboardController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);

            var today = DateTime.Today;
            var total = await _db.Bookings.CountAsync(b => b.UserId == userId);
            var active = await _db.Bookings.CountAsync(b => b.UserId == userId && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed));
            var upcoming = await _db.Bookings.CountAsync(b => b.UserId == userId && b.BookingDate >= today && (b.Status == BookingStatus.Pending || b.Status == BookingStatus.Confirmed));
            var completed = await _db.Bookings.CountAsync(b => b.UserId == userId && b.Status == BookingStatus.Completed);
            var unread = await _db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);
            var reviews = await _db.Reviews.CountAsync(r => r.UserId == userId && r.Type == ReviewType.Pandit && r.IsApproved);

            var recent = await _db.Bookings
                .Include(b => b.ReligiousService)
                .Include(b => b.Pandit)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            return View(new UserDashboardViewModel
            {
                FullName = user?.FullName ?? User.Identity?.Name ?? "Guest",
                TotalBookings = total,
                ActiveBookings = active,
                UpcomingBookings = upcoming,
                CompletedBookings = completed,
                UnreadNotifications = unread,
                ReviewsCount = reviews,
                RecentBookings = recent
            });
        }
    }
}
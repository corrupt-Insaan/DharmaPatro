using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class BookingService
    {
        private readonly ApplicationDbContext _db;
        private readonly NotificationService _notifications;

        public BookingService(ApplicationDbContext db, NotificationService notifications)
        {
            _db = db;
            _notifications = notifications;
        }

        public async Task<IQueryable<Booking>> QueryAsync()
        {
            var q = _db.Bookings.AsQueryable();
            return q;
        }

        public async Task<Booking?> GetByIdAsync(int id)
        {
            return await _db.Bookings
                .Include(b => b.Pandit)
                .Include(b => b.ReligiousService)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Booking>> GetUserBookingsAsync(string userId)
        {
            return await _db.Bookings
                .Include(b => b.Pandit)
                .Include(b => b.ReligiousService)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking> CreateAsync(BookingViewModel vm, string? userId)
        {
            var booking = new Booking
            {
                UserId = userId,
                PanditId = vm.PanditId,
                ReligiousServiceId = vm.ServiceId,
                BookingDate = vm.BookingDate,
                BookingTime = vm.BookingTime,
                CustomerName = vm.CustomerName,
                Phone = vm.Phone,
                Address = vm.Address,
                Notes = vm.Notes,
                Status = BookingStatus.Pending
            };

            _db.Bookings.Add(booking);
            await _db.SaveChangesAsync();

            await _notifications.CreateAsync(
                userId,
                "Booking Submitted",
                $"Your booking on {booking.BookingDate.ToShortDateString()} has been submitted and is pending confirmation.",
                $"/Booking/Details/{booking.Id}",
                isSystem: true);

            return booking;
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            if (!BookingStatus.All.Contains(status)) return false;

            var booking = await _db.Bookings.FindAsync(id);
            if (booking == null) return false;

            booking.Status = status;
            booking.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            await _notifications.CreateAsync(
                booking.UserId,
                "Booking Status Updated",
                $"Your booking is now {status}.",
                $"/Booking/Details/{booking.Id}",
                isSystem: true);

            return true;
        }

        public async Task<List<ReligiousService>> GetServicesAsync()
        {
            return await _db.ReligiousServices.OrderBy(s => s.Name).ToListAsync();
        }
    }
}

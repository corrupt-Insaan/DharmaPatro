using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class UserDashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public int TotalBookings { get; set; }
        public int ActiveBookings { get; set; }
        public int UpcomingBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int UnreadNotifications { get; set; }
        public int ReviewsCount { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
    }
}
using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class PanditDashboardViewModel
    {
        public Pandit? Pandit { get; set; }
        public List<ReligiousService> AllServices { get; set; } = new();
        public List<int> SelectedServiceIds { get; set; } = new();
        public Dictionary<int, decimal> ServicePrices { get; set; } = new();

        // Booking stats
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }
        public int RejectedBookings { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();

        // Review stats
        public int ApprovedReviewCount { get; set; }
        public int UnrepliedReviewCount { get; set; }
        public double AvgRating { get; set; }
        public int[] RatingDistribution { get; set; } = new int[5];

        // Booking charts
        public int SelectedBookingYear { get; set; }
        public List<ChartPoint> BookingsByMonth { get; set; } = new();
        public List<ChartPoint> BookingsByMonthPrevYear { get; set; } = new();
        public int BookingsYearTotal { get; set; }
        public double BookingsMonthlyAvg { get; set; }
        public double BookingsChangePct { get; set; }
    }
}
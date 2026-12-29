namespace DharmaPatro.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalPandits { get; set; }
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int TotalFestivals { get; set; }
        public int TotalPujaGuides { get; set; }
        public int TotalMantras { get; set; }
        public double AvgRating { get; set; }

        public int SelectedBookingYear { get; set; }
        public int SelectedUsersYear { get; set; }
        public List<int> AvailableBookingYears { get; set; } = new();
        public List<int> AvailableUsersYears { get; set; } = new();

        public List<ChartPoint> BookingsByMonth { get; set; } = new();
        public List<ChartPoint> UsersByMonth { get; set; } = new();
        public List<ChartPoint> BookingsByMonthPrevYear { get; set; } = new();
        public List<ChartPoint> UsersByMonthPrevYear { get; set; } = new();

        public int BookingsYearTotal { get; set; }
        public double BookingsMonthlyAvg { get; set; }
        public double BookingsChangePct { get; set; }

        public int UsersYearTotal { get; set; }
        public double UsersMonthlyAvg { get; set; }
        public double UsersChangePct { get; set; }

        public List<PopularServiceItem> PopularServices { get; set; } = new();
        public List<KeyValuePair<string, int>> BookingStatus { get; set; } = new();
    }

    public class PopularServiceItem
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
        public int? PujaGuideId { get; set; }
    }

    public class ChartPoint
    {
        public string Label { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}

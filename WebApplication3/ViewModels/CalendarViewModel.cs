using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class CalendarViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = string.Empty;
        public DateTime FirstOfMonth { get; set; }
        public int LeadingBlank { get; set; }
        public int DaysInMonth { get; set; }
        public DateTime Today { get; set; } = DateTime.Today;

        public List<CalendarDate> Days { get; set; } = new();
        public List<Festival> Festivals { get; set; } = new();
        public List<Holiday> Holidays { get; set; } = new();
    }
}

namespace DharmaPatro.Models
{
    public class CalendarDate
    {
        public int Id { get; set; }
        public DateTime GregorianDate { get; set; }

        // Bikram Sambat
        public int BsYear { get; set; }
        public int BsMonth { get; set; }
        public int BsDay { get; set; }
        public string BsMonthName { get; set; } = string.Empty;
        public string BsDateText { get; set; } = string.Empty;

        public string? DayName { get; set; }
        public string? Tithi { get; set; }
        public string? Paksha { get; set; }
        public string? Nakshatra { get; set; }
        public string? Yoga { get; set; }
        public string? Karana { get; set; }
        public string? Ritu { get; set; }

        public bool IsHoliday { get; set; }
        public bool IsFestival { get; set; }
        public string? FestivalName { get; set; }
        public string? Event { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

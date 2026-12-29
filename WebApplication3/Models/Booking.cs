using System.ComponentModel.DataAnnotations;

namespace DharmaPatro.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int PanditId { get; set; }
        public Pandit? Pandit { get; set; }

        public int? ReligiousServiceId { get; set; }
        public ReligiousService? ReligiousService { get; set; }

        public DateTime BookingDate { get; set; }
        public TimeSpan BookingTime { get; set; }

        public string CustomerName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Notes { get; set; }

        public string Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    public static class BookingStatus
    {
        public const string Pending = "Pending";
        public const string Confirmed = "Confirmed";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
        public const string Rejected = "Rejected";

        public static string[] All => new[] { Pending, Confirmed, Completed, Cancelled, Rejected };
    }
}

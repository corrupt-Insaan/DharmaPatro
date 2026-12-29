namespace DharmaPatro.Models
{
    public class Pandit
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? ProfilePhoto { get; set; }
        public string? Biography { get; set; }
        public string? Location { get; set; }
        public string? District { get; set; }
        public string? Province { get; set; }
        public string? Languages { get; set; }
        public int ExperienceYears { get; set; }
        public string? Specializations { get; set; }
        public decimal BasePrice { get; set; }
        public double Rating { get; set; }
        public int ReviewCount { get; set; }
        public bool IsVerified { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<PanditReligiousService>? Services { get; set; }
        public ICollection<Conversation>? Conversations { get; set; }
    }
}

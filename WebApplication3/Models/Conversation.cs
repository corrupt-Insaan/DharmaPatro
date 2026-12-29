namespace DharmaPatro.Models
{
    public class Conversation
    {
        public int Id { get; set; }
        public int PanditId { get; set; }
        public Pandit? Pandit { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public string Title { get; set; } = string.Empty;
        public int BookingId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<Message>? Messages { get; set; }
    }
}

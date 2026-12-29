namespace DharmaPatro.Models
{
    public enum ReviewType
    {
        Pandit,
        Platform
    }

    public class Review
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public int? PanditId { get; set; }
        public Pandit? Pandit { get; set; }

        public ReviewType Type { get; set; } = ReviewType.Pandit;

        public int Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? ReplyText { get; set; }
        public string? RepliedById { get; set; }
        public string? RepliedByName { get; set; }
        public DateTime? RepliedAt { get; set; }
    }
}
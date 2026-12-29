namespace DharmaPatro.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public string Title { get; set; } = string.Empty;
        public string? Message { get; set; }
        public string? Link { get; set; }
        public string? RecipientType { get; set; }
        public bool IsSystem { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

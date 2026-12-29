namespace DharmaPatro.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public Conversation? Conversation { get; set; }

        public string SenderUserId { get; set; } = string.Empty;
        public ApplicationUser? SenderUser { get; set; }

        public string Body { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

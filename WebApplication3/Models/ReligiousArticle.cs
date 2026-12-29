namespace DharmaPatro.Models
{
    public class ReligiousArticle
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Summary { get; set; }
        public string? Content { get; set; }
        public string? Image { get; set; }
        public string? Author { get; set; }
        public string? Category { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    }
}

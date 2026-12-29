namespace DharmaPatro.Models
{
    public class Mantra
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? SanskritText { get; set; }
        public string? NepaliMeaning { get; set; }
        public string? EnglishMeaning { get; set; }
        public string? Benefits { get; set; }
        public string? ChantingProcedure { get; set; }
        public string? AudioUrl { get; set; }

        public int? CategoryId { get; set; }
        public MantraCategory? Category { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

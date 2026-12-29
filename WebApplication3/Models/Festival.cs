namespace DharmaPatro.Models
{
    public class Festival
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? NepaliName { get; set; }
        public string? Description { get; set; }
        public string? DateText { get; set; }
        public DateTime? FestivalDate { get; set; }
        public string? Image { get; set; }
        public string? History { get; set; }
        public string? Significance { get; set; }
        public string? Rituals { get; set; }
        public string? PujaProcedure { get; set; }
        public string? RelatedMantras { get; set; }

        public int? CategoryId { get; set; }
        public FestivalCategory? Category { get; set; }

        public bool IsFeatured { get; set; }
        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

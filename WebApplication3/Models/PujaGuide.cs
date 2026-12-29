namespace DharmaPatro.Models
{
    public class PujaGuide
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Samagri { get; set; }
        public string? Procedure { get; set; }
        public string? Mantras { get; set; }
        public string? Muhurat { get; set; }
        public string? RelatedFestival { get; set; }
        public string? Duration { get; set; }
        public string? Image { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

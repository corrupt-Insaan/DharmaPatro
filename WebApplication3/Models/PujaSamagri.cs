namespace DharmaPatro.Models
{
    public class PujaSamagri
    {
        public int Id { get; set; }
        public int PujaGuideId { get; set; }
        public PujaGuide? PujaGuide { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Quantity { get; set; }
        public string? Purpose { get; set; }
    }
}

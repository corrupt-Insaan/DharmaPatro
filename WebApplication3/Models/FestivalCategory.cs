namespace DharmaPatro.Models
{
    public class FestivalCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public ICollection<Festival>? Festivals { get; set; }
    }
}

namespace DharmaPatro.Models
{
    public class MantraCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public ICollection<Mantra>? Mantras { get; set; }
    }
}

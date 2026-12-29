namespace DharmaPatro.Models
{
    public class Tithi
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? NepaliName { get; set; }
        public string? Paksha { get; set; }
        public string? Description { get; set; }
        public string? Rituals { get; set; }
        public string? Image { get; set; }
    }
}

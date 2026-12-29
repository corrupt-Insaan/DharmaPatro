using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class PanditSearchViewModel
    {
        public string? Search { get; set; }
        public string? Location { get; set; }
        public int? ServiceId { get; set; }
        public string? Specialization { get; set; }
        public double? MinRating { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool AvailableOnly { get; set; }
        public bool VerifiedOnly { get; set; }

        public List<ReligiousService> Services { get; set; } = new();
        public List<string> Locations { get; set; } = new();
        public List<Pandit> Pandits { get; set; } = new();
        public int TotalCount { get; set; }
    }
}

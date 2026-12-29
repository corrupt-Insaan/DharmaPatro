using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class SearchResultsViewModel
    {
        public string Query { get; set; } = "";
        public bool IsManagement { get; set; }
        public bool IsPandit { get; set; }

        public List<ApplicationUser> Users { get; set; } = new();
        public List<Pandit> Pandits { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
        public List<Conversation> Conversations { get; set; } = new();
        public List<ContactMessage> ContactMessages { get; set; } = new();
        public List<Festival> Festivals { get; set; } = new();
        public List<PujaGuide> Pujas { get; set; } = new();
        public List<Mantra> Mantras { get; set; } = new();
    }
}
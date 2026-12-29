using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class HomeViewModel
    {
        public CalendarDate? Today { get; set; }
        public List<Muhurat> Muhurats { get; set; } = new();
        public List<Festival> FeaturedFestivals { get; set; } = new();
        public List<Pandit> FeaturedPandits { get; set; } = new();
        public List<PujaGuide> FeaturedPujas { get; set; } = new();
        public List<Mantra> FeaturedMantras { get; set; } = new();
        public List<TestimonialViewModel> Testimonials { get; set; } = new();
        public List<TestimonialViewModel> PlatformReviews { get; set; } = new();
    }
}

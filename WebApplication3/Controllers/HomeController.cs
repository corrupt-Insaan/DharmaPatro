using System.Diagnostics;
using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.Services;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PanchangService _panchang;
        private readonly FestivalService _festivalService;
        private readonly PanditService _panditService;
        private readonly PujaService _pujaService;
        private readonly MantraService _mantraService;
        private readonly ApplicationDbContext _db;

        public HomeController(
            ILogger<HomeController> logger,
            PanchangService panchang,
            FestivalService festivalService,
            PanditService panditService,
            PujaService pujaService,
            MantraService mantraService,
            ApplicationDbContext db)
        {
            _logger = logger;
            _panchang = panchang;
            _festivalService = festivalService;
            _panditService = panditService;
            _pujaService = pujaService;
            _mantraService = mantraService;
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var today = await _panchang.GetTodayAsync();
            var muhurats = await _panchang.GetMuhuratsForDateAsync(DateTime.Today);

            var dbTestimonials = (await _db.Reviews
                .Where(r => r.Type == ReviewType.Pandit && r.IsApproved && r.Rating >= 4 && r.User != null && r.User.FullName != null && r.User.FullName != "")
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .Select(r => new
                {
                    Name = r.User!.FullName,
                    Location = r.User!.Address,
                    r.Rating,
                    r.Comment
                })
                .ToListAsync())
                .Select(t => new TestimonialViewModel
                {
                    Name = t.Name!,
                    Location = t.Location,
                    Rating = t.Rating,
                    Comment = t.Comment ?? string.Empty,
                    Initials = MakeInitials(t.Name!)
                })
                .ToList();

            var platformReviews = (await _db.Reviews
                .Where(r => r.Type == ReviewType.Platform && r.IsApproved && r.User != null && r.User.FullName != null && r.User.FullName != "")
                .OrderByDescending(r => r.CreatedAt)
                .Take(6)
                .Select(r => new
                {
                    Name = r.User!.FullName,
                    Location = r.User!.Address,
                    r.Rating,
                    r.Comment
                })
                .ToListAsync())
                .Select(t => new TestimonialViewModel
                {
                    Name = t.Name!,
                    Location = t.Location,
                    Rating = t.Rating,
                    Comment = t.Comment ?? string.Empty,
                    Initials = MakeInitials(t.Name!)
                })
                .ToList();

            var testimonials = dbTestimonials.Count >= 3
                ? dbTestimonials
                : FallbackTestimonials().Take(3).ToList();

            var vm = new HomeViewModel
            {
                Today = today,
                Muhurats = muhurats,
                FeaturedFestivals = await _festivalService.GetUpcomingAsync(8),
                FeaturedPandits = await _panditService.GetFeaturedAsync(4),
                FeaturedPujas = await _pujaService.GetFeaturedAsync(6),
                FeaturedMantras = await _mantraService.GetFeaturedAsync(6),
                Testimonials = testimonials,
                PlatformReviews = platformReviews
            };
            return View(vm);
        }

        private static string MakeInitials(string name)
        {
            var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2)
            {
                return new string(new[] { words[0][0], words[1][0] }).ToUpperInvariant();
            }
            return words.Length == 1 ? words[0].Substring(0, 1).ToUpperInvariant() : "DP";
        }

        private static List<TestimonialViewModel> FallbackTestimonials() => new()
        {
            new TestimonialViewModel
            {
                Name = "Sushma K.",
                Initials = "SK",
                Location = "Kathmandu",
                Rating = 5,
                Comment = "DharmaPatro has made it so easy to follow our traditions. The calendar and muhurat details are always accurate."
            },
            new TestimonialViewModel
            {
                Name = "Rajan M.",
                Initials = "RM",
                Location = "Lalitpur",
                Rating = 5,
                Comment = "Booked a pandit for our Griha Pravesh. The experience was excellent and the pandit was very knowledgeable."
            },
            new TestimonialViewModel
            {
                Name = "Meena T.",
                Initials = "MT",
                Location = "Bhaktapur",
                Rating = 5,
                Comment = "All puja samagri, mantras, and guidelines in one place. Very helpful for our daily rituals."
            }
        };

        public IActionResult About() => View();

        public IActionResult Contact() => View(new ContactMessageViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var msg = new ContactMessage
            {
                Name = model.Name.Trim(),
                Email = model.Email.Trim(),
                Message = model.Message.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            _db.ContactMessages.Add(msg);
            await _db.SaveChangesAsync();

            TempData["ContactSent"] = true;
            return RedirectToAction(nameof(Contact));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Subscribe(string email)
        {
            var returnUrl = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = "/";
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["NewsletterError"] = "Please enter a valid email address.";
                return Redirect(returnUrl);
            }

            var trimmed = email.Trim();
            var existing = await _db.Newsletters.FirstOrDefaultAsync(n => n.Email == trimmed);
            if (existing == null)
            {
                _db.Newsletters.Add(new Newsletter { Email = trimmed, SubscribedAt = DateTime.UtcNow });
                TempData["NewsletterSuccess"] = "Thank you for subscribing to our newsletter!";
            }
            else
            {
                existing.IsActive = true;
                TempData["NewsletterInfo"] = "You are already subscribed to our newsletter.";
            }
            await _db.SaveChangesAsync();

            return Redirect(returnUrl);
        }

        public IActionResult Privacy() => View();

        public IActionResult Terms() => View();

        public IActionResult Refund() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new DharmaPatro.Models.ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

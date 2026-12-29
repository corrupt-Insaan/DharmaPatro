using System.Security.Claims;
using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.Services;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    [Authorize(Roles = "Pandit,SuperAdmin,Admin")]
    public class PanditDashboardController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly NotificationService _notifications;
        private readonly BookingService _booking;
        private readonly IWebHostEnvironment _env;

        public PanditDashboardController(ApplicationDbContext db, NotificationService notifications, BookingService booking, IWebHostEnvironment env)
        {
            _db = db;
            _notifications = notifications;
            _booking = booking;
            _env = env;
        }

        private async Task<Pandit?> GetCurrentPandit()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return await _db.Pandits.FirstOrDefaultAsync(p => p.UserId == userId);
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? bookingYear)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null && !User.IsInRole("SuperAdmin") && !User.IsInRole("Admin"))
            {
                return RedirectToAction("Setup", new { });
            }
            if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin")) return RedirectToAction("Dashboard", "Admin");
            if (pandit == null) return RedirectToAction("Setup");

            if (!pandit.IsApproved)
            {
                return RedirectToAction(nameof(PendingApproval));
            }

            var allServices = await _db.ReligiousServices.OrderBy(s => s.Name).ToListAsync();
            var myServices = await _db.PanditReligiousServices
                .Where(p => p.PanditId == pandit.Id)
                .Select(p => p.ReligiousServiceId)
                .ToListAsync();

            // ---- Booking stats ----
            var totalBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id);
            var pendingBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id && b.Status == BookingStatus.Pending);
            var confirmedBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id && b.Status == BookingStatus.Confirmed);
            var completedBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id && b.Status == BookingStatus.Completed);
            var cancelledBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id && b.Status == BookingStatus.Cancelled);
            var rejectedBookings = await _db.Bookings.CountAsync(b => b.PanditId == pandit.Id && b.Status == BookingStatus.Rejected);

            var recentBookings = await _db.Bookings
                .Include(b => b.User)
                .Include(b => b.ReligiousService)
                .Where(b => b.PanditId == pandit.Id)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .ToListAsync();

            // ---- Review stats ----
            var reviews = await _db.Reviews
                .Where(r => r.PanditId == pandit.Id && r.Type == ReviewType.Pandit)
                .ToListAsync();
            var approvedReviews = reviews.Where(r => r.IsApproved).ToList();
            var avgRating = approvedReviews.Count > 0 ? Math.Round(approvedReviews.Average(r => (double)r.Rating), 1) : 0;
            var ratingDistribution = new int[5];
            foreach (var r in approvedReviews)
            {
                if (r.Rating >= 1 && r.Rating <= 5) ratingDistribution[r.Rating - 1]++;
            }

            // ---- Bookings by month (chart) ----
            var today = DateTime.Today;
            var selectedBookingYear = bookingYear ?? today.Year;
            var monthNames = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
            var yearRaw = await _db.Bookings
                .Where(b => b.PanditId == pandit.Id && b.CreatedAt.Year == selectedBookingYear)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();
            var yearMonths = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = yearRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            var prevYearRaw = await _db.Bookings
                .Where(b => b.PanditId == pandit.Id && b.CreatedAt.Year == selectedBookingYear - 1)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();
            var prevYearMonths = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = prevYearRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            var bookingsYearTotal = yearMonths.Sum(x => x.Value);
            var bookingsMonthlyAvg = Math.Round((double)bookingsYearTotal / 12, 1);
            var prevBookingsTotal = prevYearMonths.Sum(x => x.Value);
            var bookingsChangePct = prevBookingsTotal > 0
                ? Math.Round((double)(bookingsYearTotal - prevBookingsTotal) / prevBookingsTotal * 100, 1)
                : 0;

            var vm = new PanditDashboardViewModel
            {
                Pandit = pandit,
                AllServices = allServices,
                SelectedServiceIds = myServices,
                TotalBookings = totalBookings,
                PendingBookings = pendingBookings,
                ConfirmedBookings = confirmedBookings,
                CompletedBookings = completedBookings,
                CancelledBookings = cancelledBookings,
                RejectedBookings = rejectedBookings,
                RecentBookings = recentBookings,
                ApprovedReviewCount = approvedReviews.Count,
                UnrepliedReviewCount = reviews.Count(r => string.IsNullOrWhiteSpace(r.ReplyText)),
                AvgRating = avgRating,
                RatingDistribution = ratingDistribution,
                SelectedBookingYear = selectedBookingYear,
                BookingsByMonth = yearMonths,
                BookingsByMonthPrevYear = prevYearMonths,
                BookingsYearTotal = bookingsYearTotal,
                BookingsMonthlyAvg = bookingsMonthlyAvg,
                BookingsChangePct = bookingsChangePct
            };
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> PendingApproval()
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");
            if (pandit.IsApproved) return RedirectToAction(nameof(Index));
            return View(pandit);
        }

        [HttpGet]
        public async Task<IActionResult> Bookings(string? status, string? search)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var query = _db.Bookings
                .Include(b => b.User)
                .Include(b => b.ReligiousService)
                .Where(b => b.PanditId == pandit.Id);

            if (!string.IsNullOrWhiteSpace(status) && BookingStatus.All.Contains(status))
            {
                query = query.Where(b => b.Status == status);
            }

            var bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();

            var q = (search ?? "").Trim();
            if (!string.IsNullOrEmpty(q))
            {
                bookings = bookings.Where(b =>
                    (b.CustomerName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (b.User?.FullName?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (b.Phone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (b.ReligiousService?.Name?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();
            }

            ViewData["SelectedStatus"] = status;
            ViewData["Search"] = q;

            var guides = await _db.PujaGuides.AsNoTracking().ToListAsync();
            var guideByService = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var svcName in bookings.Where(b => b.ReligiousService != null).Select(b => b.ReligiousService!.Name).Distinct())
            {
                var guideId = AdminService.FindGuideIdByName(svcName, guides);
                if (guideId.HasValue && !guideByService.ContainsKey(svcName))
                    guideByService[svcName] = guideId.Value;
            }
            ViewData["GuideByService"] = guideByService;
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.PanditId == pandit.Id);
            if (booking != null && BookingStatus.All.Contains(status))
            {
                await _booking.UpdateStatusAsync(id, status);
            }
            return RedirectToAction(nameof(Bookings));
        }

        [HttpGet]
        public async Task<IActionResult> Reviews()
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var reviews = await _db.Reviews
                .Include(r => r.User)
                .Where(r => r.PanditId == pandit.Id && r.Type == Models.ReviewType.Pandit)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            ViewBag.PanditName = pandit.FullName;
            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyReview(int id, string reply)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var review = await _db.Reviews.FirstOrDefaultAsync(r => r.Id == id && r.PanditId == pandit.Id);
            if (review != null && !string.IsNullOrWhiteSpace(reply))
            {
                review.ReplyText = reply.Trim();
                review.RepliedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                review.RepliedByName = pandit.FullName;
                review.RepliedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["ReviewReplySaved"] = true;
            }
            return RedirectToAction(nameof(Reviews));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.PanditId == pandit.Id);
            if (booking != null)
            {
                _db.Bookings.Remove(booking);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Bookings));
        }

        [HttpGet]
        public async Task<IActionResult> ManageServices()
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");
            var allServices = await _db.ReligiousServices.OrderBy(s => s.Name).ToListAsync();
            var myServices = await _db.PanditReligiousServices
                .Where(p => p.PanditId == pandit.Id)
                .Select(p => new { p.ReligiousServiceId, p.Price })
                .ToListAsync();
            return View(new PanditDashboardViewModel
            {
                Pandit = pandit,
                AllServices = allServices,
                SelectedServiceIds = myServices.Select(p => p.ReligiousServiceId).ToList(),
                ServicePrices = myServices.ToDictionary(p => p.ReligiousServiceId, p => p.Price)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveServices(int[]? serviceIds, Dictionary<int, decimal>? prices)
        {
            var pandit = await GetCurrentPandit();
            if (pandit == null) return RedirectToAction("Setup");

            var existing = await _db.PanditReligiousServices
                .Where(p => p.PanditId == pandit.Id)
                .ToListAsync();
            _db.PanditReligiousServices.RemoveRange(existing);
            await _db.SaveChangesAsync();

            if (serviceIds != null)
            {
                var validIds = await _db.ReligiousServices
                    .Where(s => serviceIds.Contains(s.Id))
                    .Select(s => s.Id)
                    .ToListAsync();

                foreach (var id in validIds.Distinct())
                {
                    var price = prices != null && prices.TryGetValue(id, out var entered) ? entered : pandit.BasePrice;
                    if (price < 0) price = 0;
                    _db.PanditReligiousServices.Add(new PanditReligiousService
                    {
                        PanditId = pandit.Id,
                        ReligiousServiceId = id,
                        Price = price
                    });
                }
                await _db.SaveChangesAsync();
            }

            TempData["ServicesSaved"] = true;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existing = await _db.Pandits.FirstOrDefaultAsync(p => p.UserId == userId);
            if (existing == null) return View(new Pandit());
            return View(existing);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(Pandit model, IFormFile? profilePhoto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!ModelState.IsValid) return View(model);

            var existing = await _db.Pandits.FirstOrDefaultAsync(p => p.UserId == userId);
            if (existing != null)
            {
                existing.FullName = model.FullName;
                existing.Location = model.Location;
                existing.District = model.District;
                existing.Province = model.Province;
                existing.ExperienceYears = model.ExperienceYears;
                existing.Specializations = model.Specializations;
                existing.Biography = model.Biography;
                existing.Languages = model.Languages;
                existing.BasePrice = model.BasePrice;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var p = new Pandit
                {
                    UserId = userId,
                    FullName = model.FullName,
                    Email = User.Identity?.Name,
                    Location = model.Location,
                    District = model.District,
                    Province = model.Province,
                    ExperienceYears = model.ExperienceYears,
                    Specializations = model.Specializations,
                    Biography = model.Biography,
                    Languages = model.Languages,
                    BasePrice = model.BasePrice,
                    IsVerified = false,
                    IsAvailable = true,
                    Rating = 0
                };
                _db.Pandits.Add(p);
                await _db.SaveChangesAsync();
                existing = p;
            }

            if (profilePhoto != null && profilePhoto.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "images", "profiles");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var ext = Path.GetExtension(profilePhoto.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    return View(model);
                }

                var fileName = $"pandit_{existing.Id}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await profilePhoto.CopyToAsync(stream);
                }

                existing.ProfilePhoto = $"/images/profiles/{fileName}";
            }

            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}

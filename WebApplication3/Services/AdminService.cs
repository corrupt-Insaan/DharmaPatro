using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public class AdminService
    {
        private readonly ApplicationDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminService(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        public async Task<DashboardViewModel> GetDashboardAsync(int? bookingYear = null, int? usersYear = null)
        {
            var today = DateTime.Today;
            var selectedBookingYear = bookingYear ?? today.Year;
            var selectedUsersYear = usersYear ?? today.Year;

            var userRoleId = (await _db.Roles.AsNoTracking().FirstOrDefaultAsync(r => r.Name == "User"))?.Id;
            var userRoleUserIds = userRoleId != null
                ? _db.UserRoles.AsNoTracking().Where(ur => ur.RoleId == userRoleId).Select(ur => ur.UserId)
                : new List<string> { Guid.NewGuid().ToString() }.AsQueryable();
            var totalUsers = userRoleId != null
                ? await _db.UserRoles.AsNoTracking().CountAsync(ur => ur.RoleId == userRoleId)
                : 0;
            var totalPandits = await _db.Pandits.CountAsync();
            var totalBookings = await _db.Bookings.CountAsync();
            var pendingBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Pending);
            var confirmedBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Confirmed);
            var completedBookings = await _db.Bookings.CountAsync(b => b.Status == BookingStatus.Completed);
            var totalFestivals = await _db.Festivals.CountAsync();
            var totalPujaGuides = await _db.PujaGuides.CountAsync();
            var totalMantras = await _db.Mantras.CountAsync();

            var confirmedReviews = await _db.Reviews.Where(r => r.IsApproved).ToListAsync();
            var avgRating = confirmedReviews.Count > 0 ? Math.Round(confirmedReviews.Average(r => (double)r.Rating), 1) : 0;

            // Available years (from bookings + users CreatedAt)
            var bookingYears = await _db.Bookings.Select(b => b.CreatedAt.Year).Distinct().ToListAsync();
            var userYears = await _db.Users
                .Where(u => userRoleUserIds.Contains(u.Id))
                .Select(u => u.CreatedAt.Year).Distinct().ToListAsync();
            var availableBookingYears = bookingYears.Distinct().OrderByDescending(y => y).ToList();
            if (!availableBookingYears.Contains(selectedBookingYear)) availableBookingYears.Insert(0, selectedBookingYear);
            var availableUsersYears = userYears.Distinct().OrderByDescending(y => y).ToList();
            if (!availableUsersYears.Contains(selectedUsersYear)) availableUsersYears.Insert(0, selectedUsersYear);

            var monthNames = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            // Bookings by month (selected year) — single grouped query
            var bookingsRaw = await _db.Bookings
                .Where(b => b.CreatedAt.Year == selectedBookingYear)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            var bookingsByMonth = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = bookingsRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            // Bookings by month (previous year)
            var prevYearBookingsRaw = await _db.Bookings
                .Where(b => b.CreatedAt.Year == selectedBookingYear - 1)
                .GroupBy(b => b.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            var bookingsByMonthPrev = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = prevYearBookingsRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            // Users by month (selected year) — single grouped query
            var usersRaw = await _db.Users
                .Where(u => u.CreatedAt.Year == selectedUsersYear && userRoleUserIds.Contains(u.Id))
                .GroupBy(u => u.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            var usersByMonth = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = usersRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            // Users by month (previous year)
            var prevYearUsersRaw = await _db.Users
                .Where(u => u.CreatedAt.Year == selectedUsersYear - 1 && userRoleUserIds.Contains(u.Id))
                .GroupBy(u => u.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Count = g.Count() })
                .ToListAsync();

            var usersByMonthPrev = Enumerable.Range(1, 12)
                .Select(m => new ChartPoint
                {
                    Label = monthNames[m - 1],
                    Value = prevYearUsersRaw.FirstOrDefault(x => x.Month == m)?.Count ?? 0
                })
                .ToList();

            // Summary stats
            var bookingsYearTotal = bookingsByMonth.Sum(x => x.Value);
            var bookingsMonthlyAvg = Math.Round((double)bookingsYearTotal / 12, 1);
            var prevBookingsTotal = bookingsByMonthPrev.Sum(x => x.Value);
            var bookingsChangePct = prevBookingsTotal > 0
                ? Math.Round((double)(bookingsYearTotal - prevBookingsTotal) / prevBookingsTotal * 100, 1)
                : 0;

            var usersYearTotal = usersByMonth.Sum(x => x.Value);
            var usersMonthlyAvg = Math.Round((double)usersYearTotal / 12, 1);
            var prevUsersTotal = usersByMonthPrev.Sum(x => x.Value);
            var usersChangePct = prevUsersTotal > 0
                ? Math.Round((double)(usersYearTotal - prevUsersTotal) / prevUsersTotal * 100, 1)
                : 0;

            // Popular services (top 5 by booking volume) — linked to the matching Puja Guide
            var popularGroups = await _db.Bookings
                .Where(b => b.ReligiousService != null)
                .GroupBy(b => b.ReligiousService!.Name)
                .OrderByDescending(g => g.Count())
                .Take(5)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToListAsync();

            var guideExact = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var guideStripped = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in await _db.PujaGuides.AsNoTracking().ToListAsync())
            {
                guideExact[g.Name.Trim()] = g.Id;
                var stripped = NormalizeName(g.Name);
                if (!guideStripped.ContainsKey(stripped)) guideStripped[stripped] = g.Id;
            }

            var popularServices = popularGroups
                .Select(g => new PopularServiceItem
                {
                    Name = g.Name,
                    Count = g.Count,
                    PujaGuideId = ResolveGuideId(g.Name, guideExact, guideStripped)
                })
                .ToList();

            // Booking status
            var bookingStatus = BookingStatus.All
                .Select(s => new KeyValuePair<string, int>(s,
                    _db.Bookings.Count(b => b.Status == s)))
                .ToList();

            return new DashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalPandits = totalPandits,
                TotalBookings = totalBookings,
                PendingBookings = pendingBookings,
                ConfirmedBookings = confirmedBookings,
                CompletedBookings = completedBookings,
                TotalFestivals = totalFestivals,
                TotalPujaGuides = totalPujaGuides,
                TotalMantras = totalMantras,
                AvgRating = avgRating,
                SelectedBookingYear = selectedBookingYear,
                SelectedUsersYear = selectedUsersYear,
                AvailableBookingYears = availableBookingYears,
                AvailableUsersYears = availableUsersYears,
                BookingsByMonth = bookingsByMonth,
                UsersByMonth = usersByMonth,
                BookingsByMonthPrevYear = bookingsByMonthPrev,
                UsersByMonthPrevYear = usersByMonthPrev,
                BookingsYearTotal = bookingsYearTotal,
                BookingsMonthlyAvg = bookingsMonthlyAvg,
                BookingsChangePct = bookingsChangePct,
                UsersYearTotal = usersYearTotal,
                UsersMonthlyAvg = usersMonthlyAvg,
                UsersChangePct = usersChangePct,
                PopularServices = popularServices,
                BookingStatus = bookingStatus
            };
        }

        private static string NormalizeName(string? name) =>
            string.IsNullOrWhiteSpace(name) ? string.Empty : name.Trim().ToLowerInvariant();

        public static int? FindGuideIdByName(string? serviceName, IEnumerable<PujaGuide> guides)
        {
            if (string.IsNullOrWhiteSpace(serviceName)) return null;
            var exact = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var stripped = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in guides)
            {
                exact[g.Name.Trim()] = g.Id;
                var norm = NormalizeName(g.Name);
                if (!stripped.ContainsKey(norm)) stripped[norm] = g.Id;
            }
            return ResolveGuideId(serviceName, exact, stripped);
        }

        private static int? ResolveGuideId(string serviceName, Dictionary<string, int> exact, Dictionary<string, int> stripped)
        {
            if (string.IsNullOrWhiteSpace(serviceName)) return null;
            var normalized = NormalizeName(serviceName);
            if (exact.TryGetValue(serviceName.Trim(), out var id)) return id;
            var parenIndex = normalized.IndexOf('(');
            var baseName = parenIndex > 0 ? normalized[..parenIndex].TrimEnd() : normalized;
            if (stripped.TryGetValue(baseName, out var strippedId)) return strippedId;
            return null;
        }
    }
}

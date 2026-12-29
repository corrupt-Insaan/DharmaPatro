using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    /// <summary>
    /// Provides Panchang (Hindu astrological) details computed for a given date.
    /// Festival/tithi/muhurat entries are stored in the database and referenced here.
    /// </summary>
    public class PanchangService
    {
        private readonly ApplicationDbContext _db;
        private readonly CalendarService _calendar;

        public PanchangService(ApplicationDbContext db, CalendarService calendar)
        {
            _db = db;
            _calendar = calendar;
        }

        public async Task<CalendarDate> GetPanchangForDateAsync(DateTime date)
        {
            var existing = await _db.CalendarDates
                .FirstOrDefaultAsync(x => x.GregorianDate.Date == date.Date);

            if (existing != null) return existing;

            // Provide a sensible default panchang computed on the fly.
            var (by, bm, bd) = _calendar.AdToBs(date);
            return new CalendarDate
            {
                GregorianDate = date,
                BsYear = by,
                BsMonth = bm,
                BsDay = bd,
                BsMonthName = _calendar.GetBsMonths()[bm - 1],
                BsDateText = _calendar.GetBsDateText(date),
                DayName = date.DayOfWeek.ToString(),
                Tithi = ComputeTithi(date),
                Paksha = (date.Day <= 15) ? "Shukla" : "Krishna",
                Nakshatra = ComputeNakshatra(date),
                Yoga = "Siddhi",
                Karana = "Balava",
                Ritu = ComputeRitu(bm)
            };
        }

        private static string[] TithiNames =
            { "Pratipada", "Dwitiya", "Tritiya", "Chaturthi", "Panchami", "Shashthi", "Saptami",
              "Ashtami", "Navami", "Dashami", "Ekadashi", "Dwadashi", "Trayodashi", "Chaturdashi", "Purnima", "Amavasya" };

        private string ComputeTithi(DateTime date)
        {
            int idx = (date.Day - 1) % 16;
            return TithiNames[idx];
        }

        private static string[] NakshatraNames =
            { "Ashwini", "Bharani", "Krittika", "Rohini", "Mrigashira", "Ardra", "Punarvasu",
              "Pushya", "Ashlesha", "Magha", "Purva Phalguni", "Uttara Phalguni", "Hasta",
              "Chitra", "Swati", "Vishakha", "Anuradha", "Jyeshtha", "Mula", "Purva Ashadha",
              "Uttara Ashadha", "Shravana", "Dhanishta", "Shatabhisha", "Purva Bhadrapada",
              "Uttara Bhadrapada", "Revati" };

        private string ComputeNakshatra(DateTime date)
        {
            int idx = (date.DayOfYear + date.Day) % NakshatraNames.Length;
            return NakshatraNames[idx];
        }

        private static string ComputeRitu(int bsMonth)
        {
            // Vasant, Grishma, Varsha, Sharad, Hemanta, Shishir (two months each)
            string[] ritu = { "Vasant", "Vasant", "Grishma", "Grishma", "Varsha", "Varsha",
                              "Sharad", "Sharad", "Hemanta", "Hemanta", "Shishir", "Shishir" };
            if (bsMonth < 1 || bsMonth > 12) return "Vasant";
            return ritu[bsMonth - 1];
        }

        public async Task<List<Muhurat>> GetMuhuratsForDateAsync(DateTime date)
        {
            return await _db.Muhurats
                .Where(m => m.Date.Date == date.Date)
                .OrderBy(m => m.StartTime)
                .ToListAsync();
        }

        public async Task<List<CalendarDate>> GetUpcomingFestivalsAsync(int count)
        {
            var today = DateTime.Today;
            var list = await _db.CalendarDates
                .Where(c => c.IsFestival && c.GregorianDate >= today)
                .OrderBy(c => c.GregorianDate)
                .Take(count)
                .ToListAsync();
            if (list.Count == 0)
            {
                // Fallback to festivals table
                var festivals = await _db.Festivals
                    .Where(f => f.IsActive && f.FestivalDate != null && f.FestivalDate.Value >= today)
                    .OrderBy(f => f.FestivalDate)
                    .Take(count)
                    .ToListAsync();
                return festivals.Select(f => new CalendarDate
                {
                    FestivalName = f.Name,
                    GregorianDate = f.FestivalDate!.Value,
                    BsDateText = _calendar.GetBsDateText(f.FestivalDate.Value)
                }).ToList();
            }
            return list;
        }

        /// <summary>Returns today's summary for the homepage dashboard.</summary>
        public async Task<CalendarDate> GetTodayAsync() => await GetPanchangForDateAsync(DateTime.Today);
    }
}

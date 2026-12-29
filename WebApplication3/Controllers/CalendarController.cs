using DharmaPatro.Data;
using DharmaPatro.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    public class CalendarController : Controller
    {
        private readonly CalendarService _calendar;
        private readonly ApplicationDbContext _db;

        public CalendarController(CalendarService calendar, ApplicationDbContext db)
        {
            _calendar = calendar;
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? year, int? month)
        {
            var y = year ?? DateTime.Today.Year;
            var m = month ?? DateTime.Today.Month;
            var vm = await _calendar.GetCalendarAsync(y, m);
            return View("Index", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Tithi()
        {
            var tithis = await _db.Tithis.OrderBy(t => t.Name).ToListAsync();
            return View(tithis);
        }

        [HttpGet]
        public async Task<IActionResult> Muhurat(int? year, int? month)
        {
            var y = year ?? DateTime.Today.Year;
            var m = month ?? DateTime.Today.Month;
            var muhurats = await _db.Muhurats
                .Where(x => x.Date.Year == y && x.Date.Month == m)
                .OrderBy(x => x.Date).ThenBy(x => x.StartTime)
                .ToListAsync();
            ViewBag.Year = y;
            ViewBag.Month = m;
            ViewBag.MonthName = new DateTime(y, m, 1).ToString("MMMM yyyy");
            return View(muhurats);
        }
    }
}

using DharmaPatro.Services;
using Microsoft.AspNetCore.Mvc;

namespace DharmaPatro.Controllers
{
    public class FestivalController : Controller
    {
        private readonly FestivalService _service;

        public FestivalController(FestivalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? category, string? search)
        {
            ViewBag.Categories = await _service.GetCategoriesAsync();
            ViewBag.SelectedCategory = category;
            ViewBag.Search = search;
            var festivals = await _service.GetAllAsync(category, search);
            return View(festivals);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var festival = await _service.GetByIdAsync(id);
            if (festival == null) return NotFound();
            return View(festival);
        }
    }
}

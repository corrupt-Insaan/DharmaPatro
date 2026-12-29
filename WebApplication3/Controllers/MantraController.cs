using DharmaPatro.Services;
using Microsoft.AspNetCore.Mvc;

namespace DharmaPatro.Controllers
{
    public class MantraController : Controller
    {
        private readonly MantraService _service;

        public MantraController(MantraService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? category, string? search)
        {
            ViewBag.Categories = await _service.GetCategoriesAsync();
            ViewBag.SelectedCategory = category;
            ViewBag.Search = search;
            var mantras = await _service.GetAllAsync(category, search);
            return View(mantras);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var mantra = await _service.GetByIdAsync(id);
            if (mantra == null) return NotFound();
            return View(mantra);
        }
    }
}

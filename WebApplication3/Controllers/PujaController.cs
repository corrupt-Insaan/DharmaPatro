using DharmaPatro.Services;
using Microsoft.AspNetCore.Mvc;

namespace DharmaPatro.Controllers
{
    public class PujaController : Controller
    {
        private readonly PujaService _service;

        public PujaController(PujaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search)
        {
            ViewBag.Search = search;
            var pujas = await _service.GetAllAsync(search);
            return View(pujas);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var puja = await _service.GetByIdAsync(id);
            if (puja == null) return NotFound();
            return View(puja);
        }
    }
}

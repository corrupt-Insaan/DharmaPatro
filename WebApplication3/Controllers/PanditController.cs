using DharmaPatro.Services;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DharmaPatro.Controllers
{
    public class PanditController : Controller
    {
        private readonly PanditService _service;
        private readonly BookingService _booking;

        public PanditController(PanditService service, BookingService booking)
        {
            _service = service;
            _booking = booking;
        }

        [HttpGet]
        public async Task<IActionResult> Index(PanditSearchViewModel vm)
        {
            vm.Pandits = new List<DharmaPatro.Models.Pandit>();
            vm = await _service.SearchAsync(vm);
            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var pandit = await _service.GetByIdAsync(id);
            if (pandit == null) return NotFound();
            return View(pandit);
        }
    }
}

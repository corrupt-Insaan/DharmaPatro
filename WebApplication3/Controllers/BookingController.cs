using System.Security.Claims;
using DharmaPatro.Models;
using DharmaPatro.Services;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DharmaPatro.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly BookingService _service;
        private readonly PanditService _panditService;

        public BookingController(BookingService service, PanditService panditService)
        {
            _service = service;
            _panditService = panditService;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int panditId)
        {
            if (!UserModeHelper.CanUseUserFeatures(User, HttpContext))
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            var pandit = await _panditService.GetByIdAsync(panditId);
            if (pandit == null) return NotFound();

            var vm = new BookingViewModel
            {
                PanditId = panditId,
                Pandit = pandit,
                Services = await _service.GetServicesAsync(),
                CustomerName = User.Identity?.Name ?? "",
                BookingDate = DateTime.Today.AddDays(1)
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingViewModel vm)
        {
            if (!UserModeHelper.CanUseUserFeatures(User, HttpContext))
            {
                return RedirectToAction("AccessDenied", "Account");
            }
            if (!ModelState.IsValid)
            {
                vm.Pandit = await _panditService.GetByIdAsync(vm.PanditId);
                vm.Services = await _service.GetServicesAsync();
                return View(vm);
            }

            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var booking = await _service.CreateAsync(vm, userId);
            TempData["BookingCreated"] = true;
            return RedirectToAction(nameof(Details), new { id = booking.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            var booking = await _service.GetByIdAsync(id);
            if (booking == null) return NotFound();

            var isAdmin = User.IsInRole("SuperAdmin") || User.IsInRole("Admin");
            var isOwner = booking.UserId == userId;
            var isBookingPandit = booking.Pandit?.UserId == userId;
            if (!isAdmin && !isOwner && !isBookingPandit) return Forbid();

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin,Admin,Pandit")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            if (!BookingStatus.All.Contains(status)) return BadRequest();

            var booking = await _service.GetByIdAsync(id);
            if (booking == null) return NotFound();

            var isAdmin = User.IsInRole("SuperAdmin") || User.IsInRole("Admin");
            if (!isAdmin)
            {
                var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
                if (booking.Pandit?.UserId != userId) return Forbid();
            }

            await _service.UpdateStatusAsync(id, status);
            return RedirectToAction(nameof(Details), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            var booking = await _service.GetByIdAsync(id);
            if (booking == null) return NotFound();

            var isOwner = booking.UserId == userId;
            var isAdminPandit = User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Pandit");
            if (!isOwner && !isAdminPandit) return Forbid();

            if (booking.Status == BookingStatus.Pending || booking.Status == BookingStatus.Confirmed)
            {
                await _service.UpdateStatusAsync(id, BookingStatus.Cancelled);
            }

            TempData["BookingCancelled"] = true;
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}

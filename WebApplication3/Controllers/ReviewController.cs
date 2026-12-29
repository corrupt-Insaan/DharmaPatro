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
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly PanditService _panditService;

        public ReviewController(ApplicationDbContext db, PanditService panditService)
        {
            _db = db;
            _panditService = panditService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Submit(ReviewViewModel vm)
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin") || User.IsInRole("Pandit"))
            {
                TempData["ReviewError"] = "Only registered users can submit reviews.";
                if (!vm.PanditId.HasValue) return RedirectToAction("Index", "Home");
                return RedirectToAction("Details", "Pandit", new { id = vm.PanditId.Value });
            }

            if (!ModelState.IsValid || !vm.PanditId.HasValue)
            {
                if (vm.PanditId.HasValue)
                {
                    TempData["ReviewError"] = "Please provide a rating and a comment.";
                    return RedirectToAction("Details", "Pandit", new { id = vm.PanditId.Value });
                }
                return RedirectToAction("Index", "Home");
            }

            var pandit = await _db.Pandits.FindAsync(vm.PanditId.Value);
            if (pandit == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var existing = await _db.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PanditId == vm.PanditId.Value && r.Type == ReviewType.Pandit);
            if (existing != null)
            {
                TempData["ReviewError"] = "You have already reviewed this pandit.";
                return RedirectToAction("Details", "Pandit", new { id = vm.PanditId.Value });
            }

            var review = new Review
            {
                UserId = userId,
                PanditId = vm.PanditId.Value,
                Type = ReviewType.Pandit,
                Rating = vm.Rating,
                Comment = vm.Comment,
                IsApproved = false,
                CreatedAt = DateTime.UtcNow
            };
            _db.Reviews.Add(review);
            await _db.SaveChangesAsync();

            TempData["ReviewSaved"] = true;
            return RedirectToAction("Details", "Pandit", new { id = vm.PanditId.Value });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitPlatform(ReviewViewModel vm)
        {
            if (User.IsInRole("SuperAdmin") || User.IsInRole("Admin"))
            {
                TempData["PlatformReviewError"] = "Only users and pandits can review the platform.";
                return Redirect("/#platform-review");
            }

            if (!ModelState.IsValid)
            {
                TempData["PlatformReviewError"] = "Please provide a rating and a comment for the platform.";
                return Redirect("/#platform-review");
            }

            if (!User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Login", "Account", new { ReturnUrl = "/#platform-review" });
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var existing = await _db.Reviews
                .FirstOrDefaultAsync(r => r.UserId == userId && r.Type == ReviewType.Platform);
            if (existing != null)
            {
                TempData["PlatformReviewError"] = "You have already reviewed the platform.";
                return Redirect("/#platform-review");
            }

            _db.Reviews.Add(new Review
            {
                UserId = userId,
                Type = ReviewType.Platform,
                Rating = vm.Rating,
                Comment = vm.Comment,
                IsApproved = false,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["PlatformReviewSaved"] = true;
            return Redirect("/#platform-review");
        }
    }
}

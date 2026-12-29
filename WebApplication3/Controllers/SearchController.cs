using System.Security.Claims;
using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    [Authorize]
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _db;

        public SearchController(ApplicationDbContext db)
        {
            _db = db;
        }

        private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        [HttpGet]
        public async Task<IActionResult> Index(string? q)
        {
            var vm = new SearchResultsViewModel
            {
                IsManagement = User.IsInRole("SuperAdmin") || User.IsInRole("Admin")
            };

            var term = q?.Trim() ?? "";
            vm.Query = term;
            if (string.IsNullOrEmpty(term)) return View(vm);

            var userId = GetUserId();
            vm.IsPandit = await _db.Pandits.AnyAsync(p => p.UserId == userId);

            // Content + marketplace (available to every signed-in role)
            vm.Festivals = await _db.Festivals
                .Where(f => f.IsActive && (f.Name.Contains(term) || (f.NepaliName != null && f.NepaliName.Contains(term))))
                .OrderBy(f => f.Name)
                .Take(6)
                .ToListAsync();

            vm.Pujas = await _db.PujaGuides
                .Where(p => p.IsActive && (p.Name.Contains(term) || (p.Description != null && p.Description.Contains(term))))
                .OrderBy(p => p.Name)
                .Take(6)
                .ToListAsync();

            vm.Mantras = await _db.Mantras
                .Where(m => m.IsActive && (m.Title.Contains(term) || (m.NepaliMeaning != null && m.NepaliMeaning.Contains(term))))
                .OrderBy(m => m.Title)
                .Take(6)
                .ToListAsync();

            vm.Pandits = await _db.Pandits
                .Where(p => p.IsApproved && (p.FullName.Contains(term)
                    || (p.Location != null && p.Location.Contains(term))
                    || (p.District != null && p.District.Contains(term))
                    || (p.Specializations != null && p.Specializations.Contains(term))
                    || (p.Email != null && p.Email.Contains(term))))
                .OrderBy(p => p.FullName)
                .Take(6)
                .ToListAsync();

            if (vm.IsManagement)
            {
                // Management scope: people, bookings, contact messages
                vm.Users = await _db.Users
                    .Where(u => (u.FullName != null && u.FullName.Contains(term))
                        || (u.Email != null && u.Email.Contains(term))
                        || (u.PhoneNumber != null && u.PhoneNumber.Contains(term)))
                    .OrderBy(u => u.FullName)
                    .Take(6)
                    .ToListAsync();

                vm.Bookings = await _db.Bookings
                    .Include(b => b.Pandit)
                    .Include(b => b.ReligiousService)
                    .Include(b => b.User)
                    .Where(b => b.Id.ToString().Contains(term)
                        || b.CustomerName.Contains(term)
                        || b.Status.Contains(term)
                        || (b.Pandit != null && b.Pandit.FullName.Contains(term))
                        || (b.ReligiousService != null && b.ReligiousService.Name.Contains(term))
                        || (b.User != null && b.User.Email != null && b.User.Email.Contains(term)))
                    .OrderByDescending(b => b.UpdatedAt)
                    .Take(6)
                    .ToListAsync();

                vm.ContactMessages = await _db.ContactMessages
                    .Where(m => m.Name.Contains(term) || m.Email.Contains(term) || m.Message.Contains(term))
                    .OrderByDescending(m => m.CreatedAt)
                    .Take(6)
                    .ToListAsync();
            }
            else
            {
                // Personal scope: only data the current user is allowed to see
                if (vm.IsPandit)
                {
                    var panditId = await _db.Pandits.Where(p => p.UserId == userId).Select(p => p.Id).FirstAsync();

                    vm.Bookings = await _db.Bookings
                        .Include(b => b.Pandit)
                        .Include(b => b.ReligiousService)
                        .Include(b => b.User)
                        .Where(b => b.PanditId == panditId
                            && (b.Id.ToString().Contains(term)
                                || b.CustomerName.Contains(term)
                                || b.Status.Contains(term)
                                || (b.ReligiousService != null && b.ReligiousService.Name.Contains(term))
                                || (b.User != null && b.User.FullName != null && b.User.FullName.Contains(term))))
                        .OrderByDescending(b => b.UpdatedAt)
                        .Take(6)
                        .ToListAsync();

                    vm.Conversations = await _db.Conversations
                        .Include(c => c.Pandit)
                        .Include(c => c.User)
                        .Where(c => c.PanditId == panditId
                            && (c.Title.Contains(term)
                                || (c.User != null && c.User.FullName != null && c.User.FullName.Contains(term))
                                || (c.User != null && c.User.Email != null && c.User.Email.Contains(term))))
                        .OrderByDescending(c => c.UpdatedAt)
                        .Take(6)
                        .ToListAsync();
                }
                else
                {
                    vm.Bookings = await _db.Bookings
                        .Include(b => b.Pandit)
                        .Include(b => b.ReligiousService)
                        .Include(b => b.User)
                        .Where(b => b.UserId == userId
                            && (b.Id.ToString().Contains(term)
                                || b.CustomerName.Contains(term)
                                || b.Status.Contains(term)
                                || (b.ReligiousService != null && b.ReligiousService.Name.Contains(term))
                                || (b.Pandit != null && b.Pandit.FullName.Contains(term))))
                        .OrderByDescending(b => b.UpdatedAt)
                        .Take(6)
                        .ToListAsync();

                    vm.Conversations = await _db.Conversations
                        .Include(c => c.Pandit)
                        .Include(c => c.User)
                        .Where(c => c.UserId == userId
                            && (c.Title.Contains(term)
                                || (c.Pandit != null && c.Pandit.FullName.Contains(term))))
                        .OrderByDescending(c => c.UpdatedAt)
                        .Take(6)
                        .ToListAsync();
                }
            }

            return View(vm);
        }
    }
}
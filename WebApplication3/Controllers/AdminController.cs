using System.Security.Claims;
using DharmaPatro.Data;
using DharmaPatro.Models;
using DharmaPatro.Services;
using DharmaPatro.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly AdminService _adminService;
        private readonly BookingService _booking;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IWebHostEnvironment _env;
        private readonly PanditService _panditService;

        public AdminController(ApplicationDbContext db, AdminService adminService, BookingService booking, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, SignInManager<ApplicationUser> signInManager, IWebHostEnvironment env, PanditService panditService)
        {
            _db = db;
            _adminService = adminService;
            _booking = booking;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _env = env;
            _panditService = panditService;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard(int? bookingYear, int? usersYear)
        {
            var vm = await _adminService.GetDashboardAsync(bookingYear, usersYear);
            return View(vm);
        }

        // ---------- Users ----------
        [HttpGet]
        public async Task<IActionResult> UserProfile(string id)
        {
            var user = await _db.Users
                .Include(u => u.Bookings)!
                    .ThenInclude(b => b.Pandit)
                .Include(u => u.Reviews)
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return NotFound();

            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var totalBookings = user.Bookings != null ? user.Bookings.Count : 0;
            var totalReviews = user.Reviews != null ? user.Reviews.Count : 0;
            var totalSpent = user.Bookings != null
                ? user.Bookings.Where(b => b.Status == BookingStatus.Completed).Sum(b => b.Pandit != null ? b.Pandit.BasePrice : 0)
                : 0;

            return View(new UserDetailViewModel
            {
                UserId = user.Id,
                FullName = user.FullName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                ProfilePicture = user.ProfilePicture,
                CreatedAt = user.CreatedAt,
                Roles = roles,
                TotalBookings = totalBookings,
                TotalReviews = totalReviews,
                TotalSpent = totalSpent
            });
        }

        [HttpGet]
        public async Task<IActionResult> Users(int? year, int? month, string? search)
        {
            var users = await _db.Users.OrderBy(u => u.CreatedAt).ToListAsync();
            var availableYears = new List<int>();
            var query = (search ?? "").Trim();
            var vms = new List<UserRoleViewModel>();
            foreach (var u in users)
            {
                var roles = (await _userManager.GetRolesAsync(u)).ToList();
                // Only show users with the "User" role (exclude Admin, SuperAdmin, Pandit)
                if (!roles.Contains("User")) continue;

                if (!availableYears.Contains(u.CreatedAt.Year))
                    availableYears.Add(u.CreatedAt.Year);

                if (year.HasValue && u.CreatedAt.Year != year.Value) continue;
                if (month.HasValue && u.CreatedAt.Month != month.Value) continue;

                if (!string.IsNullOrEmpty(query))
                {
                    var fullName = u.FullName ?? "";
                    var email = u.Email ?? "";
                    var phone = u.PhoneNumber ?? "";
                    if (!fullName.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                        !email.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                        !phone.Contains(query, StringComparison.OrdinalIgnoreCase))
                        continue;
                }

                vms.Add(new UserRoleViewModel
                {
                    UserId = u.Id,
                    FullName = u.FullName ?? "",
                    Email = u.Email ?? "",
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt,
                    Roles = roles.Where(r => r == "User").ToList(),
                    AvailableRoles = new List<string> { "User" }
                });
            }
            availableYears.Sort();
            ViewData["SelectedYear"] = year;
            ViewData["SelectedMonth"] = month;
            ViewData["SelectedSearch"] = query;
            ViewData["AvailableYears"] = availableYears;
            return View(vms);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UserRoles(string userId, string role, bool add)
        {
            var selfId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (!await _roleManager.RoleExistsAsync(role)) return RedirectToAction(nameof(Users));

            var isInRole = await _userManager.IsInRoleAsync(user, role);
            if (add && !isInRole)
            {
                // Prevent the admin from stripping their own Admin role (safety)
                await _userManager.AddToRoleAsync(user, role);
            }
            else if (!add && isInRole)
            {
                if (user.Id == selfId && (role == "Admin" || role == "SuperAdmin"))
                {
                    TempData["RoleError"] = "You cannot remove your own " + role + " role.";
                }
                else
                {
                    await _userManager.RemoveFromRoleAsync(user, role);
                }
            }
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var selfId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _db.Users.FindAsync(id);
            if (user != null && user.Id != selfId)
            {
                _db.Users.Remove(user);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Users));
        }

        // ---------- Admins (SuperAdmin only) ----------
        [HttpGet]
        public async Task<IActionResult> Admins()
        {
            var users = await _db.Users
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();
            var vms = new List<UserRoleViewModel>();
            foreach (var u in users)
            {
                var roles = (await _userManager.GetRolesAsync(u)).ToList();
                // SuperAdmin is above the Admins section and is not listed here.
                if (roles.Contains("SuperAdmin")) continue;
                // Only show users that hold the Admin role.
                if (!roles.Contains("Admin")) continue;
                vms.Add(new UserRoleViewModel
                {
                    UserId = u.Id,
                    FullName = u.FullName ?? "",
                    Email = u.Email ?? "",
                    PhoneNumber = u.PhoneNumber,
                    CreatedAt = u.CreatedAt,
                    Roles = roles,
                    AvailableRoles = new List<string> { "Admin" }
                });
            }
            return View(vms);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult AdminCreate() => View(new AdminCreateViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AdminCreate(AdminCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var existingUser = await _userManager.FindByEmailAsync(vm.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError(string.Empty, "A user with this email already exists.");
                return View(vm);
            }

            var user = new ApplicationUser
            {
                UserName = vm.Email,
                Email = vm.Email,
                FullName = vm.FullName,
                PhoneNumber = vm.PhoneNumber,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, vm.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["RoleSuccess"] = "Admin account created successfully.";
                return RedirectToAction(nameof(Admins));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteAdmin(string userId)
        {
            var selfId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            if (user.Id == selfId)
            {
                TempData["RoleError"] = "You cannot delete your own account.";
                return RedirectToAction(nameof(Admins));
            }

            await _userManager.DeleteAsync(user);
            TempData["RoleSuccess"] = "Admin account deleted.";
            return RedirectToAction(nameof(Admins));
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ManagePermissions(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            var currentPermissions = string.IsNullOrEmpty(user.Permissions)
                ? new List<string>()
                : user.Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries).Select(p => p.Trim()).ToList();

            ViewBag.UserName = user.FullName ?? user.Email;
            ViewBag.UserId = user.Id;
            ViewBag.AllPermissions = ApplicationUser.AllPermissions;
            ViewBag.CurrentPermissions = currentPermissions;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SavePermissions(string userId, string[] permissions)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            user.SetPermissions(permissions);
            await _userManager.UpdateAsync(user);

            TempData["RoleSuccess"] = $"Permissions updated for {user.FullName ?? user.Email}.";
            return RedirectToAction(nameof(ManagePermissions), new { userId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ToggleAdmin(string userId, bool isAdmin)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var isCurrentlyAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            if (isAdmin && !isCurrentlyAdmin)
            {
                await _userManager.AddToRoleAsync(user, "Admin");
                TempData["RoleSuccess"] = "Admin access granted.";
            }
            else if (!isAdmin && isCurrentlyAdmin)
            {
                await _userManager.RemoveFromRoleAsync(user, "Admin");
                TempData["RoleSuccess"] = "Admin access revoked.";
            }
            return RedirectToAction(nameof(Admins));
        }

        // ---------- Pandits ----------
        [HttpGet]
        public async Task<IActionResult> Pandits(string? location, int? serviceId, string? search)
        {
            var query = _db.Pandits
                .Include(p => p.Services)!
                    .ThenInclude(s => s.ReligiousService)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(location))
            {
                query = query.Where(p => p.Location != null && p.Location.Contains(location));
                ViewData["SelectedLocation"] = location;
            }

            if (serviceId.HasValue)
            {
                query = query.Where(p => p.Services!.Any(s => s.ReligiousServiceId == serviceId.Value));
                ViewData["SelectedServiceId"] = serviceId.Value;
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(p => p.FullName != null && p.FullName.Contains(term));
                ViewData["SelectedSearch"] = term;
            }

            var pandits = await query.OrderByDescending(p => p.CreatedAt).ToListAsync();

            ViewBag.Locations = await _db.Pandits
                .Where(p => p.Location != null)
                .Select(p => p.Location!)
                .Distinct()
                .OrderBy(l => l)
                .ToListAsync();

            ViewBag.Services = await _db.ReligiousServices
                .OrderBy(s => s.Name)
                .ToListAsync();

            return View(pandits);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleVerify(int id)
        {
            var p = await _db.Pandits.FindAsync(id);
            if (p != null)
            {
                p.IsVerified = !p.IsVerified;
                if (!p.IsVerified)
                {
                    p.IsApproved = false;
                }
                p.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Pandits));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleAvailable(int id)
        {
            var p = await _db.Pandits.FindAsync(id);
            if (p != null)
            {
                p.IsAvailable = !p.IsAvailable;
                p.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Pandits));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ApprovePandit(int id)
        {
            var p = await _db.Pandits.FindAsync(id);
            if (p != null)
            {
                p.IsApproved = true;
                p.IsVerified = true;
                p.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["RoleSuccess"] = $"{p.FullName} has been approved.";
            }
            return RedirectToAction(nameof(Pandits));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> RejectPandit(int id)
        {
            var p = await _db.Pandits.FindAsync(id);
            if (p != null)
            {
                p.IsApproved = false;
                p.UpdatedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["RoleSuccess"] = $"{p.FullName} has been rejected.";
            }
            return RedirectToAction(nameof(Pandits));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeletePandit(int id)
        {
            var p = await _db.Pandits.FindAsync(id);
            if (p != null)
            {
                var name = p.FullName;
                _db.Pandits.Remove(p);
                await _db.SaveChangesAsync();
                TempData["RoleSuccess"] = $"{name} has been deleted.";
            }
            return RedirectToAction(nameof(Pandits));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> MessagePandit(int panditId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var pandit = await _db.Pandits.FindAsync(panditId);
            if (pandit == null) return NotFound();

            var existing = await _db.Conversations
                .FirstOrDefaultAsync(c => c.PanditId == panditId && c.UserId == userId);
            if (existing != null)
            {
                return RedirectToAction("Chat", "Message", new { id = existing.Id });
            }

            var conv = new Conversation
            {
                PanditId = panditId,
                UserId = userId,
                Title = $"Admin message to {pandit.FullName}",
                BookingId = 0
            };
            _db.Conversations.Add(conv);
            await _db.SaveChangesAsync();

            return RedirectToAction("Chat", "Message", new { id = conv.Id });
        }

        // ---------- Bookings ----------
        [HttpGet]
        public async Task<IActionResult> Bookings(string? status, int? year, int? month, string? service)
        {
            var query = _db.Bookings
                .Include(b => b.Pandit)
                .Include(b => b.User)
                .Include(b => b.ReligiousService)
                .AsQueryable();

            if (!string.IsNullOrEmpty(status) && BookingStatus.All.Contains(status))
            {
                query = query.Where(b => b.Status == status);
            }

            if (!string.IsNullOrEmpty(service))
            {
                query = query.Where(b => b.ReligiousService != null && b.ReligiousService.Name.Contains(service));
                ViewData["SelectedService"] = service;
            }

            if (year.HasValue)
            {
                query = query.Where(b => b.CreatedAt.Year == year.Value);
                ViewData["SelectedYear"] = year.Value;
            }

            if (month.HasValue && month.Value >= 1 && month.Value <= 12)
            {
                query = query.Where(b => b.CreatedAt.Month == month.Value);
                ViewData["SelectedMonth"] = month.Value;
            }

            var bookings = await query.OrderByDescending(b => b.CreatedAt).ToListAsync();

            var guides = await _db.PujaGuides.AsNoTracking().ToListAsync();
            var guideByService = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var svcName in bookings.Where(b => b.ReligiousService != null).Select(b => b.ReligiousService!.Name).Distinct())
            {
                var guideId = Services.AdminService.FindGuideIdByName(svcName, guides);
                if (guideId.HasValue && !guideByService.ContainsKey(svcName))
                    guideByService[svcName] = guideId.Value;
            }

            ViewData["SelectedStatus"] = status;
            ViewData["GuideByService"] = guideByService;
            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> BookingDetails(int id)
        {
            var booking = await _db.Bookings
                .Include(b => b.Pandit)
                .Include(b => b.User)
                .Include(b => b.ReligiousService)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null) return NotFound();
            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetBookingStatus(int id, string status)
        {
            if (BookingStatus.All.Contains(status))
            {
                await _booking.UpdateStatusAsync(id, status);
            }
            return RedirectToAction(nameof(Bookings));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookingDelete(int id)
        {
            var b = await _db.Bookings.FindAsync(id);
            if (b != null)
            {
                _db.Bookings.Remove(b);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Bookings));
        }

        // ---------- Festivals ----------
        [HttpGet]
        public async Task<IActionResult> Festivals(string? search)
        {
            var query = _db.Festivals.Include(f => f.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(f => f.Name.Contains(search));
            var items = await query.OrderBy(f => f.Name).ToListAsync();
            ViewData["SelectedSearch"] = search;
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> FestivalCreate()
        {
            ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
            return View(new Festival());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FestivalCreate(Festival model, IFormFile? photo)
        {
            if (photo != null && photo.Length > 0)
            {
                var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
                    return View(model);
                }
            }

            if (ModelState.IsValid)
            {
                _db.Festivals.Add(model);
                await _db.SaveChangesAsync();

                if (photo != null && photo.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "festivals");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                    var fileName = $"festival_{model.Id}{ext}";
                    var oldFile = Path.Combine(uploadsDir, fileName);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);

                    var filePath = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }
                    model.Image = $"/images/festivals/{fileName}";
                    await _db.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Festivals));
            }
            ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> FestivalEdit(int id)
        {
            var item = await _db.Festivals.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FestivalEdit(Festival model, IFormFile? photo)
        {
            if (photo != null && photo.Length > 0)
            {
                var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
                    return View(model);
                }
            }

            if (ModelState.IsValid)
            {
                if (photo == null || photo.Length == 0)
                {
                    var existing = await _db.Festivals.AsNoTracking()
                        .Where(f => f.Id == model.Id).Select(f => f.Image).FirstOrDefaultAsync();
                    model.Image = existing;
                }
                else
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "festivals");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                    var fileName = $"festival_{model.Id}{ext}";
                    var oldFile = Path.Combine(uploadsDir, fileName);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);

                    var filePath = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }
                    model.Image = $"/images/festivals/{fileName}";
                }
                model.UpdatedAt = DateTime.UtcNow;
                _db.Festivals.Update(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Festivals));
            }
            ViewBag.Categories = await _db.FestivalCategories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> FestivalView(int id)
        {
            var item = await _db.Festivals.Include(f => f.Category).FirstOrDefaultAsync(f => f.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FestivalDelete(int id)
        {
            var item = await _db.Festivals.FindAsync(id);
            if (item != null)
            {
                if (!string.IsNullOrEmpty(item.Image) && item.Image.StartsWith("/images/festivals/"))
                {
                    var filePath = Path.Combine(_env.WebRootPath, item.Image.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                _db.Festivals.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Festivals));
        }

        // ---------- Puja Guides ----------
        [HttpGet]
        public async Task<IActionResult> Pujas(string? search)
        {
            var query = _db.PujaGuides.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(p => p.Name.Contains(search));
            var items = await query.OrderBy(p => p.Name).ToListAsync();
            ViewData["SelectedSearch"] = search;
            return View(items);
        }

        [HttpGet]
        public IActionResult PujaCreate() => View(new PujaGuide());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PujaCreate(PujaGuide model, IFormFile? photo)
        {
            if (photo != null && photo.Length > 0)
            {
                var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    return View(model);
                }
            }

            if (ModelState.IsValid)
            {
                _db.PujaGuides.Add(model);
                await _db.SaveChangesAsync();

                if (photo != null && photo.Length > 0)
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "pujas");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                    var fileName = $"puja_{model.Id}{ext}";
                    var oldFile = Path.Combine(uploadsDir, fileName);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);

                    var filePath = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }
                    model.Image = $"/images/pujas/{fileName}";
                    await _db.SaveChangesAsync();
                }
                return RedirectToAction(nameof(Pujas));
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> PujaView(int id)
        {
            var item = await _db.PujaGuides.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> PujaEdit(int id)
        {
            var item = await _db.PujaGuides.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PujaEdit(PujaGuide model, IFormFile? photo)
        {
            if (photo != null && photo.Length > 0)
            {
                var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    return View(model);
                }
            }

            if (ModelState.IsValid)
            {
                if (photo == null || photo.Length == 0)
                {
                    var existing = await _db.PujaGuides.AsNoTracking()
                        .Where(p => p.Id == model.Id).Select(p => p.Image).FirstOrDefaultAsync();
                    model.Image = existing;
                }
                else
                {
                    var uploadsDir = Path.Combine(_env.WebRootPath, "images", "pujas");
                    if (!Directory.Exists(uploadsDir))
                        Directory.CreateDirectory(uploadsDir);

                    var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
                    var fileName = $"puja_{model.Id}{ext}";
                    var oldFile = Path.Combine(uploadsDir, fileName);
                    if (System.IO.File.Exists(oldFile))
                        System.IO.File.Delete(oldFile);

                    var filePath = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await photo.CopyToAsync(stream);
                    }
                    model.Image = $"/images/pujas/{fileName}";
                }
                model.UpdatedAt = DateTime.UtcNow;
                _db.PujaGuides.Update(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Pujas));
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PujaToggle(int id)
        {
            var item = await _db.PujaGuides.FindAsync(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Pujas));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PujaDelete(int id)
        {
            var item = await _db.PujaGuides.FindAsync(id);
            if (item != null)
            {
                if (!string.IsNullOrEmpty(item.Image) && item.Image.StartsWith("/images/pujas/"))
                {
                    var filePath = Path.Combine(_env.WebRootPath, item.Image.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                _db.PujaGuides.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Pujas));
        }

        // ---------- Mantras ----------
        [HttpGet]
        public async Task<IActionResult> Mantras(string? search)
        {
            var query = _db.Mantras.Include(m => m.Category).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(m => m.Title.Contains(search));
            var items = await query.OrderBy(m => m.Title).ToListAsync();
            ViewData["SelectedSearch"] = search;
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> MantraCreate()
        {
            ViewBag.Categories = await _db.MantraCategories.OrderBy(c => c.Name).ToListAsync();
            return View(new Mantra());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MantraCreate(Mantra model)
        {
            if (ModelState.IsValid)
            {
                _db.Mantras.Add(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Mantras));
            }
            ViewBag.Categories = await _db.MantraCategories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> MantraView(int id)
        {
            var item = await _db.Mantras.Include(m => m.Category).FirstOrDefaultAsync(m => m.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public async Task<IActionResult> MantraEdit(int id)
        {
            var item = await _db.Mantras.FindAsync(id);
            if (item == null) return NotFound();
            ViewBag.Categories = await _db.MantraCategories.OrderBy(c => c.Name).ToListAsync();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MantraEdit(Mantra model)
        {
            if (ModelState.IsValid)
            {
                model.UpdatedAt = DateTime.UtcNow;
                _db.Mantras.Update(model);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(MantraView), new { id = model.Id });
            }
            ViewBag.Categories = await _db.MantraCategories.OrderBy(c => c.Name).ToListAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MantraToggle(int id)
        {
            var item = await _db.Mantras.FindAsync(id);
            if (item != null)
            {
                item.IsActive = !item.IsActive;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Mantras));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MantraDelete(int id)
        {
            var item = await _db.Mantras.FindAsync(id);
            if (item != null)
            {
                _db.Mantras.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Mantras));
        }

        // ---------- Reviews ----------
        [HttpGet]
        public async Task<IActionResult> Reviews(string? type)
        {
            var query = _db.Reviews
                .Include(r => r.User)
                .Include(r => r.Pandit)
                .AsQueryable();

            ViewBag.FilterType = type;
            if (type == "Pandit") query = query.Where(r => r.Type == ReviewType.Pandit);
            else if (type == "Platform") query = query.Where(r => r.Type == ReviewType.Platform);

            var items = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();

            // Role lookup for reviewers (so admins can see whether a User or Pandit wrote it)
            var reviewerIds = items.Where(r => r.UserId != null).Select(r => r.UserId!).Distinct().ToList();
            var rolesByUser = new Dictionary<string, List<string>>();
            foreach (var uid in reviewerIds)
            {
                var u = await _userManager.FindByIdAsync(uid);
                if (u != null)
                {
                    var roles = (await _userManager.GetRolesAsync(u)).ToList();
                    rolesByUser[uid] = roles;
                }
            }
            ViewBag.RolesByUser = rolesByUser;

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleReview(int id)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review != null)
            {
                review.IsApproved = !review.IsApproved;
                await _db.SaveChangesAsync();
                if (review.Type == ReviewType.Pandit && review.PanditId.HasValue)
                {
                    await _panditService.RecomputedRating(review.PanditId.Value);
                }
            }
            return RedirectToAction(nameof(Reviews));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewReply(int id, string reply, string? type)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review != null && !string.IsNullOrWhiteSpace(reply))
            {
                review.ReplyText = reply.Trim();
                review.RepliedById = User.FindFirstValue(ClaimTypes.NameIdentifier);
                review.RepliedByName = User.Identity?.Name ?? "Administrator";
                review.RepliedAt = DateTime.UtcNow;
                await _db.SaveChangesAsync();
                TempData["RoleSuccess"] = "Reply posted to the review.";
            }
            return RedirectToAction(nameof(Reviews), new { type });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewDelete(int id, string? type)
        {
            var review = await _db.Reviews.FindAsync(id);
            if (review != null)
            {
                _db.Reviews.Remove(review);
                await _db.SaveChangesAsync();
                if (review.Type == ReviewType.Pandit && review.PanditId.HasValue)
                {
                    await _panditService.RecomputedRating(review.PanditId.Value);
                }
            }
            return RedirectToAction(nameof(Reviews), new { type });
        }

        // ---------- Notifications ----------
        [HttpGet]
        public async Task<IActionResult> Notifications(string? status, string? search)
        {
            var query = _db.Notifications
                .Include(n => n.User)
                .Where(n => !n.IsSystem)
                .AsQueryable();

            if (status == "unread") query = query.Where(n => !n.IsRead);
            else if (status == "read") query = query.Where(n => n.IsRead);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(n =>
                    n.Title.Contains(s) ||
                    (n.Message != null && n.Message.Contains(s)) ||
                    (n.RecipientType != null && n.RecipientType.Contains(s)) ||
                    (n.User != null && n.User.Email != null && n.User.Email.Contains(s)));
            }

            var items = await query.OrderByDescending(n => n.CreatedAt).Take(200).ToListAsync();
            ViewData["SelectedStatus"] = status;
            ViewData["SelectedSearch"] = search;
            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> NotificationCompose()
        {
            var users = await _userManager.GetUsersInRoleAsync("User");
            var pandits = await _userManager.GetUsersInRoleAsync("Pandit");
            ViewBag.Users = users.Concat(pandits)
                .GroupBy(u => u.Id)
                .Select(g => g.First())
                .OrderBy(u => u.Email)
                .ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendNotification(string title, string message, string? sendTo, string[]? userIds, string? link)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(message))
            {
                TempData["NotifError"] = "Title and message are required.";
                return RedirectToAction(nameof(NotificationCompose));
            }

            var recipients = new List<(string? user, string? type)>();
            switch (sendTo)
            {
                case "all-users":
                case "all":
                    var users = await _userManager.GetUsersInRoleAsync("User");
                    recipients.AddRange(users.Select(u => (u.Id!, (string?)"All Users")));
                    break;
                case "all-pandits":
                    var pandits = await _userManager.GetUsersInRoleAsync("Pandit");
                    recipients.AddRange(pandits.Select(u => (u.Id!, (string?)"All Pandits")));
                    break;
                default:
                    if (userIds != null)
                    {
                        foreach (var id in userIds.Where(i => !string.IsNullOrWhiteSpace(i)).Distinct())
                            recipients.Add((id, null));
                    }
                    break;
            }

            if (recipients.Count == 0)
            {
                TempData["NotifError"] = "No recipients found for the selected audience.";
                return RedirectToAction(nameof(NotificationCompose));
            }

            foreach (var (uid, type) in recipients)
            {
                _db.Notifications.Add(new Notification
                {
                    UserId = uid,
                    Title = title.Trim(),
                    Message = message.Trim(),
                    Link = link,
                    RecipientType = type,
                    IsRead = false
                });
            }
            await _db.SaveChangesAsync();
            TempData["NotifSuccess"] = $"Notification sent to {recipients.Count} recipient(s).";
            return RedirectToAction(nameof(Notifications));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NotificationDelete(int id)
        {
            var n = await _db.Notifications.FindAsync(id);
            if (n != null)
            {
                _db.Notifications.Remove(n);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Notifications));
        }

        // ---------- Contact Messages ----------
        [HttpGet]
        public async Task<IActionResult> ContactMessages(string? status, string? search)
        {
            var query = _db.ContactMessages.AsQueryable();

            if (status == "unread") query = query.Where(c => !c.IsRead);
            else if (status == "read") query = query.Where(c => c.IsRead);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim();
                query = query.Where(c =>
                    c.Name.Contains(s) ||
                    c.Email.Contains(s) ||
                    c.Message.Contains(s));
            }

            var items = await query.OrderByDescending(c => c.CreatedAt).ToListAsync();
            ViewData["SelectedStatus"] = status;
            ViewData["SelectedSearch"] = search;
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleContactRead(int id)
        {
            var c = await _db.ContactMessages.FindAsync(id);
            if (c != null)
            {
                c.IsRead = !c.IsRead;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ContactMessages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactDelete(int id)
        {
            var c = await _db.ContactMessages.FindAsync(id);
            if (c != null)
            {
                _db.ContactMessages.Remove(c);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ContactMessages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactReply(int id, string reply)
        {
            if (string.IsNullOrWhiteSpace(reply))
            {
                TempData["ContactError"] = "Reply message cannot be empty.";
                return RedirectToAction(nameof(ContactMessages));
            }

            var c = await _db.ContactMessages.FindAsync(id);
            if (c == null)
            {
                TempData["ContactError"] = "Message not found.";
                return RedirectToAction(nameof(ContactMessages));
            }

            c.Reply = reply.Trim();
            c.RepliedAt = DateTime.UtcNow;
            c.IsRead = true;
            _db.ContactMessages.Update(c);

            var match = await _userManager.FindByEmailAsync(c.Email);
            if (match != null)
            {
                _db.Notifications.Add(new Notification
                {
                    UserId = match.Id,
                    Title = "Reply to your message",
                    Message = $"{c.Name}, {reply.Trim()}",
                    IsSystem = false,
                    IsRead = false
                });
            }

            await _db.SaveChangesAsync();
            TempData["ContactSuccess"] = match != null
                ? "Reply sent to the user."
                : "Reply saved (no matching account for this email).";
            return RedirectToAction(nameof(ContactMessages));
        }

        // ---------- Newsletter Subscribers ----------
        [HttpGet]
        public async Task<IActionResult> Newsletters()
        {
            var items = await _db.Newsletters
                .OrderByDescending(n => n.SubscribedAt)
                .ToListAsync();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewsletterToggle(int id)
        {
            var n = await _db.Newsletters.FindAsync(id);
            if (n != null)
            {
                n.IsActive = !n.IsActive;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Newsletters));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NewsletterDelete(int id)
        {
            var n = await _db.Newsletters.FindAsync(id);
            if (n != null)
            {
                _db.Newsletters.Remove(n);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Newsletters));
        }

        // ---------- Profile (Super Admin / Admin) ----------
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();
            return View(new EditProfileViewModel
            {
                Id = user.Id,
                FullName = user.FullName ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                ExistingProfilePicture = user.ProfilePicture
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();

            user.FullName = vm.FullName;
            user.PhoneNumber = vm.PhoneNumber;
            user.Address = vm.Address;

            if (vm.ProfilePictureFile != null && vm.ProfilePictureFile.Length > 0)
            {
                var uploadsDir = Path.Combine(_env.WebRootPath, "images", "profiles");
                if (!Directory.Exists(uploadsDir))
                    Directory.CreateDirectory(uploadsDir);

                var ext = Path.GetExtension(vm.ProfilePictureFile.FileName).ToLowerInvariant();
                var allowedExts = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                if (!allowedExts.Contains(ext))
                {
                    ModelState.AddModelError(string.Empty, "Only JPG, PNG, GIF, and WebP images are allowed.");
                    return View(vm);
                }

                var fileName = $"{user.Id}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ProfilePictureFile.CopyToAsync(stream);
                }

                user.ProfilePicture = $"/images/profiles/{fileName}";
            }

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["ProfileSaved"] = true;
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(vm);
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, vm.CurrentPassword, vm.NewPassword);
            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);
                TempData["PasswordChanged"] = true;
                return RedirectToAction(nameof(Profile));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(vm);
        }
    }
}

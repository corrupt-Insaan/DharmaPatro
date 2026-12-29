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
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _db;
        private readonly BookingService _booking;
        private readonly NotificationService _notifications;
        private readonly IWebHostEnvironment _env;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ApplicationDbContext db,
            BookingService booking,
            NotificationService notifications,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _db = db;
            _booking = booking;
            _notifications = notifications;
            _env = env;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var signedInUser = await _userManager.FindByEmailAsync(model.Email);
                if (signedInUser != null &&
                    (await _userManager.IsInRoleAsync(signedInUser, "SuperAdmin") ||
                     await _userManager.IsInRoleAsync(signedInUser, "Admin")))
                {
                    return RedirectToAction("Dashboard", "Admin");
                }
                return RedirectToLocal(model.ReturnUrl);
            }
            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "Your account is locked. Try again in a few minutes.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult RegisterChoice()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null, string? role = null)
        {
            var effectiveRole = (role == "Pandit") ? "Pandit" : "User";
            return View(new RegisterViewModel { ReturnUrl = returnUrl, Role = effectiveRole });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var effectiveRole = model.Role == "Pandit" ? "Pandit" : "User";

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FullName = model.FullName,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, effectiveRole);

                if (effectiveRole == "Pandit")
                {
                    var pandit = new Pandit
                    {
                        UserId = user.Id,
                        FullName = model.FullName,
                        Email = model.Email,
                        Phone = model.PhoneNumber,
                        IsVerified = false,
                        IsApproved = false,
                        IsAvailable = true,
                        Rating = 0
                    };
                    _db.Pandits.Add(pandit);
                    await _db.SaveChangesAsync();
                }

                await _signInManager.SignInAsync(user, isPersistent: false);
                if (effectiveRole == "Pandit")
                {
                    return RedirectToAction("PendingApproval", "PanditDashboard");
                }
                return RedirectToLocal(model.ReturnUrl);
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Clear any "Use as a User" session mode so it can't leak into the
            // next login in the same browser session.
            try
            {
                HttpContext.Session.Remove("AsUser");
            }
            catch
            {
                // Session middleware unavailable — ignore, logout below still works.
            }

            try
            {
                await _signInManager.SignOutAsync();
            }
            catch
            {
                // Never surface an error page on logout; fall through to Home.
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied() => View();

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError(string.Empty, "Please enter your email.");
                return View();
            }
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                // Do not reveal whether the user exists.
                ViewBag.Sent = true;
                return View();
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link = Url.Action("ResetPassword", "Account", new { token, email = user.Email }, Request.Scheme);
            // In a real app, email the link here. For demo we show it.
            ViewBag.Sent = true;
            ViewBag.ResetLink = link;
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string token, string email)
        {
            var vm = new ResetPasswordViewModel { Token = token, Email = email };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = await _userManager.FindByEmailAsync(vm.Email);
            if (user == null)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, vm.Token, vm.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(vm);
        }

        [HttpGet]
        public IActionResult ResetPasswordConfirmation() => View();

        [Authorize]
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userManager.FindByIdAsync(userId!);
            if (user == null) return NotFound();
            return View(user);
        }

        [Authorize]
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

        [Authorize]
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

        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordViewModel());

        [Authorize]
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

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            if (!UserModeHelper.CanUseUserFeatures(User, HttpContext))
            {
                return RedirectToAction("AccessDenied");
            }
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var bookings = await _booking.GetUserBookingsAsync(userId!);
            return View(bookings);
        }

        [Authorize]
        public async Task<IActionResult> Notifications()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var items = await _notifications.GetUserNotificationsAsync(userId!);
            await _notifications.MarkAllReadAsync(userId!);
            return View(items);
        }

        [Authorize]
        public IActionResult UseAsUser()
        {
            if (!User.IsInRole("Pandit"))
            {
                return RedirectToAction("Index", "Home");
            }
            UserModeHelper.EnterUserMode(HttpContext);
            return View();
        }

        [Authorize]
        public IActionResult ExitUserMode()
        {
            UserModeHelper.ExitUserMode(HttpContext);
            if (User.IsInRole("Pandit")) return RedirectToAction("Index", "PanditDashboard");
            if (User.IsInRole("Admin") || User.IsInRole("SuperAdmin")) return RedirectToAction("Dashboard", "Admin");
            return RedirectToAction("Index", "Home");
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }
    }
}

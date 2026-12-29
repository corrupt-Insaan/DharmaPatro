# DharmaPatro — Backend Work (from the start)

> How the backend was built, step by step, from project creation to the current state.
> Project root: `E:\Project1\WebApplication3` · App: `WebApplication3/` · Target: `net10.0` · DB: `DharmaPatroDb`

---

## 1. Project Setup & Foundation

- Created an **ASP.NET Core MVC** project (`net10.0`, SDK 10.0.400), SQL Server on LocalDB (`(localdb)\mssqllocaldb`).
- Renamed the default file/assembly/namespace from `WebApplication3` → **`DharmaPatro`**.
- Installed **EF Core 10** packages and the global `dotnet-ef` (10.0.0) tool.
- Configured `Program.cs`:
  - MVC (`AddControllersWithViews`) + Razor Pages (`AddRazorPages`).
  - `ApplicationDbContext` on SQL Server via connection string `DefaultConnection`.
  - Developer exception page + DB page exception filter.

## 2. Data Model (EF Core)

**DbContext:** `Data/ApplicationDbContext.cs` — exposes 22 `DbSet<T>` entities.

**Entities (`Models/`):**
- **Identity:** `ApplicationUser` (extends IdentityUser with FullName, Address, CreatedAt; optional Pandit link).
- **Pandit domain:** `Pandit`, `ReligiousService`, join `PanditReligiousService` (maps to table `PanditServices`), `Booking` (+ static `BookingStatus`), `Review`, `Payment`.
- **Content:** `Festival` (+ `FestivalCategory`), `PujaGuide`, `PujaSamagri`, `Mantra` (+ `MantraCategory`), `VratKatha`, `ReligiousArticle`.
- **Calendar:** `CalendarDate`, `Tithi`, `Muhurat`, `Holiday`.
- **Messaging:** `Conversation`, `Message`.
- **System:** `Notification`, `ErrorViewModel`.

**Naming gotcha (important):** the join entity is `PanditReligiousService` (table `PanditServices`). It was originally `PanditService`, which collided with the `DharmaPatro.Services.PanditService` class → CS0104. **Never rename it back.**

**Migrations (EF Core):**
1. `20260902090947_InitialCreate` — core schema (identity + pandit + calendar + content + booking + notifications).
2. `20260903040222_MessagingSystem` — added `Conversation` + `Message` for the messaging feature.
3. `20260904053318_ContactAndNewsletter` — added `ContactMessage` + `Newsletter` for the contact/enquiry form and newsletter subscription (2026-09-04).

## 3. Identity & Security Configuration (`Program.cs`)

- **ASP.NET Identity** with `AddDefaultIdentity<ApplicationUser>`:
  - Password rules: digit, length ≥6, uppercase, lowercase [no non-alphanumeric required].
  - Lockout: 5 attempts, 5-min lockout.
  - `RequireConfirmedAccount = false`.
- **Roles:** `Admin`, `Pandit`, `User` (seeded).
- **Cookie auth** wired to the app's own pages (not Identity UI):
  - `LoginPath = "/Account/Login"`, `AccessDeniedPath = "/Account/AccessDenied"`.
  - This fixed a 500 where default Identity UI redirect tried to render a missing `_LoginPartial`.
- **Authorization policies:** `AdminOnly`, `PanditOnly`, `AdminOrPandit`.
- **Antiforgery** on all state-changing POSTs (`[ValidateAntiForgeryToken]`).
- **Session** (added later, for the "Use as a User" mode switch):
  - `AddDistributedMemoryCache()` + `AddSession()` (30-min idle, HttpOnly, IsEssential), `app.UseSession()` before auth.

## 4. Application Services (DI — service layer, no fat controllers)

Registered scoped in `Program.cs`:
| Service | Responsibility |
|---|---|
| `CalendarService` | BS↔AD conversion (2000–2099), monthly calendar grid |
| `PanchangService` | Tithi / nakshatra / yoga / karana / muhurat details |
| `PanditService` | find/search/filter pandits, pandit details + ratings |
| `BookingService` | create booking, status transitions, pandit booking notifications |
| `FestivalService` | festival list/search, by category, details |
| `PujaService` | puja guides list/search + details |
| `MantraService` | mantras list/search + details |
| `NotificationService` | unread counts + user notifications |
| `AdminService` | admin stats + dashboard data |
| `UserModeHelper` | session-based "Use as a User" helper |
| `DbSeeder` | auto-reseed baseline data on startup |

## 5. ViewModels & Model Binding

`ViewModels/`: `HomeViewModel`, `CalendarViewModel`, `PanditSearchViewModel`, `PanditDashboardViewModel`, `DashboardViewModel` (admin), `BookingViewModel`, `ReviewViewModel`, `LoginViewModel`, `RegisterViewModel`, `ResetPasswordViewModel`, `ChangePasswordViewModel`, `EditProfileViewModel`, `UserRoleViewModel`.

## 6. Controllers & Actions (full inventory — 88 actions)

### Home `HomeController` (all visitors)
`Index` (home dashboard — now also loads testimonials from approved reviews), `About`, `Contact` (GET view + POST saves ContactMessage), `Subscribe` (POST newsletter), `Privacy`, `Terms`, `Refund`, `Error`.

### Calendar `CalendarController`
`Index(year?, month?)` — monthly grid · `Tithi` · `Muhurat(year?, month?)`.

### Festival `FestivalController`
`Index(category?, search?)` · `Details(id)`.

### Puja `PujaController`
`Index(search?)` · `Details(id)`.

### Mantra `MantraController`
`Index(category?, search?)` · `Details(id)`.

### Pandit `PanditController`
`Index(PanditSearchViewModel)` — filter by service/rating/price/availability/location/search · `Details(id)`.

### Booking `BookingController` `[Authorize]`
`Create(panditId)` GET · `Create(BookingViewModel)` POST · `Details(id)` · `UpdateStatus` · `Cancel`.
- Booking is gated: regular Users only, or Admin/Pandit when they've switched into **User mode** (`CanUseUserFeatures`).

### Account `AccountController`
`Login` (GET/POST) · `RegisterChoice` · `Register` (GET/POST, role-aware) · `Logout` · `AccessDenied` · `ForgotPassword` · `ResetPassword` · `ResetPasswordConfirmation` · `Profile` · `EditProfile` · `ChangePassword` · `MyBookings` · `Notifications` · `UseAsUser` · `ExitUserMode`.

### PanditDashboard `PanditDashboardController` `[Authorize(Roles="Pandit,Admin")]`
`Index` (profile + services stats) · `ManageServices` · `SaveServices(serviceIds, prices)` · `Setup` (GET/POST — pandit profile completed **after** registration).

### Admin `AdminController` `[Authorize(Roles="Admin")]`
- `Dashboard` · `Users` · `UserRoles` · `DeleteUser`
- `Pandits` · `ToggleVerify` · `ToggleAvailable`
- `Bookings` · `BookingDetails` · `SetBookingStatus` · `BookingDelete`
- `Festivals` / `FestivalCreate` / `FestivalEdit` / `FestivalDelete`
- `Pujas` / `PujaCreate` / `PujaEdit` / `PujaToggle` / `PujaDelete`
- `Mantras` / `MantraCreate` / `MantraEdit` / `MantraToggle` / `MantraDelete`
- `Reviews` / `ToggleReview`
- `Notifications` / `NotificationCompose` / `SendNotification` (broadcast) / `NotificationDelete`
- `ContactMessages` / `ToggleContactRead` / `ContactDelete` (2026-09-04)
- `Newsletters` / `NewsletterToggle` / `NewsletterDelete` (2026-09-04)

### Message `MessageController`
`Index` (conversations) · `Chat(id)` · `Send(conversationId, body)` · `Start(panditId)`.

### Review `ReviewController`
`Submit(ReviewViewModel)`.

## 7. Key Backend Flows

- **Registration → role:** `RegisterChoice` → `Register` (User or Pandit). Pandit registration creates a bare `Pandit` (name/email/phone) and redirects to `/PanditDashboard/Setup` to complete profile + services.
- **Booking:** User GET `/Booking/Create?panditId=…` → POST → service + date/time + contact → `Booking` row `Status=Pending` → user "Booking Submitted" notification → `/Booking/Details/{id}`.
- **Role-gating:** `[Authorize(Roles=…)]` on bookings/admin/pandit-dashboard; failed auth → `/Account/AccessDenied`.
- **"Use as a User" mode:** `AccountController.UseAsUser()` sets `Session["AsUser"]=1`; `ExitUserMode()` clears it. Booking + MyBookings check `UserModeHelper.CanUseUserFeatures` so pandit/admin can opt into User features.
- **Messaging:** `Start(panditId)` creates/returns a `Conversation` → `Chat` → `Send` persists `Message`.
- **Seeding:** `DbSeeder.SeedAsync()` runs at startup (guarded) — festivals (12), puja guides (10), mantras (10), pandits (8), pandit services (35), categories (14), calendar dates (61), reviews (8), admin user.

## 8. Backend Energy/Status

- **Builds clean**: 0 errors (2 pre-existing nullable warnings in `Services/UserModeHelper.cs`).
- All public + admin + authenticated pages verified HTTP 200.
- E2E POST tests pass (register, book, admin CRUD, role gating, pandit setup/services, logout).
- Session cleared on logout (no mode leak).

### Known backend gaps (from status audit — see `PROJECT_STATUS.md`)
- **Dormant entities with 0 UI/controller usage:** `Payment`, `PujaSamagri`, `ReligiousArticle`, `VratKatha` — decide to build surfaces (CRUD/pages) or remove them.
- Social links in the footer are `href="#"` placeholders (cosmetic).
- Home "Reminder Ad" is a static banner (no campaign management).
- Footer "Religious Articles" / "Vrat Katha" links redirect to `/Mantra/Index` (no dedicated pages).

### Resolved (2026-09-04)
- ~~Contact form had no POST handler~~ → `HomeController.Contact` POST saves a `ContactMessage` row; admin `/Admin/ContactMessages`.
- ~~Newsletter subscribe was a no-op~~ → `HomeController.Subscribe` POST saves (and de-dupes) a `Newsletter` row; admin `/Admin/Newsletters`.
- ~~Legal pages (Privacy/Terms/Refund) had no actions/views~~ → real pages added; footer links wired.
- ~~Testimonials were hard-coded~~ → now sourced from approved DB reviews (with a curated demo fallback until real ones exist).
- ~~Admin Dashboard widgets were static numbers~~ → now `<a class="stat-card">` links into their related admin sections.

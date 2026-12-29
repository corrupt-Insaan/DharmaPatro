# DharmaPatro — Project Memory / To-Do

> Persistent notes. Update this file as work progresses so tomorrow's session can
> resume instantly without re-reading everything.

## ✅ CHANGED today (2026-10-18) — bug/redirect audit + FIXED binding bug & IDORs

**Audit scope:** whole app (14 controllers, services, Program.cs, all views) for bugs / wrong functions / wrong page redirections. Link cross-check (`asp-action`/`asp-controller` vs controller actions) found only 1 false positive (dynamic vars in `Search/Index.cshtml`); no broken hardcoded hrefs or JS `location.href` redirects. Build clean (0 err / 0 warn).

**🔥 CONFIRMED+FIXED — per-service prices silently discarded (root cause found via empirical test on .NET 10):**
- `ManageServices.cshtml` posted `name="prices[@s.Id]"` (service IDs start at 1). **MVC `int[]` form binding requires contiguous indexes starting at 0** → `prices` bound to an EMPTY array and `SaveServices` fell back to `pandit.BasePrice` for every service. Old E2E note (2026-09-03: "price 1500.00 persisted") was a **false positive** — the test pandit's BasePrice was 1500, masking it.
- Harness proof (throwaway MVC app): `prices[2]=1500&prices[4]=2500` → `int[]` = `[]`; `prices[0]=111&prices[2]=333` → `[111]` (binder stops at first gap); `Dictionary<int,decimal>` binds arbitrary/gapped keys correctly (incl. decimals, 0).
- **Fix:** `PanditDashboardController.SaveServices(int[]? serviceIds, Dictionary<int, decimal>? prices)` — `prices.TryGetValue(id)` fallback `pandit.BasePrice`, negative clamp to 0, IDs validated against `ReligiousServices`, `.Distinct()`. Root `.cs:286`. View field names unchanged (`prices[@s.Id]` now binds to the dictionary).
- **Fix 2 (display):** `PanditDashboardViewModel.ServicePrices` (`Dictionary<int,decimal>`) added; GET `ManageServices` populates it; `ManageServices.cshtml` price input `value` now shows the **saved** price (was ALWAYS `Pandit.BasePrice`).

**🔒 FIXED — IDORs / missing ownership checks:**
- `BookingController.Details` (~line 66): was any-authenticated-user-can-view-any-booking (fetched `userId` but never used). Now: owner OR booking's pandit (`booking.Pandit?.UserId == userId`, `Pandit` is Included by `BookingService.GetByIdAsync`) OR SuperAdmin/Admin, else `Forbid()`.
- `AccountController.EditProfile` POST (~line 263) + `AdminController.EditProfile` POST (~line 1310): both loaded the user from the **posted `vm.Id`** (hidden field) with no check → any logged-in user could edit ANY account (name/phone/address + overwrite profile photo). Now always uses current user's claim id (GET already did).
- `BookingController.UpdateStatus`: was `[Authorize(Roles="Admin,Pandit")]` + no ownership + no status validation → any pandit could set ANY booking to ANY string. Now: roles `SuperAdmin,Admin,Pandit` (SuperAdmin was missing!), status must be in `BookingStatus.All` (400), pandit must own the booking (admin bypass). View `Booking/Details.cshtml` shows the form for `isAdmin` (incl. SuperAdmin) — consistent.
- `BookingService.UpdateStatusAsync`: now rejects statuses not in `BookingStatus.All` (defense in depth). Good reference pattern already existed: `PanditDashboardController.UpdateStatus` (ownership-checked, `BookingStatus.All.Contains`).

**🛠 Testing method (reusable):** throwaway MVC binding harness at `C:\Users\Lenovo\AppData\Local\Temp\opencode\bindtest` — run `dotnet bin\Debug\net10.0\bindtest.dll` (port 5199). Gotchas: NO `[ApiController]` (startup exception "more than one parameter bound from request body"); PS 5.1 `Invoke-WebRequest` fails in NonInteractive mode and hashtable bodies don't send arrays → use `curl.exe -s -X POST -d "serviceIds=2&prices[2]=1500" -H "Content-Type: application/x-www-form-urlencoded" http://localhost:5199/Test/...`.

**⚠️ Build gotcha:** a running `DharmaPatro.exe` (old build, PID was 19632) locks `bin\Debug\net10.0\DharmaPatro.exe` → in-place build fails with MSB3027/MSB3021 copy errors (+retry warnings). Verify by building to a temp output: `dotnet build -o "$env:TEMP\opencode\dpbuild"`. Stop the app before rebuilding in place.

**⏳ OPEN findings from same audit (NOT fixed — candidates for next session):**
1. `Views/Booking/Details.cshtml:12` — non-owner crumb for admin/pandit → `/PanditDashboard/Bookings`; an Admin clicking it lands on `PanditDashboard` → `GetCurrentPandit()` null → `RedirectToAction("Setup")`.
2. `PanditDashboardController` (`[Authorize(Roles="Pandit,SuperAdmin,Admin")]` line 12) — only `Index` redirects admins; `Bookings/Reviews/ManageServices/Setup` reachable by Admin → null pandit → Setup bounce.
3. Admin views show buttons for SuperAdmin-only actions (`Admin/Pandits.cshtml` Approve/Reject/Delete/Message; `Admin/Users.cshtml` `canDelete` uses "Users" permission but `DeleteUser` is SuperAdmin-only) → plain Admin clicks → AccessDenied. Permissions appear display-only (no custom auth handler).
4. `ReviewController.cs:91` — `if (!User.Identity?.IsAuthenticated == true)` inverted logic (dead code under `[Authorize]`).
5. `MessageController.Start` — no role enforcement; `Message/Index.cshtml` uses `_AdminLayout` while `Chat.cshtml` uses public `_Layout`.
6. `HomeController.Subscribe` — `Redirect(returnUrl)` from Referer header (open-redirect risk, mitigated by antiforgery).
7. `BookingController.Create` GET — no `IsApproved` check on pandit; `BookingViewModel.ServiceId` not server-side `[Required]` though UI marks it required.
8. `Views/Pandit/Details.cshtml` — `@if (Model.Reviews.Count > 0)` renders empty block when only unapproved reviews exist.
9. `HomeController.Error` ignores the `?statusCode={0}` passed by `UseStatusCodePagesWithReExecute`; `HomeController.Index` testimonials `Count >= 3 ? real : fallback` discards 1–2 real testimonials (maybe intentional).
10. `_Layout.cshtml:25` — `isAuth && !isAdmin || isInUserMode` precedence OK but sloppy.
11. `SearchController` is class-level `[Authorize]` — public search requires login (may be intentional).

## ✅ CHANGED today (2026-09-06) — premium UI/UX redesign (presentation-only) + landing panel

**Master redesign (UI-only; zero backend/DB/roles/data changes):** upgraded the whole site to a premium presentation layer — landing (glass navbar/hero, gold CTAs, feature/icons cards, featured-festival carousel, testimonial/sacred-text sections) plus every admin panel (27 views, `dp-*` design system: `dp-shell` shell, sidebar, topbar, `dp-table`/`content-card`/`card-title-dp`, stat cards, status badges) and public pages (12 views). One additive backend line: `Program.cs` → `app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")` + premium role/status-aware `Error.cshtml` (405/404/401/403/500). `ContactMessages.cshtml` placeholder quote fixed. Build clean.

- **Functional topbar search (was decorative):** new `SearchController` (`[Authorize]`, `GET Index(string? q)`; management scope = Users/Bookings/ContactMessages; personal scope = own pandit/user bookings+conversations; all roles = pandits/festivals/pujas/mantras), `ViewModels/SearchResultsViewModel.cs`, `Views/Search/Index.cshtml` (`Layout="_AdminLayout"`). Gotchas: `_AdminLayout` has NO `@section Styles` support (throws `InvalidOperationException`) → CSS must be inline; forgetting `Layout="_AdminLayout"` renders in the public layout (and `.dp-result-row` mangled there); DbSet is **`PujaGuides`** not `Pujas`. Breadcrumb map got `["Search"]="Search"`. Verified: `q=shiva` → Festival/Mantra/Puja groups, `q=basanta` → Users+Bookings, `q=confirmed` → booking #4 Confirmed badge, empty `q` → "Search everything" state, anonymous → 302.

- **Landing panel sidebar + dashboard header for signed-in Pandit/User (`_Layout.cshtml`):** anonymous/admin keep the plain navbar; pandit/user get a sticky dashboard-style `.dp-sidebar.lp-sb` reusing `dp-sb-*` classes and the **same header as the pandit panel**. Final sidebar (identical for user & pandit, after several user-driven iterations): pinned **Dashboard** link at top OUTSIDE any group (gold accent, `.dp-sb-link--pinned`, → `/PanditDashboard` or `/UserDashboard`) + one **Explore** group (**Home**, Nepali Calendar, Festivals, Puja Guides, Mantras, About Us, Contact). The old **Main** group was removed for both roles; **Messages/My Profile** were dropped from the landing sidebar because they're managed from the dashboard site (see below). Home landing stays pandit-aware via `showPanditSection` in `Home/Index.cshtml` + `_Hero.cshtml` (hero book-CTA / verified-pandits / booking steps / find-pandit carousel hidden for pandit).

- **Shared topbar partial `_DpTopbar.cshtml` + `ViewModels/TopbarViewModel.cs`:** one header used by BOTH `_AdminLayout` and `_Layout` (hamburger `#dpSidebarToggle`, breadcrumb `Panel / Page`, search, notifications bell, theme toggle, help, logout; pandit logout uses confirm modal incl. "Use as a User"). `_AdminLayout`'s inline header + pandit `#logoutModal` were replaced by the partial (de-duplicated). Landing breadcrumb: `My Account / Home`, `Pandit / Home`, `…/ Festivals` etc. (computed from controller/action).

- **Landing sidebar collapse/mobile = pandit-panel behavior:** footer **Collapse/Expand** button (`#lpSbToggle`, same `.dp-sb-collapse` style/label-swap as `#dpCollapseToggle`); the topbar hamburger toggles collapse on desktop and an **off-canvas drawer with overlay ≤1024px** (CSS+JS mirrored from `dp-shell`). `dp-shell.js` gained the `lpPanel` handlers (`lpIsMobile()` uses 1024px).

- **User dashboard "My Panel" static groups:** outer `My Panel` + inner `Main`/`Explore`/`Account` groups in the `_AdminLayout` user branch got `dp-sb-group-static`; CSS overrides (higher specificity) keep labels/nested always visible even with `collapsed` class or saved localStorage state (`dont hide main/account section`).

- **Messages now managed from dashboard site:** `Message/Index.cshtml` → `Layout="_AdminLayout"` (was default public layout) + `MessageController.Index` sets `ViewBag.AdminActive="Messages"` (breadcrumb + active highlight). `Account/Profile` already used `_AdminLayout`.

- **E2E test recipe (reusable):** User via `/Account/Register`; **Pandit via `/Account/Register?role=Pandit`** — auto-signs-in as Pandit → `/PanditDashboard/PendingApproval` (IsApproved=false, pandit row created; pandit nav/pages work). Always delete the throwaway row(s) after (identity user + AspNetUserRoles + Pandits) with `SET QUOTED_IDENTIFIER ON`. Admin cookie test: antiforgery token must be scraped from the SAME curl response that stored the cookie jar. Scoped `b-***` hashes get injected into Razor tags → regexes must not assume attribute order.

- Build: 0 errors; 4 pre-existing warnings only (CS8604 `UserModeHelper.cs` 10/13, CS8620 `AdminController.cs` ~1102/1106). Dev server currently running on `http://localhost:5223`.
- Accounts/state: `admin@dharmapatro.com`/`Admin@123` (SuperAdmin). `basanta@ww.com` User, `basanta@11.com` Pandit (pandit Id 18, UserId `87fa536d-42a8-4a7b-ad19-ff62be433940`), `basanta@admin.com` Admin — non-admin passwords unknown. DB: 1 booking (Id 4, Confirmed), 1 conversation ("Admin message to basanta"), 9 pandits (1 with UserId), no future-dated festival → `FeaturedFestivals` empty (placeholder tiles).

Keep in mind: `/Admin/Bookings` and `/Admin/Users` list pages still use their own `?year=` + ViewData["SelectedYear"] — unrelated to the dashboard params.

## ✅ CHANGED today (2026-09-05) — SuperAdmin/Admin stay in their own panel only

- **Only Pandit** uses the "Use as a User" mode. SuperAdmin/Admin do NOT get user-site features at all: no booking, no Find-a-Pandit, no My Bookings, no home pandit sections, no Explore/Our Services drawer sections. They work exclusively in the Admin panel.
- `UserModeHelper.CanUseUserFeatures` → true only for `User`; `Pandit` must be in `AsUser` mode; `SuperAdmin`/`Admin` → false.
- `AccountController.UseAsUser` restricted to Pandit only (`if (!User.IsInRole("Pandit")) → Home`).
- `AccountController.Login` POST routes SuperAdmin/Admin straight to `/Admin/Dashboard` after sign-in (role check via `UserManager.FindByEmailAsync`, NOT `User` claims — the cookie isn't parsed into the current request's principal).
- Gating logic in views is back to `(!isAdmin && !isPandit) || isInUserMode` (or with `!isAuth ||` prefixes on detail pages) across `_Navbar`, `_Footer`, `_Hero`, `Home/Index`, `Puja/Details`, `Festival/Details`, `Message/Index`, `Pandit/Details` (canBook), `Account/Profile` (showUserFeatures).
- `_Navbar` drawer for Admin/SuperAdmin = My Account section only (Dashboard / Profile / Messages / Notifications / Logout); Explore + Our Services + My Bookings hidden. Anonymous / User / Pandit-in-user-mode still see full drawer + user features.
- `UseAsUser.cshtml` is pandit-only copy ("Pandit account", "Back to Pandit Dashboard").
- **E2E verified (admin, live):** login → `/Admin/Dashboard`; home shows NO Book-a-Pandit / Find Verified Pandits; `/Booking/Create?panditId=1` → `/Account/AccessDenied`; `/Account/MyBookings` → `/Account/AccessDenied`; drawer has no My Bookings / Use-as-a-User. Anonymous home still shows Book a Pandit. Clean build 0/0.
- **"View Site" links removed (same day):** all "View Site" links were removed for Admin/SuperAdmin — from the site header/footer (briefly added then reverted) AND the pre-existing ones in `_AdminLayout` header (`btn-auth btn-login → Home`) and `_AdminFooter` links ("View Site" item). Admin panel now has no path to browse the public site from its UI.
- **Admin logout button (same day):** added a Logout POST form (`btn-auth btn-login`, → `/Account/Logout`) in the `_AdminLayout` header next to the mobile menu toggle — the admin panel previously had no logout anywhere. E2E verified: button renders, POST → `/`, and `/Admin/Dashboard` afterward redirects to `/Account/Login`.
- **Dashboard chart years made independent (same day):** "Bookings by Month" and "Users by Month" previously shared one `?year=` param, so changing one changed both. Split into separate query params `bookingYear` + `usersYear` (default = current year). `DashboardViewModel.SelectedYear/AvailableYears` → `SelectedBookingYear`/`SelectedUsersYear` + per-widget `Available*Years`; `AdminService.GetDashboardAsync(int? bookingYear, int? usersYear)`; `AdminController.Dashboard(int? bookingYear, int? usersYear)`; each widget's arrows/View-Details/JS (`bookingSelectedYear`/`usersSelectedYear`) use its own year and preserve the other's. E2E verified with `?bookingYear=2025` & `?usersYear=2025`.

Keep in mind: `/Admin/Bookings` and `/Admin/Users` list pages still use their own `?year=` + ViewData["SelectedYear"] — unrelated to the dashboard params.
- **Dashboard user counts (same day):** "Total Users" stat + "Users by Month" chart previously used inconsistent role rules (stat excluded SuperAdmin but included Admin/Pandit; chart counted everyone). Now both count **only the "User" role** — resolved via `_db.Roles` → `userRoleId` + `_db.UserRoles` user-ID set (no nav property needed; `ApplicationUser` has no `Roles` navigation). Avg/mo stays `total/12` per your choice. E2E verified: 4 accounts in DB (Admin/Pandit/SuperAdmin/User) → star shows Total Users=1, chart Sep=1, avg 0.1, prev year 0.
- **Dashboard "Popular Services" → Puja Guide link (same day):** clicking a service used to go to `/Admin/Bookings?service=...`. Now it opens the matching **Puja Guide** in the admin panel. Changed `DashboardViewModel.PopularServices` from `List<KeyValuePair<string,int>>` to `List<PopularServiceItem>` (`Name`, `Count`, `PujaGuideId`); `AdminService` resolves each service to a guide by name — exact match first, else normalized/stripped-name match (paren part removed, e.g. "Griha Pravesh (House Warming)" → guide "Griha Pravesh"); unmatched → falls back to `/Admin/Pujas`. View links to `/Admin/PujaView/{id}`. Verified live; temp booking rows seeded then removed to restore DB baseline.
- **Puja Guide View page + View/Edit buttons (same day):** added `GET /Admin/PujaView/{id}` (`PujaView` action) + `Views/Admin/PujaView.cshtml` (read-only details: image, description, procedure, details sidebar, mantras, samagri) with an **Edit** button → `/Admin/PujaEdit/{id}`. Added a **View** button to each row in `Pujas.cshtml` list. The list's separate **Edit** button was then removed (user: "erase edit button from outside because when we view the puja guides there is edit button") — Edit is reached from the View page only now. Popular Services dashboard links go to `PujaView` first. Note: POST `PujaEdit(PujaGuide)` action must keep `[HttpPost]`; the GET `PujaEdit` and `PujaView` sit above it.
- **Users page search + month/year filter (same day):** `AdminController.Users(int? year, int? month, string? search)` now also filters case-insensitively by **FullName / Email / PhoneNumber**; view (`Views/Admin/Users.cshtml`) got a GET filter form — search text box + Month dropdown (All + Jan–Dec) + Year dropdown (built from User-role registration years, passed via `ViewData["AvailableYears"]`) + Filter button + Clear link (shown when any filter active) + "No users found." empty state. E2E verified: search by email matches, empty search shows message, month=9+search combined works, month=8 → none.
- **Pandits search by name (same day):** `AdminController.Pandits(string? location, int? serviceId, string? search)` filters by `FullName.Contains(term)` (case-insensitive, EF LIKE). Added a "Search by name..." text box (name=search) to **both** the pending and approved tab filter forms in `Views/Admin/Pandits.cshtml`, and the Clear link now also shows when search is active (`selectedSearch` from `ViewData["SelectedSearch"]`; hidden input `tab` preserved). E2E verified: searching "Pand" on approved tab shows the single matched pandit; no-match → count 0 and name hidden.
- **Button labels (same day):** the "Filter" button was renamed to "Search" (magnifying-glass icon) on the Users page and both Pandits tab forms (`Views/Admin/Users.cshtml`, `Views/Admin/Pandits.cshtml`).
- **Bookings control moved to Pandits (same day):** SuperAdmin/Admin are now **view-only** in the Admin Bookings section — removed the status dropdown + Update + Delete forms from `Views/Admin/Bookings.cshtml` (list shows Service/Pandit/User/Date/Status only). Pandits now **control** their own bookings from their dashboard:
  - `PanditDashboardController` gained `Bookings()` (own bookings, `PanditId == current pandit`), `UpdateStatus(id, status)` and `Delete(id)` (both verify ownership; update reuses `BookingService.UpdateStatusAsync` so users get notified). `BookingService` injected into the controller.
  - New `Views/PanditDashboard/Bookings.cshtml` (public site styling, `dp-table` w/ status dropdown Update + Delete per row).
  - "My Bookings" button added to pandit dashboard `Index.cshtml`.
  - E2E: admin list verified live (no Update/Delete). Pandit flow NOT E2E-tested (pandit account `basanta@11.com` password unknown) — pandit record id=18 ↔ booking #4 confirmed via SQL.
- **Bookings admin service search bar (same day):** added a "Search Service" text box to the Admin Bookings page (`Views/Admin/Bookings.cshtml`) filtering by service name. `AdminController.Bookings` service filter changed from exact `== service` to case-insensitive `Contains(...)` (partial match). Search form keeps the active `status` chip via hidden input and shows a Clear link when searching. E2E verified: box renders, "Durga"/"Durga Puja" finds booking #4, combined `status=Confirmed&service=Durga` preserves both (hidden status + search value + highlighted chip), no-match shows "No bookings found.".
- **Booking user shown by name (same day):** admin + pandit booking tables now display the customer's **FullName** (`b.User?.FullName`) instead of Email, falling back to `b.CustomerName` only when no name is set. Verified: booking #4 row shows `basanta` (name), email no longer in the user cell.
- **Clickable booking rows (same day):** admin Bookings table cells are now links — **Service** → `/Admin/PujaView/{guideId}` (guide resolved per service via new `AdminService.FindGuideIdByName(string?, IEnumerable<PujaGuide>)` helper), **Pandit** → `/Pandit/Details/{id}`, **User** → `/Admin/UserProfile/{userId}`. The helper is reusable (exact match → stripped paren match); admin/pandit booking actions build `ViewData["GuideByService"]` map. On the pandit dashboard bookings table, **Service** links to the public `/Puja/Details/{id}` (pandits can't reach admin routes); Customer stays plain text. E2E verified booking #4: service→PujaView/6, pandit→/Pandit/Details/18, user→/Admin/UserProfile/{uid} (200).
- **Festival View + Edit (same day):** added a **View** button to each festival row in `Views/Admin/Festivals.cshtml` (before Edit) → new `AdminController.FestivalView(int id)` (includes `Category` via `Include`) → new `Views/Admin/FestivalView.cshtml` read-only page mirroring the PujaView layout (image, description, history, significance, details sidebar with status/featured/category/dates, rituals, puja procedure, mantras) with a top-right **Edit** button → `/Admin/FestivalEdit/{id}` and a Back to Festivals button. E2E verified: list renders `/Admin/FestivalView/8` View→Edit in order (note: tag helpers render `class` **before** `href`, so regexes must not assume href first), View page 200 with Edit + Back buttons.
- **Festival photo upload (same day):** the right place = the **Add/Edit Festival forms** (`Views/Admin/FestivalCreate.cshtml`, `FestivalEdit.cshtml`) with a **Festival Photo** section at the bottom of each (file input, `enctype="multipart/form-data"`, name="photo", accept jpg/jpeg/png/gif/webp; Edit shows current image preview). `AdminController.FestivalCreate(Festival model, IFormFile? photo)` and `FestivalEdit(Festival model, IFormFile? photo)` save to `wwwroot/images/festivals/festival_{id}{ext}` (replaces the old file), store `/images/festivals/...` in `Festival.Image`, and re-validate ext BEFORE saving. **Gotcha:** `File.Exists`/`File.Delete` in the controller must be `System.IO.File.…` because `File` resolves to the inherited `ControllerBase.File` method. Edit preserves existing `Image` when no new photo is uploaded (`AsNoTracking` fetch). `FestivalDelete` also deletes the file when `Image` starts with `/images/festivals/`. Photos now display as a thumbnail column in `Views/Admin/Festivals.cshtml` and at the top of `Views/Festival/Details.cshtml`. E2E verified end-to-end (upload→list thumb→details→delete removes file too).
- **Menu section on pandit home (same day):** added a **Menu** `content-card` at the top of the right column on the pandit Dashboard (`Views/PanditDashboard/Index.cshtml`) with 4 nav tiles (2×2): My Bookings, Manage Services, Messages, View Public Profile (`/Pandit/Details/{id}`). Removed the duplicate action buttons (Manage Services / My Bookings / Messages) from the left profile card — it now keeps only **Edit Profile**. E2E verified with a thrown-away pandit account (`menutest.pandit@test.com`, registered → SQL-approved → Dashboard shows Menu section + pandit sidebar; `/PanditDashboard/Bookings` renders admin layout; account cleaned up afterwards). **Registration POST:** `Account/Register` fields `FullName, Email, PhoneNumber, Password, ConfirmPassword, Role`; pandit created with IsApproved=false → route to `PanditDashboard/PendingApproval`; PendingApproval already uses `_AdminLayout`.
- **Pandit dashboard now uses the admin UI (same day):** `_AdminLayout` is role-aware — added `isPanditOnly = Pandit && !Admin && !SuperAdmin`. For pandit-only users the layout shows the **"Pandit"** panel label, a pandit sidebar (Dashboard `/PanditDashboard`, My Bookings `/PanditDashboard/Bookings`, Manage Services `/PanditDashboard/ManageServices`, divider, Messages `/Message/Index`, My Profile `/Account/Profile`) and a matching mobile stackbar; admins/SuperAdmins keep the existing admin sidebar unchanged. All pandit dashboard views (`Index`, `Bookings`, `ManageServices`, `Setup`) switched from the public `_Layout` to `Layout = "_AdminLayout"` with `ViewBag.AdminActive` — their `_PageHero` partials and `.container-dp.section-pad` wrappers were removed (admin layout provides its own container; content sits directly in `.admin-content`), and each got an `<h2 class="card-title-dp">` header. `PendingApproval` already used `_AdminLayout` (+`ViewBag.AdminActive="Dashboard"`). Build clean; admin sidebar verified unchanged via admin login. **Pandit view not E2E-tested** (pandit password unknown) — user should check with pandit login.
- **Search bars in Festivals + Puja Guides lists (same day):** `AdminController.Festivals(string? search)` and `Pujas(string? search)` now filter by name (`f.Name.Contains(search)` / `p.Name.Contains(search)`, SQL LIKE = case-insensitive), set `ViewData["SelectedSearch"]`. Both views got a search form (Search box + Search button + Clear link, matching the Users search pattern) and an empty-state row (`No festivals found.` / `No puja guides found.`). E2E verified: filtered counts < unfiltered, search value preserved, no-match shows empty message.
- **Puja Guide photo upload (same day):** mirror of the festival photo feature for Puja Guides — **Puja Guide Photo** section at the bottom of `Views/Admin/PujaEdit.cshtml`/`PujaCreate.cshtml` (replaces the old "Image URL" text field; Edit shows current image preview; `enctype="multipart/form-data"`, name="photo"). `AdminController.PujaCreate`/`PujaEdit` now accept `IFormFile? photo`, save to `wwwroot/images/pujas/puja_{id}{ext}` (replaces old file), store `/images/pujas/...` in `PujaGuide.Image`, validate ext BEFORE saving, and `PujaEdit` preserves existing `Image` when no photo chosen. `PujaDelete` deletes the file when `Image` starts with `/images/pujas/`. E2E verified: edit form has photo section + no Image URL field, upload on id 6 → `/images/pujas/puja_6.jpg` saved + shown in PujaView. **Note:** the E2E test also overwrote guide 6's other fields — restore by copying the seeder's Lakshmi Puja block (guide 6 is a duplicate of seeder guide 2; no dedicated seed block exists for it). DB now: guide 6 = "Lakshmi Puja", Image NULL.
- **E2E file-upload testing (PS 5.1):** `Invoke-WebRequest` has no `-Form`, and manually-built multipart bodies send 400 (Kestrel rejects). Use `System.Net.Http.HttpClient` + `MultipartFormDataContent` (add StringContent fields + ByteArrayContent file with `ContentType` "image/jpeg", name="photo"). Build `Dictionary[string,string]` for FormUrlEncodedContent with explicit `.Add()` calls (PS 5.1 can't cast `@{…}` to the generic dict directly).

Keep in mind: `/Admin/Bookings` and `/Admin/Users` list pages still use their own `?year=` + ViewData["SelectedYear"] — unrelated to the dashboard params.

## Project Facts

- **Project path:** `E:\Project1\WebApplication3\WebApplication3`
- **Solution:** `E:\Project1\WebApplication3\WebApplication3.slnx`
- **Target:** `net10.0` (SDK 10.0.400), **SQL Server** (`(localdb)\mssqllocaldb`)
- **App type:** ASP.NET Core MVC + EF Core 10 + ASP.NET Identity (roles: Admin / Pandit / User) + service-layer (no fat controllers) + ViewModels + async/await + antiforgery + validation + responsive design
- **Root namespace:** `DharmaPatro` (assembly `DharmaPatro`; was renamed from `WebApplication3`)
- **Port currently in use:** `http://localhost:5223`
- **DB name:** `DharmaPatroDb`
- **Admin login:** `admin@dharmapatro.com` / `Admin@123`
- **Design tokens:** maroon `--maroon-800` `#6b1a1a`, gold `--gold-400` `#ffd166`, cream, Playfair Display (headings), Poppins (body), Noto Sans Devanagari — in `wwwroot/css/site.css`

## Naming / Gotchas (IMPORTANT — recall these!)

- The **join entity** Pandit <-> ReligiousService is named **`PanditReligiousService`** and maps to table **`PanditServices`**.
  - It was originally `PanditService`, which **collided** with the service class `DharmaPatro.Services.PanditService`.
  - **Do NOT rename it back** to `PanditService` — that causes widespread `CS0104` ambiguity errors.
- `PujaGuide.Samagri` is a **string** (not a collection). The `PujaSamagri` entity exists but is not displayed/wire-included; `PujaService.GetByIdAsync` must NOT `.Include(p => p.Samagri)`.
- `CalendarService` has BS<->AD conversion tables for years **2000–2099** and `GetCalendarAsync`; it lives in `DharmaPatro.Services` (one prior namespace bug `WebApplication3.ViewModels` was already fixed).

## Dictionary / Layouts

- `_Layout.cshtml` switches `main` class (home vs inner); `_Navbar.cshtml` shows page-nav when not Home; `_Footer.cshtml` maroon footer.
- Admin views override layout with `Layout = "_AdminLayout"` (in `_AdminLayout.cshtml`).
- Shared partials: `_Hero`, `_PageHero`, `_UpcomingFestival`, `_PanditHomeCard`, `_PanditListItem`.
- `_ViewStart.cshtml` sets `Layout = "_Layout"` (default).

## Dashboard / Pages Summary

Models (all under `Models/`): ApplicationUser, Pandit, PanditReligiousService, ReligiousService, Booking (+BookingStatus), Review, Payment, Festival, FestivalCategory, PujaGuide, PujaSamagri, Mantra, MantraCategory, VratKatha, ReligiousArticle, CalendarDate, Tithi, Muhurat, Holiday, Notification, ErrorViewModel.

Services (all under `Services/`): CalendarService, PanchangService, PanditService, BookingService, FestivalService, PujaService, MantraService, NotificationService, AdminService, DbSeeder.

Controllers: Home, Calendar, Festival, Puja, Mantra, Pandit, Booking (`[Authorize]`), Account, PanditDashboard (`[Authorize(Roles="Pandit,Admin")]`), Admin (`[Authorize(Roles="Admin")]`).

Program.cs: DI, Identity roles, auth policies (AdminOnly/PanditOnly/AdminOrPandit), `DbSeeder.SeedAsync(services)` auto-runs on startup via `using(scope){...}`.

## ⭐ FIXED today (2026-09-03) — role-gating 500 bug

- **Bug:** Hitting `/Admin/Dashboard` (or any `[Authorize(Roles=...)]` endpoint) while logged out OR as a non-admin user threw a **500**:
  `System.InvalidOperationException: The default Identity UI layout requires a partial view '_LoginPartial' ...`.
  - Root cause: `AddDefaultIdentity()` wires default Identity Razor Pages, and authorization failure redirected to the default Identity UI login/access-denied pages, which can't render without `/Views/Shared/_LoginPartial`.
  - Note: `/Admin` (bare, no action) returns 404 — that is correct (AdminController has no `Index` action; nav uses `/Admin/Dashboard`).
- **Fix (2 files + 1 new):**
  1. `Program.cs` → `builder.Services.ConfigureApplicationCookie(options => { LoginPath="/Account/Login"; AccessDeniedPath="/Account/AccessDenied"; })` after `AddDefaultTokenProviders()`.
  2. `AccountController.cs` → added `[HttpGet] AccessDenied()` action (before `ForgotPassword`).
  3. New `Views/Account/AccessDenied.cshtml` (maroon 403 page with Go Home / My Account buttons).
- **Verified after fix:** logged-out → `/Account/Login` (200); authenticated non-admin User → `/Account/AccessDenied` (200); same for `/PanditDashboard/*` (User role denied). **Build 0 errors, 0 warnings.**

## ✅ DONE (verified working)
- EF Core 10 packages restored; `dotnet-ef` global tool **10.0.0** installed.
- Migration `InitialCreate` created + applied (`dotnet ef migrations add InitialCreate`, `dotnet ef database update`).
- DB `DharmaPatroDb` created with all tables.
- Seeding confirmed (final counts):
  - Festivals 12, PujaGuides 10, Mantras 10, Pandits 8, PanditServices 35, FestivalCategories 14,
  - CalendarDates 61, Reviews 8, AspNetUsers 1 (admin).
- App runs and serves; homepage HTTP 200 on `http://localhost:5223`.
- Runtime-tested **all public pages** → 200:
  - `/`, `/Home/About`, `/Home/Contact`, `/Calendar`, `/Calendar/Tithi`, `/Calendar/Muhurat`,
  - `/Festival`, `/Puja`, `/Mantra`, `/Pandit`
- Runtime-tested **all detail pages** → 200:
  - `/Festival/Details/{id}`, `/Pandit/Details/{id}`, `/Puja/Details/{id}`, `/Mantra/Details/{id}`
- Runtime-tested **Pandit search filters** → 200:
  - `?ServiceId=1`, `?MinRating=4.5`, `?MaxPrice=1000`, `?AvailableOnly=true`, `?Search=Puja`, `?Location=Kathmandu`
- Runtime-tested **authenticated (admin) pages** → 200 after successful login:
  - `/Account/Profile`, `/Account/MyBookings`, `/Account/Notifications`,
  - `/Booking/Create?panditId=1`,
  - all `/Admin/*` pages (Dashboard, Users, Pandits, Bookings, Festivals, Pujas, Mantras, Reviews, Notifications)

## ✅ E2E POST tests done today (2026-09-03)

All run with a PowerShell script (`WebRequestSession` + antiforgery token extraction + cookie persistence):

- **Register** a normal user → auto-login, `/Account/Profile` 200. (Seeded admin is the only pre-existing user; users must be registered.)
- **Booking POST end-to-end:** login as `User`, GET `/Booking/Create?panditId=1`, POST `PanditId/ServiceId/BookingDate/BookingTime/CustomerName/Phone/Address/Notes` + antiforgery → redirects to `/Booking/Details/{id}`; row verified inserted in DB with `Status=Pending`.
- **Role gating:**
  - Logged-out `/Booking/Create`, `/Account/Profile`, `/Account/MyBookings`, `/Account/Notifications` → redirect to `/Account/Login`.
  - Authenticated `User` on `/Admin/Dashboard` and `/PanditDashboard/Index` → `/Account/AccessDenied`.
  - `Admin` on `/Admin/Dashboard` → 200.
- **Admin CRUD POSTs:** `/Admin/FestivalCreate` and `/Admin/FestivalEdit` → redirect to `/Admin/Festivals`, rows verified in DB.
- **PanditDashboard POSTs:** promoted a test user to Pandit role (insert into `AspNetUserRoles`), POST `/PanditDashboard/Setup` → redirect `/PanditDashboard`; POST `/PanditDashboard/SetStatus` (id=1, status=Confirmed) → booking updated to `Confirmed` in DB.

## ✅ LATER TODAY (2026-09-03) — booking role-gating + removed pandit booking features

**Booking role-gating (User only):**
- `BookingController.Create` (GET + POST) now decorated with `[Authorize(Roles = "User")]`. Admin/Pandit get 302 → `/Account/AccessDenied` when attempting `/Booking/Create?panditId=...`.
- `Pandit/Details` sidebar: "Book This Pandit" button only renders when `IsAuthenticated && !IsInRole("Admin") && !IsInRole("Pandit")`. For Admin/Pandit roles, a note ("Booking is available to registered users only") replaces the button.

**Completely removed pandit booking features (pandit no longer manages bookings):**
- `PanditDashboardController`: removed `Bookings()` + `SetStatus()` actions and the `BookingService` ctor dependency. `Index` no longer queries bookings / computes booking stats / earnings.
- `PanditDashboardViewModel`: removed Total/Pending/Confirmed/CompletedBookings, EstimatedEarnings, RecentBookings (now just Pandit + AllServices + SelectedServiceIds).
- `Views/PanditDashboard/Index.cshtml`: rewritten — now shows profile card + stat cards (Active Services, Experience) + **My Services** badges + **Profile Info**; removed booking stats, Estimated Earnings, Recent Bookings table, and "Manage Bookings" button.
- **Deleted** `Views/PanditDashboard/Bookings.cshtml`.
- `BookingService.CreateAsync`: removed the pandit "New Booking Request" notification (no longer points to deleted `/PanditDashboard/Bookings`); user "Booking Submitted" notification kept.
- Drawer: "My Bookings" link hidden for Admin/Pandit roles; `AccountController.MyBookings` now `[Authorize(Roles="User")]` (Admin/Pandit → AccessDenied).

### E2E verified (2026-09-03)
- User `e2e.user@test.com`: `/Booking/Create?panditId=1` = 200; `/Account/MyBookings` = 200; drawer shows "My Bookings".
- Admin `admin@dharmapatro.com`: `/Booking/Create?panditId=1` = 302 → AccessDenied.
- Pandit `e2e.pandit@test.com`: `/Booking/Create?panditId=1` = 302 → AccessDenied; `/Account/MyBookings` = 302 → AccessDenied; `/PanditDashboard/Index` = 200 (no "Manage Bookings"; shows My Services + Profile Info; drawer has no "My Bookings"); `/PanditDashboard/Bookings` = 404.
- Pandit/Details: User sees "Book This Pandit"; Admin/Pandit see note only.
- Build clean (0 err / 0 warn).

**Full scrub of pandit-booking traces (2026-09-03):**
- Removed dead `BookingService.GetPanditBookingsAsync` method (only caller was the deleted pandit Bookings action). `GetUserBookingsAsync` kept for the User feature.
- Scrub user-facing text: `Views/Home/About.cshtml` now reads "connecting with verified pandits for puja and ritual services" (was "verified Pandit booking services"); `Views/Account/MyBookings.cshtml` subtitle now "puja and ritual bookings" (was "puja and pandit bookings").
- Final project-wide grep for `GetPanditBookings`/`PanditBookings`/`PanditDashboard/Bookings`/`RecentBookings`/`Manage Bookings` → **zero matches** in `.cs`/`.cshtml` (excluding obj/bin).
- Pandit Dashboard views (Index/ManageServices/Setup) confirmed 0 booking references; only remaining "Book" matches on the rendered page are false positives (FA `fa-book-bookmark` Vrat Katha icon, "Facebook" social link).
- E2E: Pandit Dashboard 200; User MyBookings 200 + scrubbed subtitle; Admin Bookings 200; About 200. Build clean.

**Single menu button navbar (ALL links in one menu):**
- `_Navbar` redesigned: brand (left) + one always-visible "Menu" hamburger button (right). Clicking opens a slide-in drawer (`navMenu`) + overlay containing **everything**: account section (Admin Dashboard / Pandit Dashboard, Profile, My Bookings, Messages, Notifications w/ unread badge, Logout) and Explore (Home, Calendar, Festivals, Puja Guides, Mantras, Find Pandit, About, Contact). Signed-out drawer shows Create Account (→ `RegisterChoice`) + Login.
- Removed old inline `.nav-menu`/`.nav-link`/`.nav-auth`/`.btn-auth` top-bar links. Drawer open/close handled in `site.js` (`setDrawer`, Escape/overlay/close button, body scroll lock, focus management) — **no longer** uses Bootstrap Collapse for the main nav.
- Drawer sections (in order): **My Account** (auth only) → **Explore** → **Our Services**. "Our Services" mirrors the footer services: Nepali Calendar, Panchang & Tithi (`Calendar/Tithi`), Puja Booking, Pandit Services, Festival Information, Vrat Katha, Mantras & Stotra. Signed-out drawer ends with Create Account (→ `RegisterChoice`) + Login; signed-in ends with Logout + "Signed in as".
- New CSS: `.nav-toggle` always visible (label+bars), `.nav-drawer`, `.nav-overlay`, `.nav-drawer-head/body/link/section/badge/footer`.

**Responsive table fix:** wrapped the `dp-table` in all 11 previously-unwrapped views with `<div class="table-responsive">` (Account\MyBookings, Admin\{Bookings,Festivals,Mantras,Pandits,Pujas,Reviews,Users}, Pandit\Details, PanditDashboard\{Bookings,Index}). Added `.table-responsive > .dp-table { min-width:560-640px }` so wide tables scroll instead of overflowing on phones.

**Admin mobile nav:** `_AdminLayout` header now has a Menu toggle (`adminNavToggle`) + a `.admin-stackbar` quick-nav bar (Dashboard/Pandits/Bookings/Users) that toggles open on ≤767px; `.admin-nav-toggle` hidden on desktop, shown ≤1024px. Existing stacked sidebar still works below 1024px.

### E2E verified (2026-09-03)
- Logged-out homepage: single toggle + drawer + overlay; Login, RegisterChoice, Calendar inside drawer; no old inline `.nav-link` or top-bar Login button.
- Logged-in (Admin): Admin Dashboard, Profile, My Bookings, Messages (`/Message`), Notifications, Logout all present in drawer + "Signed in as".
- Logged-in (Pandit): Pandit Dashboard + Messages in drawer, single toggle present.
- Admin pages 200 with `table-responsive` wrapper: Bookings, Pandits, Users, Pujas, Mantras, Reviews, Festivals. Admin nav toggle + stackbar present.
- Source files all have exactly one table wrapped (verified MyBookings, PanditDashboard{Bookings,Index}, Pandit\Details).
- Build clean (0 err / 0 warn). NOTE: wrap uses PowerShell `Set-Content` — files remain UTF-8 no-BOM, 0 replacement chars (verified), but keep an eye if a file had Devanagari.

## ✅ LATER TODAY (2026-09-03) — role-based registration (Pandit vs User) before login

New pre-login registration flow so pandits and users register separately:

- `/Account/RegisterChoice` — landing page with two cards (`Register as User` / `Register as Pandit`) linking to `/Account/Register?role=User|Pandit`.
- `AccountController.Register(string? role)` — GET accepts `?role=`; POST assigns the chosen role (`User` default, or `Pandit`) AND creates a `Pandit` record (with location/district/province/experience/specializations/languages/basePrice/biography) when role = Pandit.
- `RegisterViewModel` gained `Role` + pandit-specific fields.
- `Views/Account/Register.cshtml` conditionally shows the "Pandit Details" section only when `Role == "Pandit"`; hidden `Role` input posts it back.
- `Views/Account/Login.cshtml` "Create Account" button now → `/Account/RegisterChoice`.

### E2E verified (2026-09-03)
- `/Account/RegisterChoice` → 200, both cards render.
- `/Account/Register?role=User` → 200, only user fields (Biography hidden, Role=Pandit hidden).
- `/Account/Register?role=Pandit` → 200, all pandit fields present + hidden Role=Pandit.
- User POST → 302; DB: `e2e.user@test.com` has role **User**, no Pandit row.
- Pandit POST → 302; DB: `e2e.pandit@test.com` has role **Pandit** + `Pandits` row (Id 14, Kathmandu, BasePrice 2000, linked UserId).

## ✅ LATER TODAY (2026-09-03) — full role panels built out (all E2E verified)

All three role panels (Admin / Pandit / User) filled in. Build clean 0 err / 0 warn. **DB migration `MessagingSystem`** added + applied (adds `Conversations` + `Messages` tables; temp migration created then removed — final list is `InitialCreate` + `MessagingSystem`).

**User / Account:**
- `ResetPassword` (GET/POST) + `ResetPasswordConfirmation`, `EditProfile`, `ChangePassword` on `AccountController`; views + `Profile.cshtml` buttons + `TempData` confirmations.
- Review system: `ReviewController.Submit` (one review per user+pandit, pending approval); review form on `Views/Pandit/Details.cshtml`.
- Booking cancel: `BookingController.Cancel` (owner or Admin/Pandit); buttons in `MyBookings` + `Booking/Details`.

**Admin (all new CRUD):**
- `Bookings`: filters by status + `SetBookingStatus` POST + `BookingDelete` POST + rewritten view.
- `Users`: `UserRoleViewModel` list + `UserRoles` POST (add/remove roles, protects self-Admin removal) + rewritten view.
- Puja/Mantra CRUD: `PujaCreate/PujaEdit/PujaToggle/PujaDelete` + `MantraCreate/MantraEdit/MantraToggle/MantraDelete` + views.
- **Notification broadcast:** `NotificationCompose` GET + `SendNotification` POST (specific user OR `all` broadcast) + `NotificationDelete` POST; rewritten Notifications view.

**Pandit (dashboard rewritten to view model):**
- `Index` now returns `PanditDashboardViewModel` (stats cards: total/pending/confirmed/completed, estimated earnings, recent bookings + services).
- `ManageServices` GET + `SaveServices` POST (removes all then re-adds `PanditReligiousService` rows from `serviceIds[]` / `prices[<serviceId>]`).
- Views: rewritten `Index.cshtml`, new `ManageServices.cshtml`.

**Messaging (new feature):**
- Models `Conversation` + `Message`; `Conversations`/`Messages` DbSets + fluent config (cascade deletes; `Messages.SenderUser` restrict).
- `MessageController` (`[Authorize]`): `Index` (list convos as user or pandit), `Chat/{id}` (marks incoming read), `Send` POST, `Start` POST (create/find user↔pandit conversation).
- Views: `Message/Index.cshtml`, `Message/Chat.cshtml`; "Message" button on Pandit/Details; "Messages" in Profile + PanditDashboard.

### E2E results (final, 2026-09-03)
- Admin pages 200: `/Admin/NotificationCompose`, `/Admin/Notifications`, `/Admin/Bookings`, `/Admin/Users`, `/Admin/Pujas`, `/Admin/Mantras`.
- `SendNotification` POST (broadcast `all`) → 302, message appears in Admin/Notifications: **True**.
- Messaging (fresh reg user): `/Message/Start` (panditId=13) → 302 to `/Message/Chat/1`; `/Message/Send` → 302; `/Message/Index` shows conversation: **True**; `/Message/Chat/1` shows message: **True**.
- Pandit (new role-promoted user, pandit id 13): `/PanditDashboard/Setup` → 302; `/PanditDashboard/ManageServices` → 200; `/PanditDashboard/SaveServices` (serviceIds=1, prices[1]=1500) → 302; `/PanditDashboard/Index` → 200. Service persisted in `PanditServices` (price 1500.00 for ReligiousServiceId 1).

### E2E gotchas (recall)
- Antiforgery tokens contain `+`/`=`/`/` — URL-encode with `EscapeDataString` when building POST bodies.
- `sqlcmd` needs `-I` (QUOTED_IDENTIFIER ON) to DELETE from Identity tables (`AspNetUsers`).
- Pandit-services table name is `PanditServices` (mapped via `ToTable`).
- `Register` only assigns `User` role — to make a test user a pandit, use `/Admin/UserRoles` (or direct `AspNetUserRoles` insert).


## Buddy/commit-support note

- **PowerShell gotcha:** `.ps1` must be run with `powershell -ExecutionPolicy Bypass -File ...`. The auth test uses `Microsoft.PowerShell.Commands.WebRequestSession` + antiforgery token extraction.

## ⏳ TODO — for TOMORROW

**2026-09-03 NEW FEATURE — "Use as a User" mode switch (Pandit/Admin can act as a User):**
- A pandit (or admin) stays in their own dashboard mode by default (NO user booking features). From the nav drawer "My Account" section, they see a **"Use as a User"** link. Clicking it enters **User mode** — only then do they get User advantages (booking a pandit, My Bookings, Find-a-Pandit links). Clicking "Back to Pandit/Admin" returns them.
- **Implementation:** session flag `Session["AsUser"]=1`.
  - `Program.cs`: added `AddDistributedMemoryCache()` + `AddSession()` (30-min idle, HttpOnly cookie) and `app.UseSession()`.
  - New `Services/UserModeHelper.cs` static: `EnterUserMode`, `ExitUserMode`, `IsInUserMode`, and `CanUseUserFeatures(user, ctx)` = `User.IsInRole("User") || ((Pandit||Admin) && session AsUser==1)`.
  - `AccountController`: `UseAsUser()` + `ExitUserMode()` actions; `MyBookings` changed from `[Authorize(Roles="User")]` to manual `CanUseUserFeatures` check (redirect AccessDenied when not).
  - `BookingController.Create` (GET+POST): removed `[Authorize(Roles="User")]`, added `CanUseUserFeatures` manual check (redirect AccessDenied when not).
  - New `Views/Account/UseAsUser.cshtml` landing page ("You are now using as a user" with Find a Pandit / My Bookings / Profile / Messages + Back to Pandit/Admin button).
  - Nav (`_Navbar`) + footer (`_Footer`) now restore the "Find a Pandit"/"Puja Booking"/"Pandit Services" links when `isInUserMode` (= `Context.Session.GetInt32("AsUser")==1`). Same for Home (`showPanditSection`), `_Hero`, `Puja/Details`, `Festival/Details`, `Message/Index`, and `Pandit/Details` "Book This Pandit" button (`canBook = isAuth && ((!Admin&&!Pandit)||isInUserMode)`).
- E2E verified (pandit e2e.pandit@test.com): pandit mode = "Use as a User" shown, no Find-a-Pandit/My Bookings, Booking/Create→AccessDenied. Click UseAsUser → 200 page, Booking/Create 200 (form), MyBookings 200, home shows Find-a-Pandit + hero "Book a Pandit" + 4 Book Now + "Back to Pandit". ExitUserMode → /PanditDashboard, Find-a-Pandit gone, Booking/Create→AccessDenied again. Clean build (0/0).
- NOTE: server restart clears session if in-memory. The dist cache is memory-based, so switching apps loses user-mode; acceptable for dev.

**2026-09-03 CHANGE — hide "Find a Pandit" sections on content detail pages for pandit/admin:**
- `Views/Puja/Details.cshtml` ("read guide" page): the trailing "Need a Pandit?" card + "Find a Pandit" button is now `@if (showPanditSection)` (hidden for pandit/admin). Injected SignInManager; `showPanditSection = !isAuth || (!Admin && !Pandit)` so anonymous + User still see it.
- `Views/Festival/Details.cshtml`: the "Plan This Celebration" card + "Find a Pandit" button gated the same way.
- `Views/Message/Index.cshtml`: empty-state card — for non-pandit/admin shows "Find a Pandit" button + "When you book a pandit..." text; for pandit/admin shows "Start a conversation with devotees who request your services." (no find/booking link). `showPanditSection = isAuth && !Admin && !Pandit`.
- E2E verified on Puja guide id 6 + Festival detail: PANDIT sees 0 "Find a Pandit"/0 "Need a Pandit?"/"0 Plan This Celebration"; USER sees them (Puja: 2 Find a Pandit, 1 Need a Pandit; Festival: 1). Clean build (0/0).

**2026-09-03 CHANGE — remove the hero "Book a Pandit" CTA + pandit text from Home for pandit/admin:**
- `Views/Shared/_Hero.cshtml` (shares `HomeViewModel` as model) now injects `SignInManager` and computes `showPanditSection = !isAdmin && !isPandit`.
- The "Book a Pandit" `.cta-secondary` button is now `@if (showPanditSection)` — hidden for pandit/admin. The "Explore Calendar" button always shows.
- The hero description text is now conditional: users see "connect with trusted Pandits online", pandit/admin see "and deepen your spiritual practice." (no "Pandit" word).
- E2E verified as pandit on home: 0 "Book a Pandit", 0 "Book Now", no "Pandits online" text, "Explore Calendar" still present. User still sees "Book a Pandit" (1), "Pandits online", and 4 "Book Now". Clean build (0/0).
- NOTE: only literal "pandit" text left on pandit home = "Pandit Dashboard" nav link (their own dashboard) + a static testimonial quote ("...Booked a pandit for our Griha Pravesh..."), which is a user quote, not an interactive booking element.

**2026-09-03 CHANGE — hide pandit-booking frontend from the HOME page for pandit/admin viewers:**
- `Views/Home/Index.cshtml` now injects `SignInManager` and computes `showPanditSection = !isAdmin && !isPandit`.
- Gated behind `@if (showPanditSection)`: the two feature cards "Verified Pandits" + "Easy Booking", the "How It Works" steps 02 "Select Verified Pandit" + 03 "Book and Celebrate", the "Find a Pandit" button, AND the entire "Find Verified Pandits" section (heading + Explore All link + carousel with Book Now `_PanditHomeCard`s).
- E2E verified as pandit on home: 0 "Book Now", no "Find Verified Pandits", no "Find a Pandit", no "Verified Pandits"/"Easy Booking" cards, no "Select Verified Pandit" step, no footer "Find Pandit", no "Puja Booking"/"Pandit Services". User still sees all of them (4 Book Now, section, steps). Clean build (0/0).
- Combined with prior navbar/footer gating, a logged-in pandit now sees NO path to find/book other pandits anywhere (nav, footer, home, dashboard); the User/anonymous site is untouched.

**2026-09-03 CHANGE — hide pandit discovery/booking links for pandit & admin users (site-wide nav/footer):**
- `_Navbar.cshtml` drawer: "Find a Pandit" (Explore section) and "Puja Booking" + "Pandit Services" (Our Services section) are now wrapped in `@if (!isAdmin && !isPandit)`, so a logged-in pandit (and admin) no longer sees links that lead to booking/finding other pandits. Also "My Bookings" was already gated to `!isAdmin && !isPandit` (User only).
- `_Footer.cshtml`: added `@inject SignInManager` + `isAuth/isPandit/isAdmin` vars at top; gated "Find Pandit" (Quick Links) and "Puja Booking" + "Pandit Services" (Our Services) with the same `@if (!isAdmin && !isPandit)`.
- Public site unchanged for **Users / anonymous**: they still see Find-a-Pandit, Puja Booking, Pandit Services, My Bookings, and the Home pandit section — the User booking feature is intact.
- E2E verified: pandit drawer+footer show NONE of Find a Pandit / Find Pandit / Puja Booking / Pandit Services / My Bookings (only "Pandit Dashboard"); user sees all of them. Clean build (0/0).

**2026-09-03 CHANGE — pandit profile collected only AFTER login (not at registration):**
- `Views/Account/Register.cshtml`: removed the entire pandit-details section (Location/District/Province/Experience/Specializations/Languages/BasePrice/Biography) from the registration form. A pandit now registers with only the basic account fields (FullName/Email/Phone/Password), same as a User. For the Pandit role, a small info alert shows: "After registering, complete your pandit profile (location, services, price, biography) from your dashboard."
- `AccountController.Register` POST: the created `Pandit` record now only carries FullName/Email/Phone (no location/price/etc.). After sign-in, a newly-registered pandit is redirected to `RedirectToAction("Setup", "PanditDashboard")` (was `RedirectToLocal(model.ReturnUrl)`). Non-pandits still go to ReturnUrl/Home.
- The pandit profile fields remain fully collected on the dashboard **`/PanditDashboard/Setup`** page (post-login), which is the only place they appear now. `Setup` POST updates the existing record (existing != null branch) since registration already created the bare `Pandit` row.
- E2E verified: Register?role=Pandit shows NO Location/BasePrice/Biography fields + notice; POST → 302 `/PanditDashboard/Setup`; Setup page shows all fields + Save Profile; saving → dashboard shows saved data (Kathmandu, NPR 2,000). Clean build (0/0). Test users cleaned from DB.

Almost everything is now DONE. Static HTML spot-check of layout classes done (2026-09-03):

- **Home** (`/`): `<nav class="navbar navbar-expand-lg navbar-dp">` (no `page-nav`), `<main class="main-content home-page">`, transparent `hero-header` + `hero-overlay`, Bootstrap `collapse navbar-collapse` + `data-bs-toggle="collapse"` + `data-bs-target="#navMenu"`, `site-footer` with footer-grid/bottom-footer.
- **Inner pages** (`/Festival`, `/Booking/Create`): navbar gets extra `page-nav` class (`navbar-dp page-nav`), `<main class="main-content inner-page">`, hero is `page-hero` (not the transparent overlay). ✓ matches documented `_Layout` switch + `_Navbar` page-nav.
- **Admin** (`/Admin/Dashboard`, authenticated): renders `_AdminLayout` → `admin-layout`, `admin-sidebar`, `admin-nav`. Status 200.

Remaining (true visual fidelity only confirmable in an actual browser — CSS rendering/transparency on screen):
1. **Manual browser check** of navbar-over-hero transparency, back-to-top, collapse animation, footer lines — optional, cosmetic.
2. **Cleanup:** E2E test left behind → test users, a "Test Pandit" (unverified), 3 bookings (id 1 Confirmed, 2/3 Pending), and an "E2E Edited Festival" row. Delete if clean slate wanted.
   - One-liner to remove E2E artifacts: `DELETE FROM Notifications; DELETE FROM Reviews WHERE PanditId IN (SELECT Id FROM Pandits WHERE UserId IN (SELECT Id FROM AspNetUsers WHERE Email LIKE '%@test.com' OR Email LIKE '%@t.com')); DELETE FROM PanditServices WHERE PanditId IN (SELECT Id FROM Pandits WHERE UserId IN (SELECT Id FROM AspNetUsers WHERE Email LIKE '%@test.com' OR Email LIKE '%@t.com')); DELETE FROM Bookings WHERE UserId IN (SELECT Id FROM AspNetUsers WHERE Email LIKE '%@test.com' OR Email LIKE '%@t.com'); DELETE FROM Pandits WHERE UserId IN (SELECT Id FROM AspNetUsers WHERE Email LIKE '%@test.com' OR Email LIKE '%@t.com'); DELETE FROM AspNetUsers WHERE Email LIKE '%@test.com' OR Email LIKE '%@t.com'; DELETE FROM Festivals WHERE Name LIKE 'E2E%';`
3. Stop the dev server (`dotnet run`) when done.

## Commands Cheat-Sheet

```powershell
# Build
dotnet build

# Create / apply migration
dotnet ef migrations add <Name>
dotnet ef database update

# Run (blocks; run in background for seeding)
dotnet run --no-build

# DB inspection
sqlcmd -S "(localdb)\mssqllocaldb" -d DharmaPatroDb -Q "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES;"
```

## Last Working State

- Built (0 err / 0 warn) & seeded verified: home + list + detail + search + admin pages 200.
- **Today (2026-09-03):** fixed the 500 role-gating bug, then built out **all three role panels** (User / Admin / Pandit) — account & password mgmt, reviews, booking cancel, admin Bookings/Users/Puja/Mantra CRUD, admin notification broadcast, pandit dashboard (stats + ManageServices), a full **messaging system** (Conversation/Message + migration), **role-based registration** (RegisterChoice + separate Pandit/User forms), **responsive fixes** (tables wrapped in `table-responsive`, admin mobile nav), a **single-menu navbar** (everything in one always-visible Menu button/drawer), **booking role-gating** (Booking = User only; Admin/Pandit blocked), **removed all pandit booking features** (pandit dashboard no longer manages bookings — bookings/earnings/recent-bookings/set-status gone, bookings page deleted, pandit booking notification removed), **moved pandit profile collection to after-login** (registration is account-only; pandit completes profile at `/PanditDashboard/Setup` right after registering), **hid all pandit-booking frontend from the pandit's view** (nav/footer/home/hero/Puja/Festival/Message/Pandit-details buttons hidden for pandit/admin), AND added a **"Use as a User" mode switch** (pandit/admin can session-toggle into User mode to book & use My Bookings, then switch back). All E2E-verified via HTTP (see sections above).
- Dev server: currently **running** on `http://localhost:5223`. New E2E test data left in DB (users `reg.e2e@…` / `pandit.e2e@…` and `e2e.user@test.com` / `e2e.pandit@test.com`, pandit ids 13 and 14, conversation 1, a broadcast notification "E2E Test Broadcast").
- Remaining/optional: real-browser visual confirmation, E2E test-data cleanup (see cleanup one-liner above + new `.e2e@` users), stop dev server when done.

## UI Polish Pass (2026-09-03) — `wwwroot/css/site.css` + `wwwroot/js/site.js`

Audited the whole site UI/responsiveness. The design system (custom `container-dp`, `btn-dp-*`, cards, grids, responsive breakpoints) was already strong, so this pass added targeted professional/smooth/responsive fixes rather than rewrites:

- **`btn-sm` bug fixed (wide impact):** `.btn-dp-primary/_gold/_outline` aren't Bootstrap `.btn`, so `btn-sm` was a **no-op** — ~44 `btn-dp-* btn-sm` spots (admin actions, calendar nav, list pages, pandit cards, home guide buttons) rendered at full size. Added real `.btn-dp-*.btn-sm` variants (`padding:7px 14px;font-size:0.82rem`).
- **Anchor overlap fix:** added `scroll-margin-top:96px` to `#features`, `#find-pandit`, `#puja-guides`, `#festivals` (and `[id^="section-"]`/`[id^="tab-"]`) so smooth-scroll links don't hide content under the sticky/fixed navbar.
- **Accessibility:** global `:focus-visible` gold outline for keyboard/pointer nav (buttons, links, inputs) — the site previously had hover-only focus feedback.
- **Reduced-motion support:** `@media (prefers-reduced-motion: reduce)` disables `scroll-behavior` + all animations/transitions.
- **Home feature-grid balance:** when pandit section is hidden (pandit/admin non-user-mode), only 2 feature cards render; new `.feature-grid--min` (`auto-fit, minmax(240px,1fr)`, max-width 860px, centered) prevents the 2 cards from stretching awkwardly across the 4-col grid. Applied conditionally in `Views/Home/Index.cshtml` via `@(showPanditSection ? "" : "feature-grid--min")`.
- **JS fade-in hardening** (`site.js`): skip animation for `prefers-reduced-motion`; immediately reveal cards already in/above the viewport (removes observer edge-case hang where content could stay invisible); 2.5s safety-net reveal for anything still at `opacity:0`.
- **Admin mobile nav smoothness:** `admin-stackbar.open` now uses a `stackbarIn` keyframe (fade + slide) instead of abrupt `display` snap.

Verified: clean build (0 errors), dev server running, `/`, `/Calendar`, `/css/site.css` (55KB), `/js/site.js` (5KB) all HTTP 200; anonymous home renders standard `feature-grid` (modifier correctly absent).

### Logout fix (2026-09-03)
- Report: clicking Log Out in the nav drawer showed "This page is not working".
- HTTP E2E proved logout already worked (POST `/Account/Logout` → 200 → redirect Home); server healthy; no `preventDefault` in site.js blocking submit. So the browser symptom was most likely a stale cached page/CSS (note `asp-append-version` auto-busts site.css/site.js caches on next load).
- Hardened `AccountController.Logout()` (AccountController.cs): now (1) `HttpContext.Session.Remove("AsUser")` so a pandit/admin's **"Use as a User" mode can't leak into the next login** in the same browser, and (2) `SignOutAsync()` wrapped in try/catch so logout can never surface a 500/error page — always redirects to Home.
- Verification: login as pandit → enter User mode → Logout returned 200 → redirected Home → anonymous "Create Account" shown (no user-mode leak). Build clean (0 errors); server running on `http://localhost:5223`.

## ✅ TODAY (2026-09-04) — wired the remaining frontend stubs + linked Admin dashboard widgets

**Migration added**: `ContactAndNewsletter` (adds `ContactMessages` + `Newsletters` tables). Applied. Final migrations list = `InitialCreate`, `MessagingSystem`, `ContactAndNewsletter`.

**1. Contact form backend (was a no-op POST):**
- New models `ContactMessage` (Name/Email/Message/IsRead/CreatedAt) + DbSet.
- New `ContactMessageViewModel` for form binding + validation.
- `HomeController.Contact` GET now returns `View(new ContactMessageViewModel())`; added `[HttpPost] Contact(ContactMessageViewModel)` with `[ValidateAntiForgeryToken]` → saves row → `TempData["ContactSent"]` → redirects back to Contact showing a success alert.
- `Views/Home/Contact.cshtml` rewritten: model-bound `asp-for` fields, validation summary, success alert (`@if (TempData["ContactSent"] is bool sent && sent)`), `_ValidationScriptsPartial`.
- **Admin can view/manage** them: `/Admin/ContactMessages` (list, mark read/unread, delete).

**2. Newsletter subscribe (was `onsubmit="preventDefault()"` no-op):**
- New model `Newsletter` (Email/IsActive/SubscribedAt) + DbSet.
- `HomeController.Subscribe(string email)` POST: trims, inserts if new (or re-activates if existing) → `TempData["NewsletterSuccess"]` / `NewsletterInfo` / `NewsletterError` → redirects back to the referring page.
  - **Bug found & fixed:** `Redirect(Request.Headers["Referer"].ToString() ?? "/")` threw 500 when no Referer header (client sent none) because `StringValues.ToString()` returns `""` (not null), so `?? "/"` never fired → `Redirect("")` → `ArgumentException`. Fixed with an explicit `string.IsNullOrEmpty` → `/` fallback.
- `_Footer.cshtml` newsletter form now `method=post asp-controller="Home" asp-action="Subscribe"` (removed `preventDefault`); shows success/info/error messages via new `.newsletter-msg` (+ `--success`/`--error`) CSS.
- **Admin can view/manage** them: `/Admin/Newsletters` (list, activate/deactivate, delete).

**3. Legal pages (were `href="#"` placeholders + boilerplate Privacy):**
- `HomeController.Privacy()` (kept), added `Terms()` + `Refund()` actions.
- Rewrote `Views/Home/Privacy.cshtml` (real privacy policy content), added `Views/Home/Terms.cshtml` (Terms of Service) and `Views/Home/Refund.cshtml` (Refund Policy) — all styled with `_PageHero` + `content-card` like the About page.
- `_Footer.cshtml` bottom links now point to `asp-action="Privacy|Terms|Refund"` (no longer `#`).

**4. Testimonials wired to real approved DB reviews:**
- New `TestimonialViewModel` (Name/Initials/Location/Rating/Comment); added `Testimonials` list to `HomeViewModel`.
- `HomeController.Index` now loads up to 6 approved reviews (`IsApproved && Rating>=4`) that have a real user FullName (joins User for name/address), computes initials.
  - Fallback: if <3 such DB reviews exist, shows a curated 3-item demo list (so the section is never empty pre-production). Once users submit and admins approve real reviews, those appear automatically.
- `Views/Home/Index.cshtml` testimonials section now loops `Model.Testimonials` (avatar initials, star rating, name/location/comment) and the whole section hides if no testimonials.

**5. Admin Dashboard widgets now link to their sections (was static numbers):**
- `Views/Admin/Dashboard.cshtml`: all 8 stat cards changed from `<div class="stat-card">` to `<a class="stat-card" href="...">`:
  - Total Users → `/Admin/Users` · Total Pandits → `/Admin/Pandits` · Total Bookings → `/Admin/Bookings`
  - Completed → `/Admin/Bookings?status=Completed` · Pending → `/Admin/Bookings?status=Pending` · Confirmed → `/Admin/Bookings?status=Confirmed`
  - Festivals → `/Admin/Festivals` · Mantras → `/Admin/Mantras`
- `wwwroot/css/site.css`: added `a.stat-card { text-decoration:none; color:inherit; transition... }` and `a.stat-card:hover { transform:translateY(-3px); box-shadow:var(--shadow-md); border-color:var(--gold-400); }` so the linked widgets keep the card look but raise on hover like other clickable cards.

**DB cleaned to baseline** (removed all E2E/test leftover data):
- Deleted ~13 test users (`flowX@test.com`, `test.userX@test.com`, `@t.com`, `e2e.*`, `reg.e2e`, `basanta@m.com`) + their dependent rows (pandits 9/13/14/15/16/17, PanditServices, bookings 1-3, reviews, notifications, conversation 1 + message), the 4 leftover test notifications (New Booking Request x3 + "E2E Test Broadcast"), and "E2E Edited Festival".
- Verified baseline: **12 festivals, 8 reviews, 0 bookings, 8 pandits, 35 PanditServices, 0 notifications, 0 conversations, 1 user (admin only)**.

### E2E verified (2026-09-04)
- Public pages 200: `/`, `/Home/Contact`, `/Home/Privacy`, `/Home/Terms`, `/Home/Refund`, `/Home/About`.
- Home renders testimonials section (fallback demo entries present since no approved DB reviews with user names yet); footer Privacy/Terms/Refund links render with correct hrefs.
- Contact POST: GET Contact extracts antiforgery → POST Name/Email/Message → **302 → /Home/Contact**, row inserted in `ContactMessages` (verified in DB).
- Newsletter POST: fresh email → 302 → `/` fallback (no `-MaximumRedirection`), row inserted in `Newsletters`; duplicate email → 302, NOT re-inserted (still 1 row, verified). (No Referer header in the test client → exercises the empty-referer fallback path.) 
- Admin login → `/Admin/Dashboard` 200; all 8 stat cards render as `<a class="stat-card">` with correct hrefs; status-filtered `/Admin/Bookings?status=Pending|Confirmed|Completed|All` all 200.
- Build clean: 0 errors, 2 pre-existing nullable warnings in `Services/UserModeHelper.cs` only.

### Still pending (low/optional, from PROJECT_STATUS.md)
- `Payment`, `PujaSamagri`, `ReligiousArticle`, `VratKatha` models exist in DB but have 0 UI/controller usage — decide to build surfaces or remove from schema.
- Social links (`_Footer`) still `href="#"` placeholders.
- Admin dashboard charts are hand-built CSS bars (not a chart library).
- Home "Reminder Ad" is a static banner.
- Footer "Religious Articles"/"Vrat Katha" links still point to `/Mantra/Index` (redirect, not dedicated pages).
- Dev server currently **stopped** (stopped after E2E).

---

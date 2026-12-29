# DharmaPatro — Everything Done Until Today

> Complete record of all work completed **up to and including 2026-09-04**.
> Project root: `E:\Project1\WebApplication3` · App: `WebApplication3/` · App URL: `http://localhost:5223`

---

## 1. Project Foundation

- **Created** the ASP.NET Core MVC application (**net10.0**), SQL Server on LocalDB.
- **Renamed** namespace/assembly/root from `WebApplication3` → **`DharmaPatro`**.
- **Installed** EF Core 10 + `dotnet-ef` 10.0.0 tool.
- **Configured** `Program.cs`: MVC + Razor Pages, EF Core DbContext, Identity with roles (Admin/Pandit/User), auth policies, cookie auth → own login/access-denied pages, session, DI services, and auto-seeding.

## 2. Database & Data Layer

- **Created the EF Core schema** (migration `InitialCreate`), all 22 tables.
- **Added `MessagingSystem` migration** (Conversations + Messages) for the messaging feature.
- **`ApplicationDbContext`** with fluent config (table mappings, cascade deletes, `PanditServices` join-table mapping).
- **Baseline seeding** (`DbSeeder`): Festivals 12, Puja Guides 10, Mantras 10, Pandits 8, Pandit Services 35, Festival Categories 14, Calendar Dates 61, Reviews 8, Admin user.
- **Join-entity naming fix:** `PanditService` → **`PanditReligiousService`** (CS0104 collision with the service class), mapped to table `PanditServices`.

## 3. Public Site (visitor/user facing) — built

- **Home** dashboard: hero, feature cards, How It Works, Today (Tithi/Panchang/Muhurat), Muhurat, Reminders, Find Verified Pandits carousel, Puja Guides, Festivals & Culture grid, Mantra Library, Testimonials.
- **Calendar** — monthly BS/AD grid with tithi/festival/holiday cells + prev/today/next.
- **Panchang & Tithi** (`/Calendar/Tithi`), **Muhurat** (`/Calendar/Muhurat`).
- **Festivals** — list (category filter + search) + details.
- **Puja Guides** — list (search) + details.
- **Mantras / Vrat Katha** — list (search + category) + details.
- **Find a Pandit** — filter/search by service, rating, price, availability, location, search; + details page with reviews.
- **About / Contact / Privacy / Error** pages.
- **Search** on Festival / Puja / Mantra / Pandit listing pages.

## 4. Authentication & Accounts — built

- **RegisterChoice** (User vs Pandit), **Register** (role-aware), **Login**, **Logout**, **Forgot / Reset / Change Password**.
- **Profile** (view + edit), **Notifications**, **My Bookings**.
- **Pandit registration flow**: Pandit profile is completed **after** registration at `/PanditDashboard/Setup` (registration is account-only; bare Pandit created → redirected to Setup).

## 5. Role Panels — built (all E2E verified)

### User / Member
- Create puja/ritual **bookings** (service/date/time/contact), view & **cancel** own bookings.
- Submit **reviews** on pandits (pending approval).
- **Notifications**, **Messages** with pandits.

### Pandit (Pandit Dashboard)
- **Setup** profile; **Manage Services** (add services + set prices, saved via `SaveServices`).
- Dashboard (profile card + services stats), **Messages**.

### Admin (Admin Panel)
- **Dashboard** (stats), **Users** + role management (protects self-Admin removal), **Pandits** (verify/availability), **Bookings** (status + delete), **Festivals / Pujas / Mantras CRUD** (create/edit/toggle/delete), **Reviews** moderation, **Notifications** compose + broadcast.

## 6. Messaging System — built

- Models `Conversation` + `Message` + DB tables.
- `MessageController`: conversation list, chat (marks read), send, start conversation user↔pandit.
- Views: `/Message/Index`, `/Message/Chat`; "Message" buttons on Pandit Details, Profile, Pandit Dashboard.

## 7. Security Bug Fix — 500 on role-gated pages

- **Fixed:** hitting `/Admin/*` or `/PanditDashboard/*` failed with a 500 (default Identity UI redirect to a missing `_LoginPartial`).
- **Fix:** cookie auth → `LoginPath=/Account/Login`, `AccessDeniedPath=/Account/AccessDenied` + `AccessDenied` action + 403 page.

## 8. Navbar Redesign — single menu button + drawer

- Replaced the old inline top-bar links with **one always-visible "Menu" hamburger** → right slide-in **drawer** containing everything (My Account / Explore / Our Services),
- Drawer with overlay, Escape/overlay/close, body scroll-lock, keyboard focus (in `site.js`).

## 9. Responsive & Mobile Work

- Wrapped all wide tables in `.table-responsive` (11 views) so they scroll on phones.
- **Admin mobile nav**: sidebar → stacked on ≤1024px + mobile quick-nav bar (toggle) on ≤767px.
- Full breakpoint behavior across grids/calendar/footer/hero/cards.

## 10. Booking Role-Gating + Removed Pandit Booking Features

- **Booking = User-only feature** (`BookingController.Create` requires User role initially; Admin/Pandit → AccessDenied).
- **Removed pandit booking management entirely**: deleted `PanditDashboard.Bookings()`/`SetStatus()`, `Views/PanditDashboard/Bookings.cshtml`, booking stats/earnings/recent-bookings from the dashboard, the pandit booking notification.
- Added **"Use as a User" mode switch** so pandit/admin can opt back into User booking features: `Session["AsUser"]`, `Services/UserModeHelper.cs`, `AccountController.UseAsUser()/ExitUserMode()`, `Views/Account/UseAsUser.cshtml`, and `BookingController` uses `CanUseUserFeatures`.

## 11. Role-Based Hiding of User-Pandit Frontend (site-wide)

- Hid find-a-pandit / booking UI from pandit/admin view across: **nav drawer, footer, home page, hero, Puja/Festival/Message detail pages, Pandit details** — restored when the user switches to **User mode**.
- **Nav drawer "Explore" & "Our Services" sections** now hidden for Admin/Pandit (unless User mode); anonymous/regular users still see them.
- **Footer "Our Services" column** hidden for Admin/Pandit (unless User mode).
- **Profile page "My Bookings" button** hidden for Admin/Pandit unless User mode; profile badge is role-aware (**Administrator / Pandit / Member**).

## 12. Logout Fix

- HTTP E2E proved logout worked server-side; hardened `Logout()` to **clear the `AsUser` session flag** (no mode leak into next login) and to be **exception-proof** (never 500).

## 13. Frontend / UI Polish Pass

- **Professional design system**: custom tokens (maroon/gold/cream), Playfair Display + Poppins + Noto Sans Devanagari, gradients, cards, badges, buttons, tables, calendar, forms, stat cards, CSS charts.
- **Accessibility**: `:focus-visible` outlines, `prefers-reduced-motion`, `scroll-margin-top` for anchored sections, aria labels.
- **Smoothness**: intersection-observer fade-in (immediate reveal + safety-net so content is never hidden), smooth scroll, hover transitions, animated drawer, animated admin mobile nav.
- **Fixed `.btn-sm`** on custom buttons (was a no-op — ~44 spots were rendering full-size).
- **Fixed custom buttons** to be `display: inline-flex` so `w-100` and flex layouts work (drewer Create Account/Login buttons).
- **Home feature-grid** balances when the pandit section is hidden (`.feature-grid--min`).

## 14. Verified & Build Status

- **Clean build**: 0 errors (2 pre-existing nullable warnings in `Services/UserModeHelper.cs`).
- **All pages HTTP 200** (public, admin, pandit, authenticated user) — home, calendar, all detail pages, all admin pages.
- **E2E POST flows pass**: register, booking, admin CRUD, role gating, pandit setup/services, messaging, notification broadcast, enter-user-mode→book→exit-user-mode, logout (mode cleared).
- **Dev server** currently running on `http://localhost:5223`.

## 15. Wired the Remaining Frontend Stubs + Linked Admin Dashboard Widgets (2026-09-04)

Took the "frontend-only stubs" that looked done but weren't wired, and connected them to real backend handlers; also made the Admin dashboard widgets navigate to their sections. Added migration **`ContactAndNewsletter`** (adds `ContactMessages` + `Newsletters` tables) — final migrations: `InitialCreate`, `MessagingSystem`, `ContactAndNewsletter`.

- **Contact form backend:** `ContactMessage` model + DbSet, `ContactMessageViewModel`, `HomeController.Contact` GET (returns empty view model) + POST (saves row, `TempData["ContactSent"]`, redirects with success alert). `Views/Home/Contact.cshtml` rewritten with `asp-for` binding, validation, and success message. Admin manages them at `/Admin/ContactMessages` (mark read/delete).
- **Newsletter subscribe:** `Newsletter` model + DbSet, `HomeController.Subscribe(email)` POST (insert if new / re-activate if existing, sets `TempData` feedback, redirects back). Fixed a **500 bug** where a missing `Referer` header made `Redirect("")` throw (`StringValues.ToString()` returns `""`, not null, so `?? "/"` didn't fire) — now uses an explicit empty check. Footer form wired (`asp-action="Subscribe"`) with `.newsletter-msg` success/info/error styling. Admin manages them at `/Admin/Newsletters` (activate/deactivate/delete).
- **Legal pages:** rewrote `Privacy.cshtml`, added `Terms.cshtml` + `Refund.cshtml` (real content, `_PageHero` styling); added `HomeController.Terms()` + `Refund()`; footer bottom links wired to `asp-action="Privacy|Terms|Refund"`.
- **Testimonials:** new `TestimonialViewModel`; `HomeViewModel.Testimonials`; `HomeController.Index` pulls up to 6 approved reviews (rating ≥4, with a real user name, joins user name/address, computes initials) with a 3-item curated demo fallback used until real approved reviews exist. Home testimonials section now loops `Model.Testimonials` and hides if empty.
- **Admin Dashboard widgets linked:** all 8 stat cards changed from `<div class="stat-card">` to `<a class="stat-card" href="/Admin/...">`, linking Total Users→`/Admin/Users`, Total Pandits→`/Admin/Pandits`, Total Bookings→`/Admin/Bookings`, Completed/Pending/Confirmed→`/Admin/Bookings?status=...`, Festivals→`/Admin/Festivals`, Mantras→`/Admin/Mantras`. Added `a.stat-card` hover-lift CSS (translateY + shadow-md + gold border).
- **DB cleaned to baseline:** removed all E2E/test users & dependent data (pandits 9/13/14/15/16/17, PanditServices, bookings, reviews, notifications, conversation+message, "E2E Edited Festival"). Result: **12 festivals, 8 reviews, 0 bookings, 8 pandits, 35 PanditServices, 0 notifications, 1 admin user.**

### E2E verified (2026-09-04)
- Public pages 200: `/`, `/Home/Contact`, `/Home/Privacy`, `/Home/Terms`, `/Home/Refund`, `/Home/About`.
- Contact POST → 302 to `/Home/Contact`; row in `ContactMessages` (verified in DB).
- Newsletter POST → 302 (fresh inserts, duplicate does not re-insert; exercised no-Referer fallback); footer legal hrefs render.
- Admin login → `/Admin/Dashboard` 200; 8 stat cards render as `<a class="stat-card">` with correct hrefs; `/Admin/Bookings?status=Pending|Confirmed|Completed|All` all 200.
- Clean build 0/0 (only the 2 pre-existing `UserModeHelper` nullable warnings).

## 16. Admin Users Section + Permission-Based Access + User Profile (2026-09-04)

- **Admin Users section shows only regular "User" role** accounts — no longer lists Admin/Pandit/SuperAdmin users (`AdminController.Users` skips any user not in the "User" role).
- **Removed role management from the Users page** — since every entry is already a regular user, the Roles column and the "+/– role" buttons were removed entirely; it's now a clean read-only list (Name/Email/Phone/Joined + Actions).
- **Permission-based access** instead of SuperAdmin-only: the `Users` page uses the admin's **"Users" permission** (`HasPermission`) to decide whether to show Delete actions; SuperAdmin always bypasses. The "Role management and user deletion are restricted to Super Admins" warning banner was removed.
- **New User Profile page** (`/Admin/UserProfile/{id}`): `AdminController.UserProfile` action + `UserDetailViewModel` + `Views/Admin/UserProfile.cshtml`. Shows avatar/initials, name, email, phone, address, join date, stat cards (Total Bookings, Reviews, Total Spent from completed bookings), and Roles; includes a "Back to Users" button.
- **View Profile button** added to each user row in `Views/Admin/Users.cshtml` linking to `/Admin/UserProfile/{id}`.
- **Bug fix:** the profile URL was a 404 because the action parameter was named `userId` while the default route pattern `{id?}` only binds a parameter literally named `id`. Renamed the `UserProfile` action param to `id`.

### E2E verified (2026-09-04)
- `/Admin/Users` shows only "User"-role accounts (no Admins/Pandits/SuperAdmins), with a working View Profile + Delete column.
- `/Admin/UserProfile/{id}` renders the profile page with user info + stats.
- Clean build 0/0.

---

## Status breakdown after 2026-09-04

| Area | Done? |
|---|---|
| Public site (calendar/festivals/pujas/mantras/pandits) | ✅ Complete |
| Auth & accounts | ✅ Complete |
| User / Pandit / Admin role panels | ✅ Complete |
| Messaging | ✅ Complete |
| Role-based hiding + Use-as-a-User mode | ✅ Complete (verified) |
| Contact form backend | ✅ Wired (2026-09-04) |
| Newsletter subscribe | ✅ Wired (2026-09-04) |
| Legal pages (Privacy/Terms/Refund) | ✅ Complete (2026-09-04) |
| Testimonials from real reviews | ✅ Wired (2026-09-04, demo fallback) |
| Admin Dashboard widget links | ✅ Linked (2026-09-04) |
| Dormant models (Payment, PujaSamagri, ReligiousArticle, VratKatha) | ⛔ Build or remove |
| Social links (`href="#"`) | ⛔ Placeholders |
| Home "Reminder Ad" | ⛔ Static banner |

> Full detail on what remains and the priority to-do list is in **`PROJECT_STATUS.md`**.
> Backend-from-the-start walkthrough is in **`BACKEND_WORK.md`**.

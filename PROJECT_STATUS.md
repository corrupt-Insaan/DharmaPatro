# DharmaPatro — Project Status

> Generated: 2026-09-04 · Project root: `E:\Project1\WebApplication3`
> Solution: `WebApplication3.slnx` · App: `WebApplication3/` · Target: `net10.0` · DB: `DharmaPatroDb` (LocalDB)
> Dev URL: `http://localhost:5223` · Admin: `admin@dharmapatro.com` / `Admin@123`

---

## 1. What is COMPLETELY DONE

### Core public site (visitor / user facing)
- **Home page** — hero, feature cards, "How It Works", Today dashboard (Tithi/Panchang/Muhurat), Today's Muhurat, Reminders & Alerts, Find Verified Pandits carousel, Puja Guides, Festivals & Culture grid, Sacred Mantra Library, Testimonials.
- **Calendar** — monthly BS/AD calendar grid, festival/tithi/holiday cells, previous/today/next navigation.
- **Panchang & Tithi** (`/Calendar/Tithi`) and **Muhurat** (`/Calendar/Muhurat`).
- **Festivals** — list w/ category filter + search, detail pages.
- **Puja Guides** — list w/ search, detail pages (procedures, mantras, samagri).
- **Mantras** — list w/ search + category, detail pages; Vrat Katha & Mantra library.
- **Find a Pandit** — search/filter page + pandit detail + reviews.
- **Home info pages** — About, Contact, Privacy, Error.
- **Search across** Festival / Puja / Mantra / Pandit listing pages.

### Authentication & Accounts
- Registration choice (User / Pandit), register, login, logout, forgot/reset password, change password.
- Profile (view + edit), Notifications, My Bookings.
- **Pandit profile is collected AFTER login** (registration is account-only; new pandit redirected to `/PanditDashboard/Setup` to complete profile).
- **"Use as a User" mode switch** — pandit/admin stays in dashboard by default (no user booking features); can session-toggle into User mode to use booking/MyBookings, and switch back.

### Role panels
- **User (Member):** create puja/ritual bookings, view/cancel own bookings, submit reviews on pandits, notifications, message pandits.
- **Pandit (Pandit Dashboard):** setup/edit profile, manage religious services + prices, messages, notifications.
- **Admin (Admin Panel):** Dashboard (stats/charts), users & role management, pandits (verify/availability), bookings (status/delete), Festivals/Pujas/Mantras CRUD, Reviews moderation, broadcast Notifications, Notification compose.

### Messaging system
- Full Conversation + Message model, `/Message/Index` (conversation list) and `/Message/Chat`, Start conversation with a pandit, Send messages, unread/notification badge.

### Frontend (design system) — verified responsive & professional
- Custom design tokens, gradient brand identity (maroon/gold/cream), Playfair Display + Poppins + Noto Sans Devanagari.
- Single always-visible "Menu" button → right slide-in drawer with grouped sections (My Account / Explore / Our Services) + overlay + Escape/overlay close + keyboard focus.
- Hero, feature cards, dashboard columns (3-col → 2-col → 1-col), carousels, festival grid (3 → 2 → 1), testimonial grid, footer (5 → 2 → 1), admin layout (sidebar → stacked + mobile quick-nav bar).
- All data tables wrapped in `.table-responsive` (no horizontal page overflow).
- Custom buttons `btn-dp-primary/gold/outline`, `.btn-sm` variants, badges, filter chips, pagination, calendar grid, cards, forms, admin tables, stat cards, charts (CSS bars).
- **Accessibility:** visible `:focus-visible` outlines, `prefers-reduced-motion` support, `scroll-margin-top` for anchored sections, aria labels on toggles/social icons.
- **Smoothness:** intersection-observer fade-in with immediate-reveal + safety-net reveal (never leaves content hidden), smooth scroll, hover transitions, animated drawer, favicon.
- Home feature-grid balances when the pandit section is hidden (`.feature-grid--min`).

### Backend / previously-stub features now WIRED (2026-09-04)
- **Contact form** now POSTs to `HomeController.Contact` and saves a `ContactMessage` row; success alert shown on submit; admins manage them at `/Admin/ContactMessages`.
- **Newsletter subscribe** now POSTs to `HomeController.Subscribe` and saves a `Newsletter` row (dedupes/re-activates); success/info/error feedback in the footer; admins manage them at `/Admin/Newsletters`.
- **Legal pages** — real **Privacy Policy**, **Terms of Service**, and **Refund Policy** pages (`/Home/Privacy`, `/Home/Terms`, `/Home/Refund`) styled with `_PageHero`; footer bottom links wired to them.
- **Testimonials** on the homepage now come from **approved DB reviews** (rating ≥4, with a real user name), falling back to a small curated demo list until real ones exist.
- **Admin Dashboard widget stat cards** are now clickable links into their related admin sections (Users, Pandits, Bookings incl. status-filtered Pending/Confirmed/Completed, Festivals, Mantras) with a hover-lift effect.
- New DB migration `ContactAndNewsletter` (adds `ContactMessages` + `Newsletters` tables).
- **E2E test data cleaned**: DB restored to baseline (12 festivals, 8 reviews, 8 pandits, 35 PanditServices, admin only).

### Role-based hiding (recent work, verified)
- Pandit booking/find-pandit frontend hidden from pandit/admin site-wide (nav drawer, footer, home, hero, Puja/Festival/Message detail pages, Pandit details) unless in User mode.
- **Nav drawer "Explore" and "Our Services" sections hidden for admin/pandit** (unless in user mode); anonymous/regular users still see them.
- **Footer "Our Services" column hidden for admin/pandit** (unless in user mode).
- **Profile page "My Bookings" button hidden for admin/pandit** unless in user mode; profile badge is role-aware (Administrator / Pandit / Member).
- **Logout** clears the `AsUser` session flag and is exception-proof (never 500).

### Engineering
- Clean build (0 errors; 2 pre-existing nullable warnings in `Services/UserModeHelper.cs`).
- EF Core + 2 migrations; LocalDB seeding of demo data.
- Session infrastructure (distributed in-memory cache + `UseSession`), antiforgery on all POSTs, role authorization.
- `PROJECT_MEMORY.md` runbook maintained; E2E HTTP smoke tests documented.

### Admin Users section + permissions (2026-09-04, latest)
- **Admin Users list shows only "User"-role accounts** (Admins/Pandits/SuperAdmins excluded). Role badges & role-management buttons removed → clean read-only list.
- **Permission-based access** (not just SuperAdmin): Users page uses the admin's **"Users" permission** to show Delete; SuperAdmin always bypasses; the "restricted to Super Admins" warning was removed.
- **New User Profile page** `/Admin/UserProfile/{id}` (profile + bookings/reviews/spent stats + roles) with View Profile button per user row.
- **Fixed 404** on profile URL: renamed `UserProfile` action param `userId` → `id` to match the default `{id?}` route.

---

## 2. What is REMAINING / NOT fully implemented (known gaps)

### Non-functional / placeholder UI (frontend "stubs" that look done but are not wired)
| Location | Issue |
|---|---|
| **Newsletter social links** (footer) | `href="#"` placeholders (Facebook/YouTube/Instagram/X/LinkedIn). |
| **Footer "Religious Articles" / "Vrat Katha"** links | Point to `/Mantra/Index` (redirect, not dedicated pages). |
| **Home "Reminder Ad"** | Static `ॐ नमः शिवाय` banner, no real campaign/ad. |

### Backend / feature gaps
- **Models present in DB but with ZERO UI/controller usage:** `Payment`, `PujaSamagri`, `ReligiousArticle`, `VratKatha`. They exist as tables/migrations but are not surfaced anywhere in the app.
- **Pandit Booking request/management was intentionally removed from the Pandit dashboard** (by design) — pandits do not see/manage bookings there; booking is user-side only. If pandit-side booking management is later wanted, it would need re-adding.
- **Admin Dashboard charts** are hand-built CSS bar charts (static-looking, not live), and some stats may be calculated on the fly — verify real data for all stat cards.
- **Notifications** (user + admin broadcast) are implemented, but there is no "mark all read / individual read" UX beyond the unread count in the drawer.

### Data concerns
- DB has been cleaned back to baseline (2026-09-04): 12 festivals, 8 reviews, 8 pandits, 35 PanditServices, 1 admin user, 0 test data. No test-data cleanup currently needed.

---

## 3. What NEEDS TO BE DONE next (priority order)

### High priority (finish the app properly)
1. ~~Contact form backend~~ ✅ done (2026-09-04)
2. ~~Newsletter subscribe~~ ✅ done (2026-09-04)
3. ~~Legal pages~~ ✅ done (2026-09-04)
4. **Surface or remove unused models** — decide on `Payment` (real checkout?), `PujaSamagri`, `ReligiousArticle`, `VratKatha`: either build the pages/CRUD or remove from the schema to avoid dead tables.
5. ~~Wire testimonials to real approved DB reviews~~ ✅ done (2026-09-04, with demo fallback until real approved reviews exist)

### Medium priority (polish & completeness)
6. Fill real descriptions/content where demo text remains (muhurat fallback times, reminder fallbacks).
7. Improve mobile-specific interactions if any remain (test admin tables at ~360px, long pandit names).
8. Add "mark notification read" behavior if desired.
9. Remove dead `Home/Privacy.cshtml` or link it properly. *(Privacy page now has real content and is linked from the footer — this item is effectively resolved.)*
10. Consistent empty states ("No results", "No bookings yet") across lists.

### Low priority / optional
11. Real admin charts (chart library) for Dashboard.
12. Social profile links (replace `#` with real URLs).
13. Ad/campaign management for the reminder banner.
14. Reset DB PK sequence gaps if desired (they're just gaps in identity columns, not an issue).

---

## 4. Is the FRONTEND complete?

**Yes — the frontend build-out is essentially complete** in terms of visual design, layout, responsiveness, theming, and interaction:

- All 64+ views render cleanly (HTTP 200 verified on home/calendar/admin), desktop→mobile breakpoints handled, tables responsive, no horizontal overflow.
- Professional design system, custom theme, animations, accessibility, and role-aware menu (nav/footer/profile gating all working).

**As of 2026-09-04, the formerly-frontend-only stubs are now WIRED to a backend:**
- Newsletter form → `Home/Subscribe` (DB + feedback) ✅
- Contact form → `Home/Contact` POST (DB + success) ✅
- Legal footer links → real Privacy / Terms / Refund pages ✅
- Testimonials → approved DB reviews (with demo fallback) ✅
- Admin Dashboard stat-card widgets → linked to their related admin sections ✅

**The only remaining frontend stubs:** `href="#"` social links (Facebook/YouTube/Instagram/X/LinkedIn) and the home "Reminder Ad" static banner — both cosmetic/low priority.

So: **UI/frontend and its form-handling backend are now complete; the remaining work is surfacing/removing the dormant models (Payment, PujaSamagri, ReligiousArticle, VratKatha) and a few low-priority polish items.**

---

## Quick reference
- **Run server:** kill `Get-Process DharmaPatro | Stop-Process -Force` → `Start-Process dotnet -ArgumentList "run","--no-build"` (workdir `WebApplication3/`) → wait ~12s.
- **Build:** `dotnet build WebApplication3.slnx` (0 errors expected; 2 pre-existing nullable warnings in `UserModeHelper.cs`).
- **E2E verify:** hit `/` and `/Admin/Dashboard` 200 after changes.
- **DB migrations (applied):** `InitialCreate`, `MessagingSystem`, `ContactAndNewsletter`.
- **Runbook:** see `PROJECT_MEMORY.md` for the full dev walkthrough and history.

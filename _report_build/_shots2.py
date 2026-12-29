import sys, os, json
sys.stdout.reconfigure(encoding="utf-8")
from playwright.sync_api import sync_playwright

BASE = "http://localhost:5223"
OUT = r"E:\Project1\WebApplication3\_report_shots"
os.makedirs(OUT, exist_ok=True)

USER_EMAIL = "shot.temp.user@example.com"
PANDIT_EMAIL = "shot.temp.pandit@example.com"
PW = "Testpass1"

log = []

def shoot(page, name, path):
    try:
        r = page.goto(BASE + path, wait_until="load", timeout=45000)
        st = r.status if r else "?"
        page.wait_for_timeout(1200)
        try:
            page.evaluate("() => { document.querySelectorAll('.reveal,.fade-in,[data-reveal]').forEach(e=>{e.style.opacity=1;e.style.transform='none'}); }")
        except Exception:
            pass
        page.wait_for_timeout(300)
        f = os.path.join(OUT, name + ".png")
        page.screenshot(path=f, full_page=True)
        log.append((name, path, st, os.path.getsize(f)))
        print(f"OK   {st}  {name:26s} {path}  {os.path.getsize(f)//1024}KB")
    except Exception as e:
        log.append((name, path, "ERR", str(e)[:120]))
        print(f"FAIL {name:26s} {path}  {e}")

def register(page, role, fullname, email, phone):
    page.goto(BASE + f"/Account/Register?role={role}", wait_until="load", timeout=45000)
    page.fill("#FullName", fullname)
    page.fill("#Email", email)
    page.fill("#PhoneNumber", phone)
    page.fill("#Password", PW)
    page.fill("#ConfirmPassword", PW)
    page.click("button[type=submit]")
    page.wait_for_load_state("load", timeout=45000)
    page.wait_for_timeout(1500)
    print(f"registered {role} -> {page.url}")

def login(page, email, pw):
    page.goto(BASE + "/Account/Login", wait_until="load", timeout=45000)
    page.fill("#Email", email)
    page.fill("#Password", pw)
    page.click("button[type=submit]")
    page.wait_for_load_state("load", timeout=45000)
    page.wait_for_timeout(1200)
    print(f"login {email} -> {page.url}")

with sync_playwright() as p:
    browser = p.chromium.launch(channel="chrome", headless=True)

    # ---------- USER ----------
    print("\n=== USER ===")
    ctx = browser.new_context(viewport={"width": 1440, "height": 900})
    pg = ctx.new_page()
    register(pg, "User", "Aarav Sharma", USER_EMAIL, "9800000001")
    for n, u in [("31_user_dashboard", "/UserDashboard"),
                 ("32_booking_form", "/Booking/Create?panditId=1"),
                 ("33_my_bookings", "/Account/MyBookings"),
                 ("34_messages", "/Message/Index"),
                 ("35_user_profile", "/Account/Profile"),
                 ("36_user_notifications", "/Account/Notifications")]:
        shoot(pg, n, u)
    ctx.close()

    # ---------- PANDIT ----------
    print("\n=== PANDIT ===")
    ctx = browser.new_context(viewport={"width": 1440, "height": 900})
    pg = ctx.new_page()
    register(pg, "Pandit", "Pandit Ramesh Adhikari", PANDIT_EMAIL, "9800000002")
    shoot(pg, "37_pandit_pending", "/PanditDashboard/PendingApproval")
    ctx.close()

    # ---------- ADMIN approves pandit ----------
    print("\n=== ADMIN APPROVE ===")
    ctx = browser.new_context(viewport={"width": 1440, "height": 900})
    pg = ctx.new_page()
    pg.on("dialog", lambda d: d.accept())
    login(pg, "admin@dharmapatro.com", "Admin@123")
    pg.goto(BASE + "/Admin/Pandits?tab=pending", wait_until="load", timeout=45000)
    pg.wait_for_timeout(1000)
    shoot(pg, "38_admin_pandits_pending", "/Admin/Pandits?tab=pending")
    try:
        btns = pg.locator("button:has-text('Approve')")
        print("approve buttons:", btns.count())
        btns.first.click()
        pg.wait_for_load_state("load", timeout=45000)
        pg.wait_for_timeout(1200)
        print("after approve ->", pg.url)
    except Exception as e:
        print("approve failed:", e)
    ctx.close()

    # ---------- PANDIT dashboard ----------
    print("\n=== PANDIT DASHBOARD ===")
    ctx = browser.new_context(viewport={"width": 1440, "height": 900})
    pg = ctx.new_page()
    login(pg, PANDIT_EMAIL, PW)
    for n, u in [("39_pandit_dashboard", "/PanditDashboard"),
                 ("40_pandit_services", "/PanditDashboard/ManageServices"),
                 ("41_pandit_setup", "/PanditDashboard/Setup"),
                 ("42_pandit_bookings", "/PanditDashboard/Bookings")]:
        shoot(pg, n, u)
    ctx.close()

    browser.close()

print("\n=== SUMMARY ===")
for r in log:
    print(r)

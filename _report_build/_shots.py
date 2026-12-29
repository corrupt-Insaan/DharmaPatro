import sys, os, time, json
sys.stdout.reconfigure(encoding="utf-8")
from playwright.sync_api import sync_playwright

BASE = "http://localhost:5223"
OUT = r"E:\Project1\WebApplication3\_report_shots"
os.makedirs(OUT, exist_ok=True)

PUBLIC = [
    ("01_home", "/"),
    ("02_calendar", "/Calendar"),
    ("03_tithi", "/Calendar/Tithi"),
    ("04_muhurat", "/Calendar/Muhurat"),
    ("05_festivals", "/Festival"),
    ("06_festival_details", "/Festival/Details/1"),
    ("07_pujas", "/Puja"),
    ("08_puja_details", "/Puja/Details/1"),
    ("09_mantras", "/Mantra"),
    ("10_mantra_details", "/Mantra/Details/1"),
    ("11_find_pandit", "/Pandit"),
    ("12_pandit_details", "/Pandit/Details/1"),
    ("13_register_choice", "/Account/RegisterChoice"),
    ("14_login", "/Account/Login"),
    ("15_about", "/Home/About"),
    ("16_contact", "/Home/Contact"),
]

results = []

def shoot(page, name, path):
    try:
        r = page.goto(BASE + path, wait_until="load", timeout=45000)
        status = r.status if r else "?"
        page.wait_for_timeout(1200)
        try:
            page.evaluate("() => { document.querySelectorAll('.reveal,.fade-in,[data-reveal]').forEach(e=>{e.style.opacity=1;e.style.transform='none'}); }")
        except Exception:
            pass
        page.wait_for_timeout(400)
        f = os.path.join(OUT, name + ".png")
        page.screenshot(path=f, full_page=True)
        size = os.path.getsize(f)
        results.append((name, path, status, size))
        print(f"OK   {status}  {name:24s} {path}  {size//1024}KB")
    except Exception as e:
        results.append((name, path, "ERR", str(e)[:120]))
        print(f"FAIL {name:24s} {path}  {e}")

with sync_playwright() as p:
    browser = p.chromium.launch(channel="chrome", headless=True)
    ctx = browser.new_context(viewport={"width": 1440, "height": 900}, device_scale_factor=1)
    page = ctx.new_page()
    for name, path in PUBLIC:
        shoot(page, name, path)

    # ---- login as admin ----
    print("\n=== ADMIN LOGIN ===")
    page.goto(BASE + "/Account/Login", wait_until="load", timeout=45000)
    page.fill("#Email", "admin@dharmapatro.com")
    page.fill("#Password", "Admin@123")
    page.click("button[type=submit]")
    page.wait_for_load_state("load", timeout=45000)
    page.wait_for_timeout(1500)
    print("after login url:", page.url)

    ADMIN = [
        ("17_admin_dashboard", "/Admin/Dashboard"),
        ("18_admin_users", "/Admin/Users"),
        ("19_admin_pandits", "/Admin/Pandits"),
        ("20_admin_bookings", "/Admin/Bookings"),
        ("21_admin_festivals", "/Admin/Festivals"),
        ("22_admin_festival_edit", "/Admin/FestivalEdit/1"),
        ("23_admin_pujas", "/Admin/Pujas"),
        ("24_admin_mantras", "/Admin/Mantras"),
        ("25_admin_reviews", "/Admin/Reviews"),
        ("26_admin_notifications", "/Admin/Notifications"),
        ("27_admin_contact", "/Admin/ContactMessages"),
        ("28_admin_newsletters", "/Admin/Newsletters"),
        ("29_admin_admins", "/Admin/Admins"),
        ("30_admin_profile", "/Admin/Profile"),
    ]
    for name, path in ADMIN:
        shoot(page, name, path)

    browser.close()

print("\n=== SUMMARY ===")
print(json.dumps(results, indent=1))

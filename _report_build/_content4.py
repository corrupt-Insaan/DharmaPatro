# -*- coding: utf-8 -*-
"""Report content - Part 4: Appendices A-D."""

from _content1 import STUDENT, LCID

BLOCKS = [
    # ================= APPENDIX A =================
    ("newpage", None),
    ("h1", "APPENDIX A: INTERNSHIP WEEKLY LOGBOOK"),
    ("p", "The following table constitutes the weekly internship logbook maintained throughout "
          "the placement period. It records the specific tasks performed each week, the time "
          "spent, and the outcomes achieved. The logbook is to be signed by the company "
          "supervisor weekly."),
    ("table", {
        "caption": "Table A.1: Internship Weekly Logbook",
        "widths": [0.55, 1.15, 4.5],
        "headers": ["Week", "Date", "Tasks performed"],
        "rows": [
            ("1", "15\u201321 July 2026",
             "Induction and environment setup. Installed the .NET 10 SDK, SQL Server LocalDB and the Entity Framework Core tooling, and created the solution. Studied the domain: the Bikram Sambat calendar, the festival and ritual content model, and the pandit booking process. Documented the functional requirements of the four user categories and agreed the scope of the first increment with the project manager."),
            ("2", "22\u201328 July 2026",
             "Designed the domain model and the relational schema. Implemented the Entity Framework Core context, the entity configuration with relationships, indexes and delete behaviour, and created and applied the initial migration. Renamed the project namespace and assembly to the product name. Identified and resolved the naming collision between the join entity and the pandit service class."),
            ("3", "29 July\u20134 August 2026",
             "Implemented the Bikram Sambat to Gregorian conversion engine using the reference table for the years 2000 to 2099, together with the inverse conversion and the month-length helpers. Implemented the panchang service. Seeded the reference data and the demonstration content for festivals, puja guides, mantras, pandits and their priced services."),
            ("4", "5\u201311 August 2026",
             "Implemented the public content modules: the monthly calendar grid with festival and holiday markers, the panchang and tithi page, the muhurat page, the festival catalogue with category filtering and search, the festival detail page, the puja guide catalogue and detail page, and the mantra library with category filtering."),
            ("5", "12\u201318 August 2026",
             "Implemented the identity subsystem: role-based registration with the account-type choice, sign-in, sign-out, password change and forgotten-password reset, and profile management. Diagnosed and corrected the server error that affected every role-protected page. Implemented the pandit search page with filtering by service, rating, price, availability and location, and the public pandit profile."),
            ("6", "19\u201325 August 2026",
             "Implemented the booking workflow from the booking form through persistence, status transition and cancellation, and the review submission flow with moderation gating. Implemented the member panel. Implemented the messaging subsystem with the conversation and message entities, its migration, the conversation list and the chat view."),
            ("7", "26 August\u20131 September 2026",
             "Implemented the pandit panel: profile setup, service and price management, the booking queue with ownership checks, and the pending-approval state. Implemented the administrative panel: the dashboard with linked statistic cards and independent chart year selectors, user administration with the user profile page, the pandit verification queue, and the festival, puja guide and mantra management modules with photograph upload."),
            ("8", "2\u20138 September 2026",
             "Completed the administrative panel with review moderation and replies, the notification broadcast composer, the contact message inbox and the newsletter module. Implemented the administrator account and permission management screens. Implemented the role-scoped search facility. Completed the responsive design system and the navigation drawer, and wired the contact and newsletter back ends and the legal pages."),
            ("9", "9\u201316 September 2026",
             "Diagnosed and corrected the remaining defects, including the newsletter redirect failure, the session mode leak, the dashboard chart coupling and the custom button sizing. Performed the end-to-end verification of every route and every state-changing workflow, recorded the results, and cleaned the test data from the database. Wrote the system architecture documentation and prepared this report."),
        ]
    }),

    # ================= APPENDIX B =================
    ("newpage", None),
    ("h1", "APPENDIX B: SYSTEM SCREENSHOTS"),
    ("p", "All screenshots in this report are genuine captures of the DharmaPatro platform running "
          "locally at http://localhost:5223 against the development database. No mock-ups, stitched "
          "images or edited images have been used."),
    ("p", "Capture method. The application was built and started from its compiled output with the "
          "development environment active, and each screen was reached through the real user "
          "interface. Screenshots were taken with a headless Chromium-based browser driven by a "
          "scripted session, at a viewport width of 1440 pixels and a device scale factor of 1, "
          "with full-page capture enabled so that no part of a page is omitted. Pages that "
          "animate their content into view were captured after the reveal animation had completed, "
          "so that no content is missing from a capture."),
    ("p", "Repository state at capture time. The database held twelve festivals, ten puja guides, "
          "ten mantras, nine pandit records with thirty-five priced service entries, fourteen "
          "festival categories, sixty-one calendar dates and ten reviews. The administrator "
          "surfaces were captured while signed in as the seeded super-administrator account "
          "(admin@dharmapatro.com). The member and pandit surfaces were captured with a temporary "
          "account created through the application's own registration flow, which was removed "
          "afterwards so that the repository was left in its original state. This means that the "
          "screens reflect the behaviour a real user would observe, produced through the "
          "application's own flows rather than by direct database manipulation."),
    ("p", "Figure index. The screenshots are reproduced below in the order in which they are "
          "referenced from the body of the report, and each retains the Chapter 4 figure number "
          "under which it is discussed."),
    ("table", {
        "caption": "Table B.1: Figure Index",
        "widths": [1.6, 4.4],
        "headers": ["Figure", "Where discussed"],
        "rows": [
            ("Figures 4.1\u20134.2", "Section 4.4.1 \u2014 Public content modules: the home page"),
            ("Figures 4.3\u20134.4", "Section 4.4.1 \u2014 Festival catalogue and puja guide detail"),
            ("Figures 4.5\u20134.6", "Section 4.4.2 \u2014 The Nepali calendar, panchang and tithi"),
            ("Figure 4.7", "Section 4.4.3 \u2014 Identity and account management"),
            ("Figures 4.8\u20134.9", "Section 4.4.4 \u2014 The member panel and the booking workflow"),
            ("Figure 4.10", "Section 4.4.5 \u2014 The pandit panel"),
            ("Figures 4.11\u20134.13", "Section 4.4.6 \u2014 The administrative panel"),
            ("Figure 4.14", "Section 4.4.7 \u2014 The messaging subsystem"),
            ("Figures 4.15\u20134.16", "Section 4.4.8 \u2014 Pandit discovery and the public profile"),
        ]
    }),
    ("p", "The screenshots follow."),
    ("figure_gallery", None),
    ("newpage", None),

    # ================= APPENDIX C =================
    ("h1", "APPENDIX C: CODE SNIPPETS"),
    ("p", "The following excerpts illustrate key implementation components of the DharmaPatro "
          "platform. They are reproduced as formatted source text rather than as images so that "
          "they remain searchable. Full source code is available on request and has been submitted "
          "separately in accordance with organisational confidentiality requirements; credentials, "
          "connection strings and secrets have been omitted from the repository and do not appear "
          "in any excerpt."),

    ("h3", "C.1 The Bikram Sambat Conversion Engine"),
    ("p", "The conversion engine is the most domain-specific component of the application. Because "
          "the Bikram Sambat calendar is solar and its month lengths vary from year to year, the "
          "conversion is driven by a reference table of month lengths rather than by arithmetic. "
          "The forward conversion accumulates month lengths from the reference year, and the "
          "inverse conversion walks the same table in the opposite direction, first subtracting "
          "whole years while the remaining day count permits, then whole months, and finally "
          "treating the remainder as the day of the month. The clamping applied inside the "
          "month-length helper means that an out-of-range year or month falls back to the nearest "
          "valid entry rather than raising an exception, so the page always renders."),
    ("code", {
        "caption": "Code C.1: Forward and inverse conversion between the two calendars.",
        "text": '''public DateTime BsToAd(int bsYear, int bsMonth, int bsDay)
{
    int offset = 0;
    for (int y = RefBsYear; y < bsYear; y++) offset += DaysInYear(y);
    for (int m = 1; m < bsMonth; m++) offset += DaysInMonth(bsYear, m);
    offset += bsDay - RefBsDay;
    return RefAd.AddDays(offset);
}

public (int year, int month, int day) AdToBs(DateTime ad)
{
    int totalDays = (int)(ad.Date - RefAd.Date).TotalDays;
    int bsYear = RefBsYear, bsMonth = RefBsMonth, bsDay = RefBsDay;

    while (totalDays > 0)
    {
        int daysInYear = DaysInYear(bsYear);
        if (totalDays >= daysInYear) { totalDays -= daysInYear; bsYear++; }
        else break;
    }

    while (bsMonth <= 12)
    {
        int dim = DaysInMonth(bsYear, bsMonth);
        if (totalDays >= dim) { totalDays -= dim; bsMonth++; }
        else { bsDay += totalDays; totalDays = 0; break; }
    }

    if (totalDays > 0) { bsYear++; bsMonth = 1; bsDay = totalDays; }
    return (bsYear, bsMonth, bsDay);
}'''
    }),

    ("h3", "C.2 The Contextual Mode Helper"),
    ("p", "This helper is the single definition of the rule that governs whether the current "
          "principal may use the member-facing features. Concentrating the rule in one place is "
          "what makes it possible to guarantee that it is applied consistently, and it is the "
          "reason the mode switch could be added without disturbing the role model."),
    ("code", {
        "caption": "Code C.2: The contextual mode helper.",
        "text": '''public static class UserModeHelper
{
    public const string SessionKey = "AsUser";

    public static void EnterUserMode(HttpContext context)
        => context.Session.SetInt32(SessionKey, 1);

    public static void ExitUserMode(HttpContext context)
        => context.Session.Remove(SessionKey);

    public static bool IsInUserMode(HttpContext context)
        => context.Session.GetInt32(SessionKey) == 1;

    /// <summary>
    /// True when the current principal may use User features: the User role
    /// always can; a Pandit must explicitly switch into "Use as a User" mode.
    /// SuperAdmin/Admin work only in their own panel.
    /// </summary>
    public static bool CanUseUserFeatures(ClaimsPrincipal user, HttpContext context)
    {
        if (user.IsInRole("User")) return true;
        if (user.IsInRole("Pandit")) return IsInUserMode(context);
        return false;
    }
}'''
    }),

    ("h3", "C.3 The Administrative Permission Overlay"),
    ("p", "Administrative permissions are stored as a delimited string on the user record and "
          "evaluated through a single method. Storing a permission set rather than adding a role "
          "per capability keeps the role list stable while still allowing the privileges of an "
          "ordinary administrator to be tailored."),
    ("code", {
        "caption": "Code C.3: The permission overlay on the application user.",
        "text": '''public bool HasPermission(string permission)
{
    if (string.IsNullOrEmpty(Permissions)) return false;
    return Permissions.Split(',', StringSplitOptions.RemoveEmptyEntries)
        .Select(p => p.Trim())
        .Contains(permission, StringComparer.OrdinalIgnoreCase);
}

public void SetPermissions(string[] permissions)
{
    Permissions = string.Join(",", permissions);
}

public static readonly string[] AllPermissions = new[]
{
    "Users", "Pandits", "Bookings", "Festivals",
    "PujaGuides", "Mantras", "Reviews",
    "Notifications", "ContactMessages", "Newsletters"
};'''
    }),

    ("h3", "C.4 The Booking Service"),
    ("p", "The booking service is deliberately small. Its responsibility is to persist a booking in "
          "a consistent initial state and to raise the notification that tells the member the "
          "request has been received. Keeping the notification inside the service rather than in "
          "the controller means that no future caller can create a booking without also notifying "
          "the member."),
    ("code", {
        "caption": "Code C.4: Booking creation and the notification it raises.",
        "text": '''public async Task<Booking> CreateAsync(BookingViewModel vm, string? userId)
{
    var booking = new Booking
    {
        UserId = userId,
        PanditId = vm.PanditId,
        ReligiousServiceId = vm.ServiceId,
        BookingDate = vm.BookingDate,
        BookingTime = vm.BookingTime,
        CustomerName = vm.CustomerName,
        Phone = vm.Phone,
        Address = vm.Address,
        Notes = vm.Notes,
        Status = BookingStatus.Pending
    };

    _db.Bookings.Add(booking);
    await _db.SaveChangesAsync();

    await _notifications.CreateAsync(
        userId,
        "Booking Submitted",
        $"Your booking on {booking.BookingDate.ToShortDateString()} has been submitted "
        + "and is pending confirmation.",
        $"/Booking/Details/{booking.Id}",
        isSystem: true);

    return booking;
}'''
    }),

    ("h3", "C.5 The Safe Redirect Fallback"),
    ("p", "This short excerpt is reproduced because it was the site of a genuine defect. The "
          "original implementation used a null-coalescing fallback on a value that the framework "
          "returns as an empty string rather than as null, so the fallback never fired and the "
          "handler attempted to redirect to an empty address. The corrected version tests for an "
          "empty value explicitly."),
    ("code", {
        "caption": "Code C.5: The corrected redirect fallback after a subscription.",
        "text": '''// The referrer header arrives as an empty string when absent, not as null,
// so an explicit emptiness test is required; "?? \\"/\\"" would never fire.
var referer = Request.Headers["Referer"].ToString();
var target = string.IsNullOrEmpty(referer) ? "/" : referer;
return Redirect(target);'''
    }),

    # ================= APPENDIX D =================
    ("newpage", None),
    ("h1", "APPENDIX D: EVALUATION CRITERIA AND MARKS DISTRIBUTION"),
    ("p", "The following table outlines the standard evaluation criteria used for assessing the "
          "BIT Internship Report. This rubric is provided for student reference to ensure all "
          "components are adequately addressed. The exact criteria and marks should be confirmed "
          "with the respective department before submission."),
    ("table", {
        "caption": "Table D.1: Evaluation Criteria and Marks Distribution for the BIT Internship Report",
        "widths": [2.2, 0.8, 3.0],
        "headers": ["Evaluation criterion", "Marks", "Assessment descriptor"],
        "rows": [
            ("Report quality and presentation", "10", "Formatting, language, grammar, professional presentation, adherence to guidelines"),
            ("Cover page, acknowledgement and abstract", "5", "Completeness, accuracy and quality of prefatory material"),
            ("Organization profile (Chapter 2)", "5", "Depth and accuracy of organizational background, mission, vision, structure"),
            ("Internship activities and weekly log (Chapter 3)", "15", "Detail, regularity and professional quality of logged activities and responsibilities"),
            ("Project description and methodology (Chapter 4)", "20", "Technical depth, accuracy of system design, implementation quality, diagrams"),
            ("Skills gained \u2014 technical and soft (Chapter 5)", "10", "Specificity, relevance and evidence of skill development"),
            ("Challenges and solutions (Chapter 6)", "10", "Clarity of problem identification and quality and practicality of solutions"),
            ("Conclusion and recommendations (Chapter 7)", "10", "Insightfulness, practicality of recommendations, quality of reflection"),
            ("References (APA format)", "5", "Completeness, consistency and correct APA 7th edition formatting"),
            ("Appendices (logbook, screenshots, code)", "10", "Completeness, organization and relevance of supporting materials"),
            ("Total", "100", "Passing grade: 50/100"),
        ]
    }),
]

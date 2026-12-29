# -*- coding: utf-8 -*-
"""Report content - Part 2: Chapter 4, sections 4.1-4.3."""

from _content1 import STUDENT, LCID, COMPANY_SUP, COLLEGE_SUP, PROJECT, PROJECT_LONG

BLOCKS = [
    # ================= CHAPTER 4 =================
    ("newpage", None),
    ("h1", "CHAPTER 4: PROJECTS UNDERTAKEN"),
    ("h2", "4.1 Project Description"),
    ("p", "Project title. DharmaPatro \u2014 a Nepali religious services, festival and "
          "pandit-booking web platform."),
    ("p", "Problem statement. The information a practising Hindu household in Nepal needs is "
          "distributed across sources that do not reference one another. Calendrical information "
          "\u2014 the Bikram Sambat date, the tithi, the nakshatra, the auspicious windows for a "
          "given activity \u2014 is published in printed patro and in scattered digital calendars. "
          "Procedural information about festivals, puja and vrata is passed on orally or recorded "
          "inconsistently. Finding a pandit for a ceremony depends almost entirely on personal "
          "networks, and there is no reliable way to compare experience, specialisation or price "
          "before making contact. The result is that accurate information is difficult to find at "
          "the moment it is needed, and the discovery of religious services is inefficient for "
          "both the household and the pandit."),
    ("p", "System overview. DharmaPatro consolidates these three needs into one platform. Visitors "
          "can read the Nepali calendar, the panchang and tithi for any day, the auspicious "
          "muhurat windows, the festival catalogue, written puja procedures and a mantra library. "
          "Registered members can search for pandits by service, rating, price, availability and "
          "location, view a pandit's profile and reviews, submit a booking request, communicate "
          "with the pandit through an internal messaging channel, manage their bookings and review "
          "a completed service. Pandits can publish their profile, declare the services they "
          "perform and the price for each, and manage the bookings addressed to them. "
          "Administrators curate all of the content, verify and approve pandit registrations, "
          "moderate reviews, broadcast notifications, and manage the administrator accounts and "
          "their permissions."),
    ("p", "The four user categories. A visitor is unauthenticated and can read all public content. "
          "A member is a registered user who may book pandits, message them, manage bookings and "
          "submit reviews. A pandit is a registered service provider who must be approved by an "
          "administrator before the profile becomes visible, and who manages a service catalogue "
          "and the bookings addressed to them. An administrator curates content and users; the "
          "system further distinguishes an ordinary administrator, who holds a configurable set of "
          "permissions, from a super-administrator, who bypasses permission checks entirely and is "
          "the only role permitted to manage other administrator accounts."),
    ("p", "Principal modules. The public surface comprises the home dashboard, the monthly "
          "calendar, the panchang and tithi page, the muhurat page, the festival catalogue and "
          "detail pages, the puja guide catalogue and detail pages, the mantra library and detail "
          "pages, the pandit search and profile pages, and the institutional pages for about, "
          "contact, privacy, terms and refunds. The authenticated surface comprises the member "
          "panel, the pandit panel and the administrative panel, together with the messaging "
          "subsystem and the search facility that is available to every signed-in role."),
    ("p", "Non-functional requirements. The system was required to present correctly on devices "
          "from a small mobile handset to a desktop display; to keep the public content pages fast "
          "while protecting all personal and administrative data behind authentication and "
          "authorization; to enforce a single, consistent navigation model so that a user in one "
          "role is never offered an action belonging to another; to validate all input on the "
          "server as the authoritative check; to remain maintainable by a single developer, which "
          "argued for a service layer and view models rather than logic in controllers; and to be "
          "extensible to additional content types and service categories without redesign."),
    ("h2", "4.2 Methodology"),
    ("p", "The project followed an incremental and iterative methodology with a lightweight "
          "plan-driven skeleton. The overall engagement was structured into the phases of "
          "requirement analysis, design, implementation, testing and verification, but within the "
          "implementation phase work proceeded in short weekly increments, each of which delivered "
          "a working and demonstrable slice of functionality."),
    ("p", "The methodology was chosen for three reasons. First, the requirement was not fully "
          "knowable at the outset: the precise shape of the calendar conversion, the fields a "
          "pandit profile should carry, and the way the booking workflow should interact with the "
          "review and messaging subsystems all emerged progressively as the domain was studied, "
          "and an iterative approach allowed the design to absorb these discoveries rather than "
          "freezing them prematurely. Second, the team was small, so the overhead of heavyweight "
          "process documentation would have exceeded its benefit; decisions were instead captured "
          "in code comments, in a written project memory document, and in weekly review "
          "discussions. Third, the domain demanded a verify-then-trust discipline: calendrical "
          "conversions and role restrictions are exactly the kind of logic that appears correct "
          "while being wrong, so each increment concluded with an explicit verification step "
          "rather than an assumption that the code worked."),
    ("p", "Phase 1: Requirement analysis. The domain was studied from the perspective of each user "
          "category in turn. For the visitor, the requirement was expressed as a set of content "
          "types and the relationships between them; for the member, as a workflow from discovery "
          "through booking to review; for the pandit, as a profile, a priced service catalogue and "
          "a booking queue; and for the administrator, as a set of discrete operations \u2014 "
          "create, edit, activate, deactivate, approve, reject, verify, reply, broadcast, delete "
          "\u2014 each assigned to a role. Functional requirements were captured as controller "
          "actions and view models; non-functional requirements were captured as responsive, "
          "security and maintainability constraints."),
    ("p", "Phase 2: Design. The layered architecture was fixed, and the domain model was designed "
          "around the observation that four entities form the spine of the system: the user, the "
          "pandit, the religious service and the booking. The calendar was designed as a separate, "
          "self-contained service rather than as a set of database queries, because the conversion "
          "tables are algorithmic reference data and the rest of the application should not need "
          "to know how they are stored. The authorization model was designed around four roles "
          "with a permission overlay for administrators, and the request pipeline was designed "
          "with an explicit middleware order, because in ASP.NET Core the order in which "
          "middleware is registered determines its behaviour. The data model was designed as an "
          "extension of the ASP.NET Core Identity schema rather than as a parallel user table, so "
          "that authentication and application data share a single source of user identity."),
    ("p", "Phase 3: Implementation. Implementation proceeded module by module. Each module was "
          "implemented with its controller actions, view models and Razor views, and data access "
          "was placed behind a service rather than performed in the controller. Where user input "
          "was accepted, validation was applied on both the client and the server, with the "
          "server-side check treated as authoritative; where a file was uploaded, the file was "
          "validated and stored under a generated name rather than the client-supplied name."),
    ("p", "Phase 4: Testing, verification and handover. Testing combined code review, targeted "
          "manual probing of running endpoints, and database inspection. Verification was "
          "performed against a running instance of the application on the local loopback "
          "interface, with the database queried directly through a command-line client to confirm "
          "that the expected rows had actually been created. Every route was probed for its "
          "expected status code, and every state-changing workflow was exercised by posting a real "
          "form and then reading the database back. This approach proved essential: it was "
          "precisely the discrepancy between what the application reported and what the database "
          "contained that exposed the most serious defects described in Chapter 6. Finally, the "
          "system architecture, the request pipeline, the domain model, the authorization model, "
          "the configuration requirements and the migration chain were documented so that a future "
          "maintainer could onboard to the codebase without reverse-engineering it."),
    ("h2", "4.3 System Design"),
    ("h3", "4.3.1 Architectural Overview"),
    ("p", "The application is organised into five layers with a strictly downward dependency "
          "direction. Views never access the database. Controllers never open a database "
          "connection directly and never contain query logic beyond assembling a view model. The "
          "presentation layer consists of Razor views grouped into shared layouts and feature "
          "folders, supported by two JavaScript modules and three cascading style sheets. The HTTP "
          "boundary layer consists of fourteen controllers that translate a request into a service "
          "call and a view model. The domain and application layer consists of eleven services, "
          "each responsible for one area of the domain. The data-access layer consists of the "
          "Entity Framework Core database context and the seeder. The persistence layer consists "
          "of SQL Server and the static-file and image directories."),
    ("table", {
        "caption": "Table 4.1: Controller Inventory and Responsibility",
        "widths": [1.6, 1.4, 3.2],
        "headers": ["Controller", "Actions", "Responsibility"],
        "rows": [
            ("AdminController", "66", "Administrative panel: dashboard, users and profiles, administrator accounts and permissions, pandit verification, bookings, festival, puja and mantra management, review moderation, notifications, contact messages and newsletters"),
            ("AccountController", "21", "Registration with role selection, sign-in, sign-out, access denied, password change and reset, profile, notifications, my bookings, and the \u201cUse as a User\u201d mode switch"),
            ("PanditDashboardController", "11", "Pandit panel: profile setup, service and price management, own bookings, pending approval state"),
            ("HomeController", "9", "Home dashboard, about, contact form, newsletter subscription, privacy, terms, refund and error pages"),
            ("BookingController", "5", "Booking creation, booking details, status transition and cancellation"),
            ("MessageController", "4", "Conversation list, chat view, message send and conversation start"),
            ("CalendarController", "3", "Monthly calendar grid, panchang and tithi page, muhurat page"),
            ("FestivalController", "2", "Festival catalogue with filtering and search, and the festival detail page"),
            ("MantraController", "2", "Mantra library with category filter and search, and the mantra detail page"),
            ("PanditController", "2", "Pandit search and filtering, and the public pandit profile page"),
            ("PujaController", "2", "Puja guide catalogue and the puja guide detail page"),
            ("ReviewController", "2", "Review submission and review listing"),
            ("SearchController", "1", "Role-scoped search across the entities the caller is permitted to see"),
            ("UserDashboardController", "1", "The member dashboard"),
        ]
    }),
    ("p", "The service layer is the boundary at which business rules live. Its responsibilities are "
          "summarised below."),
    ("table", {
        "caption": "Table 4.2: Service Layer Responsibilities",
        "widths": [1.8, 4.4],
        "headers": ["Service", "Responsibility"],
        "rows": [
            ("CalendarService", "Bikram Sambat to Gregorian and Gregorian to Bikram Sambat conversion across the years 2000 to 2099, and the construction of a monthly calendar grid"),
            ("PanchangService", "Derivation of tithi, nakshatra, yoga, karana, paksha and ritu for a given date, and the assembly of the daily panchang view"),
            ("PanditService", "Pandit search and filtering by service, rating, price, availability and location, pandit profile retrieval and rating aggregation"),
            ("BookingService", "Booking creation, status transitions, cancellation, and the emission of notifications to the parties involved"),
            ("FestivalService", "Festival listing, category filtering, text search and detail retrieval"),
            ("PujaService", "Puja guide listing, text search and detail retrieval"),
            ("MantraService", "Mantra listing, category filtering, text search and detail retrieval"),
            ("NotificationService", "Unread counts and retrieval of notifications for the current user"),
            ("AdminService", "Dashboard statistics and chart series, and the resolution of popular services to their corresponding guides"),
            ("UserModeHelper", "Session-based evaluation of whether the current principal may use member features"),
            ("DbSeeder", "Idempotent seeding of roles, the administrator account and all demonstration content on application start"),
        ]
    }),
    ("h3", "4.3.2 Data Model"),
    ("p", "The data model extends the ASP.NET Core Identity schema. The application database context "
          "derives from the Identity database context parameterised on the application user type, "
          "so that the Identity tables and the application tables are created by the same migration "
          "chain. This means the application user table is the Identity user table, and the user "
          "entity carries both the standard Identity properties and the application-specific "
          "properties. Twenty-five entities are mapped, exposed through twenty-two database sets."),
    ("p", "The spine of the model is formed by four entities. The application user entity carries "
          "the user's identity, full name, address, creation date, optional profile picture and an "
          "optional permission set used by administrators. The pandit entity records a service "
          "provider: full name, contact details, location at district and province level, years of "
          "experience, specialisations, languages, a base price, a biography, an aggregate rating "
          "and review count, and the two approval flags that decide whether the profile is "
          "publicly visible. The religious service entity is a catalogue of ritual services such "
          "as Satyanarayan Puja, Griha Pravesh and Rudri Path. The booking entity records a "
          "member's request for a service from a pandit on a date and at a time, with the "
          "customer's contact details and a status that moves from pending through confirmed to "
          "completed or cancelled."),
    ("p", "The relationship between a pandit and a religious service is many-to-many and carries "
          "data of its own, because a pandit charges an individual price for each service. It is "
          "therefore modelled as an explicit join entity, PanditReligiousService, which maps to the "
          "table PanditServices. This modelling decision has a naming consequence that is recorded "
          "in Chapter 6: the join entity must not be named PanditService, because that identifier "
          "collides with the service class of the same name and produces compiler ambiguity "
          "throughout the solution."),
    ("p", "The content entities are the festival, the festival category, the puja guide, the puja "
          "samagri, the mantra, the mantra category, the vrat katha and the religious article. The "
          "festival entity carries a name, a Nepali name, a date, a description, a history, a "
          "significance, a list of rituals, a puja procedure, related mantras, a category "
          "reference and an image path. The puja guide entity carries a name, a description, a "
          "procedure, an expected duration, the required samagri as a formatted text block, the "
          "associated mantras and an optional muhurat note. The mantra entity carries a title, the "
          "Sanskrit text, a Nepali and an English meaning, a chanting procedure, the benefits and "
          "a category reference."),
    ("p", "The calendrical entities are the calendar date, the tithi, the muhurat and the holiday. "
          "The calendar date entity is the materialised record for one day and carries both the "
          "Gregorian date and the Bikram Sambat date, the weekday, the tithi, the nakshatra, the "
          "yoga, the karana, the paksha and the ritu, together with flags and names for festivals "
          "and public holidays. The muhurat entity records an auspicious window with a start time, "
          "an end time and a category."),
    ("p", "The remaining entities are the review, which carries a rating, a comment, an approval "
          "flag, a type discriminator and an optional administrative reply; the notification; the "
          "conversation and the message that together implement the messaging subsystem; the "
          "contact message and the newsletter subscriber; and the payment entity, which exists in "
          "the schema but has no surface in the application, because settlement is arranged "
          "offline between the member and the pandit."),
    ("h3", "4.3.3 Role-Based Authorization Model"),
    ("p", "Authorization is expressed in two complementary ways. At the boundary, controller "
          "actions are decorated with role requirements, so that an unauthenticated caller is "
          "redirected to the sign-in page and an authenticated caller without the required role is "
          "redirected to the access-denied page. Within a page, the same role information is used "
          "to decide which navigation entries, buttons and sections are rendered, so that a user "
          "is never offered an action that would then be refused."),
    ("p", "Four roles are seeded: SuperAdmin, Admin, Pandit and User. A fifth distinction is "
          "maintained for administrators: an ordinary administrator holds a permission set stored "
          "on the user record, whereas a super-administrator bypasses every permission check. "
          "Authorization policies are declared for the common combinations, so that a controller "
          "expresses intent rather than repeating a list of role names. The effective access "
          "matrix is summarised in Table 4.3."),
    ("table", {
        "caption": "Table 4.3: Role and Permission Matrix",
        "widths": [1.9, 0.75, 0.75, 0.75, 0.85, 1.2],
        "headers": ["Capability", "Visitor", "User", "Pandit", "Admin", "SuperAdmin"],
        "rows": [
            ("Read public content", "Yes", "Yes", "Yes", "Yes", "Yes"),
            ("Create a booking", "No", "Yes", "Mode only", "No", "No"),
            ("View and cancel own bookings", "No", "Yes", "Mode only", "No", "No"),
            ("Submit a review", "No", "Yes", "Mode only", "No", "No"),
            ("Message a pandit", "No", "Yes", "Yes", "No", "No"),
            ("Maintain own pandit profile and services", "No", "No", "Yes", "No", "No"),
            ("Manage own booking queue", "No", "No", "Yes", "No", "No"),
            ("Curate festivals, puja guides and mantras", "No", "No", "No", "Permission", "Yes"),
            ("Verify and approve pandits", "No", "No", "No", "Permission", "Yes"),
            ("Moderate reviews and reply", "No", "No", "No", "Permission", "Yes"),
            ("Broadcast notifications", "No", "No", "No", "Permission", "Yes"),
            ("Read contact messages and newsletters", "No", "No", "No", "Permission", "Yes"),
            ("Delete users", "No", "No", "No", "Permission", "Yes"),
            ("Manage administrator accounts and permissions", "No", "No", "No", "No", "Yes"),
        ]
    }),
    ("p", "Two design decisions in this model are worth recording. The first is that the "
          "administrative permission set is checked through a single helper method rather than "
          "through scattered conditionals, so that the meaning of a permission is defined in "
          "exactly one place. The second is the \u201cUse as a User\u201d mode described in "
          "Section 4.4.11, which exists because a pandit or an administrator may legitimately wish "
          "to use the member-facing features of the same site, and the alternative \u2014 granting "
          "those features permanently by role \u2014 would have broken the rule that a user is "
          "only offered the actions appropriate to their current context."),
    ("h3", "4.3.4 Request Pipeline and Middleware Order"),
    ("p", "The request pipeline is defined in the application startup file, and the order of the "
          "stages is significant. The stages are registered in the following order: exception "
          "handling in non-development environments, with the developer exception page and the "
          "migration endpoint in development; friendly status-code re-execution, which routes 404, "
          "403 and 500 responses through the application's own error view; HTTPS redirection; "
          "static-file serving; routing; session; authentication; authorization; Razor Pages; and "
          "finally the default controller route."),
    ("p", "Several ordering choices are deliberate. Static-file serving is registered before "
          "routing so that a request for an existing static asset never enters the routing and "
          "authorization pipeline. Session is registered before authentication so that the session "
          "is available to any component that inspects the current principal. Authentication "
          "precedes authorization, because authorization depends on the identity that "
          "authentication establishes. The default controller route is mapped last so that it acts "
          "as the catch-all after Razor Pages and any more specific routes have been considered."),
    ("p", "A single, additive middleware entry is responsible for the friendly error pages: the "
          "status-code re-execution middleware forwards 404, 401, 403 and 500 responses to the "
          "error action with the status code as a query parameter, and the error view renders a "
          "role-aware message and an appropriate call to action for each code. Before this was "
          "added, an unexpected status code produced the framework's bare default page, which is "
          "inconsistent with the rest of the interface and reveals nothing useful to the user."),
    ("h3", "4.3.5 Security Architecture"),
    ("p", "Security in the application is built from the framework's identity and authorization "
          "services supplemented by a small number of explicit controls. Authentication is "
          "cookie-based and is configured to redirect to the application's own sign-in and "
          "access-denied pages rather than to the framework's default identity interface. This "
          "configuration is not cosmetic: the framework's default interface requires a partial "
          "view that this project does not provide, and the absence of that partial view was the "
          "direct cause of the server error described in Chapter 6."),
    ("p", "The password policy requires a minimum length of six characters with at least one "
          "uppercase letter, one lowercase letter and one digit. Account lockout is enabled with a "
          "threshold of five failed attempts and a five-minute lockout window. Every state-changing "
          "form is protected by an anti-forgery token, and the token is validated explicitly on "
          "every account-related post. Uploaded images are validated by file extension and stored "
          "under a generated name in a dedicated directory, so that a client-supplied filename can "
          "never influence the path that is written. All input is validated on the server, and "
          "client-side validation is treated only as a convenience. Table 4.4 records the controls "
          "that were implemented and the mechanism by which each is enforced."),
    ("table", {
        "caption": "Table 4.4: Security Controls Implemented",
        "widths": [1.8, 4.4],
        "headers": ["Control", "Implementation"],
        "rows": [
            ("Authentication", "ASP.NET Core Identity with cookie authentication; the login and access-denied paths are redirected to the application's own pages"),
            ("Password policy", "Minimum length six, with at least one uppercase letter, one lowercase letter and one digit"),
            ("Account lockout", "Five failed sign-in attempts within the lockout window lock the account for five minutes"),
            ("Role authorization", "Role requirements on controller actions, supported by named policies for the common combinations"),
            ("Permission authorization", "Administrator permissions stored on the user record and evaluated through a single helper; the super-administrator bypasses the check"),
            ("Cross-site request forgery", "Anti-forgery tokens on every state-changing form, validated explicitly on account posts"),
            ("Cross-site scripting", "Razor output encoding by default; user-supplied content is never rendered as raw markup"),
            ("Insecure direct object reference", "Ownership and role checks on every booking, conversation and profile read before the record is returned"),
            ("Session fixation", "The \u201cUse as a User\u201d flag is cleared on sign-out so that a mode cannot leak into a subsequent session"),
            ("Upload validation", "Extension allow-list, size limit and storage under a generated filename in a fixed directory"),
            ("Error disclosure", "Friendly status pages for 401, 403, 404 and 500, with the exception handler active outside development"),
            ("Transport security", "HTTPS redirection always, with HTTP Strict Transport Security enabled outside development"),
        ]
    }),
    ("h3", "4.3.6 The Presentation Layer and Design System"),
    ("p", "The presentation layer is a single responsive interface built on a small design system "
          "rather than on a third-party component library. The system defines its tokens as CSS "
          "custom properties: a maroon primary, a gold accent and a cream background, together "
          "with a neutral ink scale, a spacing scale, two elevation shadows and a radius scale. "
          "Three typefaces carry the identity: Playfair Display for headings, Poppins for body "
          "text and Noto Sans Devanagari for Devanagari script, so that Nepali text and Latin text "
          "sit together without a fallback substitution."),
    ("p", "Navigation uses a single always-visible menu control that opens a right-hand drawer "
          "containing every destination, grouped into the sections appropriate to the current "
          "role. This replaced an earlier design in which the primary links were laid out "
          "horizontally in the header; the drawer scales better to the number of destinations the "
          "application accumulated and behaves consistently on a handset. The administrative and "
          "pandit panels use a second layout with a persistent sidebar, which collapses to a "
          "stacked navigation on narrow viewports and to an off-canvas drawer on small ones."),
    ("p", "Three style sheets separate concerns: the base sheet carries the tokens, components, "
          "layout and responsive rules; the home sheet carries the landing-page composition; and "
          "the panel sheet carries the shared shell, sidebar, top bar, table and card patterns "
          "used by every administrative and dashboard view. Two JavaScript modules provide the "
          "behaviour: one owns the public navigation drawer, the theme toggle and the scroll "
          "effects, and the other owns the panel shell, the sidebar collapse and the mobile "
          "drawer."),
    ("p", "Accessibility was treated as a requirement rather than a refinement. Every interactive "
          "control has a visible focus indicator, decorative icons are hidden from assistive "
          "technology while meaningful ones carry a label, the navigation drawer traps focus while "
          "it is open and restores it on close, and a reduced-motion media query disables the "
          "scroll and reveal animations for users who have requested it. All wide data tables are "
          "wrapped in a horizontally scrollable container so that a table can never cause the page "
          "itself to overflow on a narrow screen."),
]

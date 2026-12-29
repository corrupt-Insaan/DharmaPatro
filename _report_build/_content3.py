# -*- coding: utf-8 -*-
"""Report content - Part 3: Section 4.4 (implementation) and Chapters 5-7."""

from _content1 import STUDENT, LCID, COMPANY_SUP, COLLEGE_SUP

BLOCKS = [
    ("h2", "4.4 Implementation Details"),
    ("p", "This section describes the implementation of each module. The screenshots referred to "
          "here are reproduced in Appendix B, which is where the prescribed report format places "
          "the system screenshots; the capture method is recorded there as well."),

    ("h3", "4.4.1 Public Content Modules"),
    ("p", "The public surface is the entry point of the platform and carries the greatest "
          "presentational weight. It is served by five controllers and a collection of Razor views "
          "that share a common layout, a navigation partial, a footer partial and a set of card "
          "partials. The home page composes the landing experience from several independent "
          "blocks, each of which renders only when the data it requires is present, so that an "
          "empty content table degrades to a shorter page rather than to a broken one."),
    ("p", "The home page opens with a hero that states the platform's purpose and offers two calls "
          "to action: one that opens the calendar and one that begins the pandit search, followed "
          "by a row of feature cards introducing the four pillars of the platform. The centrepiece "
          "is the daily dashboard, which presents the current Bikram Sambat date, the Gregorian "
          "equivalent, the tithi, the nakshatra and the ritu for today, together with the day's "
          "auspicious windows, upcoming festivals and the user's own reminders; this block is "
          "assembled from the calendar and panchang services at request time and is the clearest "
          "demonstration of the platform's calendrical engine. The lower half of the page is "
          "data-driven and role-aware: a carousel of verified pandits ordered by rating, a grid of "
          "puja guides, a grid of festivals and a mantra library block are each populated from "
          "their respective services, and the testimonial section is drawn from approved reviews "
          "with a small curated fallback while the review table holds fewer than three qualifying "
          "entries."),
    ("figure", {"name": "01_home_1", "caption": "Figure 4.1: Home page \u2014 hero and primary feature sections."}),
    ("figure", {"name": "01_home_2", "caption": "Figure 4.2: Home page \u2014 the daily Bikram Sambat, panchang and muhurat dashboard."}),
    ("p", "The festival catalogue presents every active festival as a card carrying its image, its "
          "name in English and Nepali, its date and its category, with a category filter strip and "
          "a free-text search box above the grid; filtering and searching are performed on the "
          "server, so the behaviour does not depend on the client. The puja guide module follows "
          "the same pattern, with the detail page presenting the procedure, the required samagri, "
          "the associated mantras and an indicative muhurat note in a single structured layout. "
          "The mantra library presents mantras as a grid of cards with a category filter and a "
          "search box, and its detail page carries the Sanskrit text, the Nepali and English "
          "meanings, the chanting procedure and the stated benefits."),
    ("figure", {"name": "05_festivals", "caption": "Figure 4.3: Festival catalogue with category filter and search."}),
    ("figure", {"name": "08_puja_details", "caption": "Figure 4.6: Puja guide detail page, showing the procedure, samagri and associated mantras."}),

    ("h3", "4.4.2 The Nepali Calendar and Panchang Subsystem"),
    ("p", "The calendar subsystem is the most domain-specific component of the application and the "
          "one least served by conventional framework patterns. The Bikram Sambat calendar is a "
          "solar calendar whose month lengths vary from year to year, so a conversion cannot be "
          "expressed as a single arithmetic offset. The service therefore carries a conversion "
          "table covering the Bikram Sambat years 2000 to 2099, in which each year is represented "
          "by its starting Gregorian date together with the length of each of its twelve months. "
          "Conversion proceeds by accumulating month lengths from the start of the reference year, "
          "and the inverse conversion searches the table for the year that contains the target "
          "date and then locates the month by subtraction."),
    ("p", "The calendar page renders a month as a grid in which each cell carries both the Bikram "
          "Sambat day and the Gregorian day, and marks cells that contain a festival, a tithi of "
          "note or a public holiday. Previous, current and next month navigation is implemented as "
          "query parameters rather than as client-side state, so that a particular month is a "
          "shareable address. The panchang service derives the five traditional elements of the "
          "day \u2014 tithi, nakshatra, yoga, karana and vara \u2014 together with the paksha and "
          "the ritu, and assembles them with sunrise and sunset information and the day's "
          "auspicious and inauspicious windows; where the underlying record for a day has not been "
          "materialised, the service falls back to a computed approximation rather than failing, "
          "so that the page is always populated. The muhurat page lists the auspicious windows "
          "recorded for the current month, grouped by category and ordered by start time, so that "
          "a household can identify a suitable window for a ceremony without consulting a printed "
          "patro."),
    ("figure", {"name": "02_calendar", "caption": "Figure 4.8: The monthly Bikram Sambat and Gregorian calendar grid, with festival and holiday markers."}),
    ("figure", {"name": "03_tithi", "caption": "Figure 4.9: The panchang and tithi page, presenting the five elements of the day with the day's timings."}),

    ("h3", "4.4.3 Identity and Account Management"),
    ("p", "The account controller owns the complete identity lifecycle and is the second largest "
          "controller in the application. Registration begins with a choice between the two "
          "self-service account types, presented as two cards so that the distinction between a "
          "member and a service provider is explicit before any form is shown. That choice is "
          "carried into the registration form as a role parameter, and the form renders an "
          "additional section only when the pandit role has been selected. The registration post "
          "assigns the chosen role, creates the identity user and, when the pandit role was "
          "chosen, creates the associated pandit record. Because a newly registered pandit has not "
          "yet supplied the professional details that make a profile useful, the account is "
          "created with the approval flag unset and the user is redirected to the profile setup "
          "page rather than to the public site; this deliberately separates the act of creating an "
          "account from the act of publishing a profile, and is what allows an administrator to "
          "verify a pandit before the profile becomes visible to visitors."),
    ("p", "The sign-in action is the most security-sensitive page in the application. It is "
          "protected by an anti-forgery token, it returns a single generic message for every "
          "failure mode so that a response cannot be used to discover whether an account exists, "
          "and it honours the lockout policy configured at startup. On success, the action routes "
          "the principal by role: an administrator is sent to the administrative dashboard, and "
          "every other principal is sent to a safe local return address or, when none is present, "
          "to the appropriate default page for its role. Password management comprises a "
          "change-password flow for an authenticated user and a forgotten-password flow built on "
          "the identity provider's reset token, and profile management allows a user to review and "
          "edit the display name, address and contact details and to change the profile picture. A "
          "role-aware badge on the profile page states whether the account is a member, a pandit "
          "or an administrator, and the member actions on the page are hidden for the roles that "
          "cannot use them."),
    ("figure", {"name": "14_login", "caption": "Figure 4.12: The sign-in page, which serves every role and routes the principal after authentication."}),

    ("h3", "4.4.4 The Member Panel"),
    ("p", "The member panel is deliberately compact. Its purpose is to give a signed-in member one "
          "place from which to reach a booking, a conversation or a profile change, and to show at "
          "a glance what is outstanding. The dashboard presents the member's summary statistics "
          "and the most recent bookings, and links to the booking history, the message centre and "
          "the profile."),
    ("p", "Booking begins from a pandit's public profile, where a booking button is rendered only "
          "when the current principal is entitled to book. The form collects the service, the "
          "preferred date and time, the customer's name and telephone number, the address at which "
          "the ceremony is to be performed, and free-text notes; every field is validated on the "
          "server, and the service list is constrained to the services the selected pandit has "
          "actually declared. On submission the booking is persisted with a pending status, a "
          "notification is raised for the member, and the member is redirected to the booking "
          "detail page. The booking history lists every booking the member has made together with "
          "its current status, and allows a booking that has not yet been completed to be "
          "cancelled. The review subsystem allows a member to submit one review per pandit; a "
          "submitted review is stored with the approval flag unset so that an administrator "
          "moderates it before it appears on the pandit's public profile, because a public rating "
          "is the single most consequential piece of user-generated content in the system and an "
          "unmoderated rating would allow a pandit's standing to be manipulated."),
    ("figure", {"name": "31_user_dashboard", "caption": "Figure 4.13: The member dashboard, summarising bookings and providing access to the member services."}),
    ("figure", {"name": "32_booking_form", "caption": "Figure 4.14: The puja booking form, with the pandit's declared services and the ceremony details."}),

    ("h3", "4.4.5 The Pandit Panel"),
    ("p", "The pandit panel is served by a dedicated controller and reuses the same shell as the "
          "administrative panel, with a sidebar whose entries are the pandit's own destinations, "
          "so that a pandit receives a consistent interface across the two panels without the two "
          "sharing any privileged action. The dashboard presents the profile card, the count of "
          "active services and the years of experience, together with a menu of the pandit's own "
          "tasks. The service management screen is the pandit's principal commercial surface: it "
          "lists every religious service in the catalogue with a checkbox and a price field, so "
          "that a pandit declares which services are offered and at what price. Saving the form "
          "replaces the pandit's rows in the join table wholesale, which keeps the operation "
          "idempotent, since submitting the same form twice produces the same state rather than "
          "duplicating rows. A newly registered pandit who has not yet been approved is held at a "
          "pending-approval page rather than being shown a dashboard that would only fail; the "
          "page explains the state of the account, restates what the administrator must verify, "
          "and offers the profile setup screen so that the pandit can complete the professional "
          "details while waiting."),
    ("figure", {"name": "39_pandit_dashboard", "caption": "Figure 4.15: The pandit dashboard, presenting the profile summary, service count and task menu."}),

    ("h3", "4.4.6 The Administrative Panel"),
    ("p", "The administrative panel is the largest single component of the application, at "
          "approximately 1,400 lines and sixty-six action methods. It aggregates every content "
          "management surface, the user and pandit administration surfaces, the moderation queues "
          "and the administrator management screens. Its action inventory is summarised in Table "
          "4.5."),
    ("table", {
        "caption": "Table 4.5: Administrative Controller Action Inventory",
        "widths": [1.7, 4.5],
        "headers": ["Group", "Actions"],
        "rows": [
            ("Dashboard", "Dashboard, with independent booking-year and user-year chart selectors"),
            ("Users", "Users, UserProfile, UserRoles, DeleteUser"),
            ("Administrators", "Admins, AdminCreate, DeleteAdmin, ManagePermissions, SavePermissions, ToggleAdmin"),
            ("Pandits", "Pandits, ToggleVerify, ToggleAvailable, ApprovePandit, RejectPandit, DeletePandit, MessagePandit"),
            ("Bookings", "Bookings, BookingDetails, SetBookingStatus, BookingDelete"),
            ("Festivals", "Festivals, FestivalCreate, FestivalEdit, FestivalView, FestivalDelete"),
            ("Puja guides", "Pujas, PujaCreate, PujaView, PujaEdit, PujaToggle, PujaDelete"),
            ("Mantras", "Mantras, MantraCreate, MantraView, MantraEdit, MantraToggle, MantraDelete"),
            ("Reviews", "Reviews, ToggleReview, ReviewReply, ReviewDelete"),
            ("Notifications", "Notifications, NotificationCompose, SendNotification, NotificationDelete"),
            ("Contact messages", "ContactMessages, ToggleContactRead, ContactReply, ContactDelete"),
            ("Newsletters", "Newsletters, NewsletterToggle, NewsletterDelete"),
            ("Own account", "Profile, EditProfile, ChangePassword"),
        ]
    }),
    ("p", "The dashboard presents the platform's key counts as clickable statistic cards, each of "
          "which navigates to the corresponding list, and two monthly charts \u2014 one for "
          "bookings and one for user registrations \u2014 each with its own independent year "
          "selector. The independence of the two selectors was a deliberate correction: an earlier "
          "version shared a single year parameter between the two charts, so changing the year on "
          "one chart silently changed the other. The dashboard also lists the most requested "
          "services, resolved to their corresponding puja guides so that the entry is actionable "
          "rather than merely informative."),
    ("figure", {"name": "17_admin_dashboard", "caption": "Figure 4.16: The administrative dashboard, with linked statistic cards, independent monthly charts and popular services."}),
    ("p", "Pandit administration is organised around two tabs. The pending tab lists every pandit "
          "whose profile has not yet been approved, and offers approval, rejection, a message "
          "action and a link to the public profile so that the administrator can inspect what the "
          "visitor would see. The approved tab lists the verified pandits and offers the "
          "verification and availability toggles. Both tabs support search by name and filtering "
          "by location and service. Festival management provides the full create, read, update and "
          "delete cycle, with search and category filtering above the list and a combined create "
          "and edit form that accepts a photograph upload as well as the textual content; the puja "
          "guide and mantra modules mirror it, adding an activation toggle that allows an entry to "
          "be withdrawn from the public site without being deleted."),
    ("p", "Photograph upload is worth describing because it is the point at which the application "
          "accepts a file from a client. The form is posted as multipart data, the uploaded file "
          "is validated against an extension allow-list before anything is written, and the file "
          "is then stored in a fixed directory under a name derived from the entity identifier "
          "rather than from the client-supplied filename. The stored relative path is written to "
          "the entity, and the previous file is removed when a new photograph replaces it. The "
          "implementation of this feature surfaced an instructive framework trap, recorded in "
          "Chapter 6, in which the inherited file helper on the controller shadows the file system "
          "type of the same name."),
    ("figure", {"name": "38_admin_pandits_pending", "caption": "Figure 4.17: The pandit verification queue, listing profiles awaiting approval with the approve and reject controls."}),
    ("p", "Review moderation lists every submitted review with its rating, its text, its approval "
          "state and the pandit to whom it refers; an administrator may approve or unapprove a "
          "review, delete it, or publish a reply that is displayed beneath the review on the "
          "pandit's public profile. The notification composer allows an administrator to send a "
          "message either to a single named user or to every user as a broadcast, which is the "
          "only route by which an administrator can reach the user base as a whole. The contact "
          "message inbox collects every enquiry submitted through the public contact form and "
          "allows an administrator to reply, which stores the reply against the message; the "
          "newsletter module lists the subscribers and allows each to be activated, deactivated "
          "or removed."),
    ("p", "Administrator management is restricted to the super-administrator. It lists every "
          "administrator account with a badge indicating the permissions held, and provides the "
          "screens to create an administrator, to grant or revoke individual permissions, and to "
          "enable or disable an account. The permission screen exists because a single "
          "administrative role proved too coarse in practice: a content editor should be able to "
          "maintain festivals without also being able to delete users."),
    ("figure", {"name": "25_admin_reviews", "caption": "Figure 4.19: Review moderation, with approval, reply and delete controls."}),

    ("h3", "4.4.7 The Messaging Subsystem"),
    ("p", "Messaging is modelled as a conversation between a member and a pandit, with messages "
          "belonging to a conversation. A conversation is created on demand: when a member "
          "requests a conversation with a particular pandit, the controller returns the existing "
          "conversation if one is present and creates one otherwise, so that a member and a pandit "
          "always share exactly one thread, which avoids the duplicate-thread problem that arises "
          "when conversation creation is not idempotent. The conversation list shows each thread "
          "with its counterpart, the most recent message and the count of unread messages, and the "
          "chat view renders the thread in order and marks the counterpart's messages as read when "
          "it is opened. Because both a member and a pandit may be the sender or the recipient of "
          "the same message, the chat view resolves the counterpart's identity relative to the "
          "current principal rather than storing a sender role on the message."),
    ("figure", {"name": "34_messages", "caption": "Figure 4.21: The message centre, listing conversations with their most recent message and unread counts."}),

    ("h3", "4.4.8 Pandit Discovery"),
    ("p", "Pandit discovery is the facility that turns the platform from a reference work into a "
          "marketplace. The search page filters the catalogue by religious service, by minimum "
          "rating, by maximum base price, by availability and by location, and combines those "
          "filters with a free-text search over the pandit's name and specialisations. The filters "
          "are expressed as query parameters and applied on the server, so a filtered result set "
          "is a shareable address and the behaviour is identical regardless of the client. The "
          "public profile presents the provider's biography, experience, languages, location and "
          "declared services with their prices, together with the aggregate rating, the approved "
          "reviews and any administrative reply to a review, and carries the actions appropriate "
          "to the current principal: a booking button and a message button for a member, and an "
          "explanatory note for a principal whose role cannot book."),
    ("figure", {"name": "11_find_pandit", "caption": "Figure 4.22: Pandit search, with filtering by service, rating, price, availability and location."}),
    ("figure", {"name": "12_pandit_details", "caption": "Figure 4.23: The public pandit profile, with declared services, prices, ratings and approved reviews."}),

    ("h3", "4.4.9 Cross-Cutting Search"),
    ("p", "The search facility is a single action that adapts its scope to the caller's role. For "
          "an administrator it searches users, bookings and contact messages in addition to the "
          "public content; for a member it searches the public content together with the member's "
          "own bookings and conversations; and for every signed-in principal it searches the "
          "public content tables. The results are grouped by entity type and rendered as a single "
          "result list with a link to each matching record. Scoping the search by role rather than "
          "offering one unrestricted search was a deliberate decision, because a global search "
          "over personal records would constitute an authorization bypass by another name."),

    ("h3", "4.4.10 Database Schema, Migrations and Seeding"),
    ("p", "The schema was evolved through a chain of ten migrations, each of which has a matching "
          "designer file and contributes to a shared model snapshot. The chain is recorded in "
          "Table 4.6, and its shape tells the story of the project: the first migration "
          "establishes the domain, the middle migrations add features, and the later migrations "
          "refine the moderation, permission and messaging models as the requirements became "
          "clearer."),
    ("table", {
        "caption": "Table 4.6: Database Migration Chain",
        "widths": [0.8, 2.6, 2.8],
        "headers": ["Sequence", "Migration", "Purpose"],
        "rows": [
            ("1", "InitialCreate", "Identity schema and the complete core domain: pandits, religious services, bookings, reviews, festivals, puja guides, mantras, calendar dates, muhurats, holidays and notifications"),
            ("2", "MessagingSystem", "Conversations and messages"),
            ("3", "ContactAndNewsletter", "Contact messages and newsletter subscribers"),
            ("4", "AddProfilePicture", "Profile picture reference on the user"),
            ("5", "AddPanditIsApproved", "The pandit approval flag separating registration from publication"),
            ("6", "AddUserPermissions", "The administrator permission overlay"),
            ("7", "ReviewTypesAndReplies", "Review type discriminator and the administrative reply field"),
            ("8", "AddNotificationRecipientType", "Recipient typing for notifications"),
            ("9", "AddNotificationIsSystem", "The system-notification flag"),
            ("10", "AddContactMessageReply", "The reply field on a contact message"),
        ]
    }),
    ("p", "Data seeding runs on every application start, idempotently, after the migration step. It "
          "ensures that the four roles exist, ensures that the administrator account exists and "
          "holds the super-administrator role, and seeds the demonstration content only when the "
          "corresponding table is empty. This guard is what allows the application to be started "
          "repeatedly during development without duplicating content, and it is what makes the "
          "seeding safe to run on a database that already contains editorial work. The seeded "
          "baseline comprises twelve festivals, ten puja guides, ten mantras, eight pandits with "
          "thirty-five priced service entries, fourteen festival categories, sixty-one calendar "
          "dates and eight reviews."),

    ("h3", "4.4.11 The \u201cUse as a User\u201d Mode Switch"),
    ("p", "The platform's authorization model presents a genuine design tension. A pandit or an "
          "administrator is a member of the same community and may legitimately wish to book a "
          "pandit, yet granting the member features permanently by role would mean that a pandit "
          "signing in would be offered booking actions on every page, which contradicts the "
          "principle that a principal is only offered the actions appropriate to the current "
          "context. The resolution was an explicit, session-scoped mode switch. A pandit or "
          "administrator remains in their own panel by default and is offered a single control to "
          "enter member mode. Entering the mode sets a flag in the session; the flag is consulted "
          "by a single helper method that every gated view and action calls, and the member "
          "features then appear exactly as they would for a member. Leaving the mode clears the "
          "flag, and signing out clears it unconditionally so that a mode can never leak into a "
          "subsequent session in the same browser."),

    # ================= CHAPTER 5 =================
    ("newpage", None),
    ("h1", "CHAPTER 5: SKILLS AND KNOWLEDGE GAINED"),
    ("h2", "5.1 Technical Skills"),
    ("p", "ASP.NET Core MVC. The internship developed a working command of the framework: the "
          "relationship between controllers, actions and views; model binding and validation; "
          "dependency injection and service lifetimes; the configuration system and its precedence "
          "order; layout and partial view composition in Razor; and the middleware pipeline. The "
          "most valuable lesson was the significance of middleware ordering. Static file serving "
          "must occur before routing so that an asset request never enters the authorization "
          "pipeline; session must be available before authentication so that the current principal "
          "can be inspected; and authentication must precede authorization. Understanding why the "
          "order matters, rather than merely reproducing a template, is what allowed the pipeline "
          "to be designed deliberately."),
    ("p", "Entity Framework Core and database design. The intern gained practical experience of the "
          "object-relational mapper, including entity configuration through a fluent API, "
          "one-to-many and many-to-many relationships, the explicit join entity pattern for a "
          "relationship that carries data of its own, indexing for query performance, cascade and "
          "restrict delete behaviour, query composition with LINQ, and the migration workflow. A "
          "specific insight was the value of deriving the application context from the Identity "
          "context: it avoids a parallel user table, keeps authentication and application data "
          "consistent, and lets a single migration chain create the whole schema."),
    ("p", "Domain algorithm design. The Bikram Sambat conversion engine required the intern to "
          "translate a non-arithmetic, table-driven calendar into a data structure and an "
          "algorithm, and then to wrap that algorithm in a service with a stable interface. The "
          "intern learned to distinguish algorithmic reference data from transactional data, and "
          "to keep the former inside a service rather than exposing it as a set of database "
          "queries that every caller must understand."),
    ("p", "Authorization design. The most substantial intellectual contribution of the internship "
          "was the design of an authorization model that supports four roles sharing one codebase. "
          "The intern learned that role-based authorization, in which a role name maps to a fixed "
          "set of privileges, becomes insufficient once two of the roles need access to the same "
          "features under different circumstances, and that the remedy is to separate the role, "
          "which is durable, from the mode, which is contextual. The permission overlay for "
          "administrators was a second application of the same insight: a single administrative "
          "role proved too coarse, so a permission set was added without changing the role model."),
    ("p", "Application security. The internship provided concrete experience with a range of "
          "controls: password and lockout policy, anti-forgery tokens, uniform responses to "
          "prevent user enumeration, role and permission checks at the action boundary, ownership "
          "checks before returning a record, output encoding, upload validation and safe file "
          "naming, and the deliberate redirection of authentication failures to the application's "
          "own pages. The intern learned that a security control is only as strong as its default "
          "behaviour, and that an error path which discards the error is worse than no error path "
          "at all."),
    ("p", "Responsive interface engineering. Building a design system rather than importing one "
          "taught the intern to reason about layout in terms of tokens, scales and breakpoints, "
          "and to treat accessibility as a functional requirement. The specific techniques "
          "practised included CSS custom properties for theming, a fluid grid that reflows from "
          "four columns to one, a horizontally scrollable container for wide tables, a focus trap "
          "in the navigation drawer, and a reduced-motion media query that disables the reveal "
          "animations for users who have requested it."),
    ("p", "Defect diagnosis, verification and documentation. Perhaps the most transferable "
          "technical skill acquired was the habit of verifying outcomes against the underlying "
          "system rather than trusting a success message: the newsletter defect was only "
          "understood after the exact failing input was reproduced, and the session-mode leak was "
          "only confirmed by reading the session back. This taught the intern to ask what evidence "
          "would falsify a claim of success, and then to obtain that evidence. Maintaining a "
          "written project memory throughout the placement, and writing the architecture document "
          "at the end, taught the intern to express design intent precisely; producing the "
          "documentation also forced a re-examination of the code that surfaced inconsistencies "
          "not apparent during implementation."),
    ("h2", "5.2 Soft Skills"),
    ("p", "Communication. Explaining the calendar conversion and the role and mode model to the "
          "project manager required the intern to articulate an abstract design in concrete terms. "
          "The need to make the model legible to others was itself a design pressure: it "
          "contributed to the decision to encapsulate the mode rule in a single helper with a "
          "clear contract, rather than distributing the condition across dozens of views."),
    ("p", "Time management and discipline. Working to weekly increments imposed a rhythm of "
          "planning, delivery and review. The intern learned to estimate work honestly, to surface "
          "blockers early rather than concealing them, and to reserve time for verification. The "
          "experience reinforced that a deadline is a serious professional commitment."),
    ("p", "Code review and receptiveness to feedback. Submitting work for review and receiving "
          "criticism on it was initially uncomfortable and ultimately valuable. The intern learned "
          "to separate criticism of the code from criticism of the author, and to treat review "
          "comments as information about the code's clarity rather than as a verdict on "
          "competence."),
    ("p", "Professional conduct. Working in a corporate environment for the first time, the intern "
          "learned the conventions of the workplace: punctuality, appropriate communication, "
          "respect for the boundaries of other people's work, and the importance of not exposing "
          "confidential material. The intern also learned to ask for help at the right moment "
          "\u2014 neither so early that the problem has not been attempted, nor so late that the "
          "schedule is endangered."),
    ("p", "Problem-solving under constraint. Several problems encountered during the internship had "
          "no straightforward answer in the available documentation, particularly the interaction "
          "between the framework's default identity interface and a project that does not use it, "
          "and the naming collision between an entity and a service. The intern learned to "
          "decompose such problems, to identify the precise mechanism of failure rather than the "
          "surface symptom, and to evaluate workarounds against the risk they introduce."),
    ("p", "Attention to detail across a large surface. An application of this size contains many "
          "places where a single omission is invisible until it is exercised. Maintaining "
          "consistency across eighty-six views and one hundred and thirty-one actions required "
          "systematic habits: applying a change everywhere it was required rather than where it "
          "was first noticed, and verifying the result by probing every route rather than the "
          "routes that were top of mind."),

    # ================= CHAPTER 6 =================
    ("newpage", None),
    ("h1", "CHAPTER 6: CHALLENGES AND SOLUTIONS"),
    ("p", "Nine significant challenges were encountered during the placement. Each is described "
          "below in terms of its symptom, its root cause and its resolution, and the set is "
          "summarised in Table 6.1."),
    ("p", "Challenge 1: Every role-protected page returned a server error."),
    ("p", "Requesting an administrative page while signed out, or as a principal without the "
          "required role, produced an HTTP 500 response instead of the expected redirect to the "
          "sign-in page, while the public pages were unaffected. The exception message identified "
          "the cause precisely: the default identity user interface requires a partial view that "
          "the project does not provide. The application registers the identity services through "
          "the default identity builder, which wires up the framework's built-in Razor Pages; when "
          "authorization failed, the framework attempted to redirect to those pages, and they "
          "could not render without the missing partial. The resolution was to configure the "
          "application cookie explicitly, pointing the sign-in and access-denied paths at the "
          "application's own routes, and to add the corresponding access-denied action and view. "
          "Verification consisted of probing the protected routes signed out, as a member and as "
          "an administrator. The general lesson is that adopting a framework service is not the "
          "same as adopting the framework's default user interface, and the boundary between the "
          "two must be configured explicitly."),
    ("p", "Challenge 2: A subscription form failed with a server error whenever the referrer header "
          "was absent."),
    ("p", "The newsletter form is embedded in the site footer and therefore present on every page. "
          "It worked when submitted from a browser but failed intermittently during automated "
          "testing. The cause was a subtle misunderstanding of the framework's string collection "
          "type: the handler read the referrer header and redirected the caller back to it, "
          "falling back to the site root when the header was absent, using the null-coalescing "
          "operator on the assumption that an absent header yields null. In fact the collection "
          "returns an empty string, so the fallback never fired and the handler attempted to "
          "redirect to an empty address. The resolution was to test for an empty value explicitly. "
          "Verification consisted of posting the form with and without a referrer header and "
          "confirming that both succeeded and that the subscriber row was written exactly once. "
          "The general lesson is that the shape of a framework's return value must be verified "
          "rather than assumed, because a plausible-looking defensive expression can be silently "
          "inert."),
    ("p", "Challenge 3: A session mode flag leaked across sign-ins."),
    ("p", "After a pandit entered member mode and signed out, the next principal to sign in on the "
          "same browser still appeared to be in member mode, which would have offered member "
          "actions to an account that had never requested them. Signing out terminated the "
          "authentication cookie but did not touch the session, and because the session is keyed "
          "to the browser rather than to the principal, the flag survived. The resolution was to "
          "remove the mode flag explicitly within the sign-out action, which was also wrapped so "
          "that it can never surface an error page, because a sign-out that appears to fail is "
          "worse for the user than one that quietly succeeds."),
    ("p", "Challenge 4: A naming collision between an entity and a service produced widespread "
          "compiler ambiguity."),
    ("p", "The many-to-many relationship between a pandit and a religious service carries a price "
          "and is therefore modelled as an explicit join entity, which was initially named "
          "PanditService. The solution also contains a service class of the same name, which "
          "encapsulates pandit search and retrieval. Once both existed the compiler reported an "
          "ambiguous reference wherever the identifier appeared, including places unrelated to the "
          "join entity. The resolution was to rename the join entity to PanditReligiousService "
          "while preserving its database table name through an explicit table mapping, so the fix "
          "required no migration. The lesson is that a domain entity and a service must not share "
          "a name, because both namespaces are in scope in most files of a layered application."),
    ("p", "Challenge 5: The file system type was shadowed by an inherited member of the same name."),
    ("p", "Implementing photograph upload required the controller to check whether a previous file "
          "existed and to delete it when a new one replaced it. The code compiled but the "
          "existence check always returned false and the deletion never occurred, leaving orphaned "
          "files on disk. The base controller class exposes a method named File, and that member "
          "shadows the file system type of the same name within the scope of the derived class, so "
          "the call resolved to the controller's helper rather than to the file system type. The "
          "resolution was to qualify the calls with the fully qualified file system type, verified "
          "by uploading a photograph, replacing it, and confirming that the previous file had been "
          "removed from disk as well as from the entity."),
    ("p", "Challenge 6: Administrative users were offered control over records that were not theirs "
          "to control."),
    ("p", "The administrative booking list initially carried a status selector and a delete action "
          "for every booking. During review it became clear that this was the wrong allocation of "
          "responsibility: the party who must accept or decline an engagement is the pandit, not "
          "the platform operator, and an administrator changing a booking status would be acting "
          "on behalf of a third party without their knowledge. The mutation controls were removed "
          "from the administrative list, leaving it read-only with navigable references to the "
          "related records, and moved into the pandit panel, where each action is verified to "
          "belong to the acting pandit before it is performed."),
    ("p", "Challenge 7: A chart filter silently changed a second chart."),
    ("p", "The administrative dashboard presents two monthly charts, one for bookings and one for "
          "user registrations, each with a year selector. Both were initially driven by a single "
          "year parameter, so changing the year on one chart also changed the other. The behaviour "
          "was not a crash but a quiet misrepresentation, which is the more dangerous class of "
          "defect. Each chart was given its own query parameter and its own set of available years "
          "in the view model, and each chart's navigation now preserves the other's selection."),
    ("p", "Challenge 8: Custom buttons ignored the small-size modifier."),
    ("p", "The design system defines its own button classes rather than extending the framework's "
          "button component, and the markup applied a small-size modifier to those buttons. The "
          "modifier had no effect because it was defined only for the framework's button class, so "
          "approximately forty controls rendered at full size. Defining the size modifiers "
          "explicitly for the custom button classes corrected every affected control at once. The "
          "lesson is that a convention borrowed from a framework carries no behaviour unless it is "
          "defined for the components that actually use it."),
    ("p", "Challenge 9: Verifying an application of this size without an automated test suite."),
    ("p", "The project had no automated test suite, and building one was outside the scope of the "
          "engagement, so verifying that a change had not broken something elsewhere had to be "
          "done by hand across a large surface. The resolution was a systematic, scripted approach "
          "to manual verification: a reusable script signs in, obtains an anti-forgery token from "
          "the same response that stored the session cookie, posts a form, and then queries the "
          "database directly to confirm that the expected rows exist. Every route was probed for "
          "its expected status code and the results recorded, so that a regression would be "
          "visible as a change in the record rather than as an impression."),
    ("table", {
        "caption": "Table 6.1: Defects Identified and Resolved",
        "widths": [0.35, 1.6, 1.9, 1.6, 1.75],
        "headers": ["#", "Symptom", "Root cause", "Fix", "Verification"],
        "rows": [
            ("1", "HTTP 500 on every role-protected page instead of a redirect",
             "The default identity interface was wired up, and its pages require a partial view the project does not provide",
             "Cookie authentication redirected to the application's own sign-in and access-denied pages; an access-denied action and view were added",
             "Probed the protected routes signed out, as a member and as an administrator; all three now behave as intended"),
            ("2", "Subscription form returned a server error when the referrer header was absent",
             "An absent header yields an empty string rather than null, so the null-coalescing fallback never fired and the redirect target was empty",
             "Explicit empty-value test with a fallback to the site root",
             "Posted with and without a referrer header; both succeeded and the subscriber row was written exactly once"),
            ("3", "Member mode persisted into the next sign-in on the same browser",
             "Sign-out cleared the authentication cookie but not the session flag",
             "The sign-out action removes the mode flag explicitly and is exception-proof",
             "Entered the mode, signed out, and confirmed that the anonymous session showed no member actions"),
            ("4", "Ambiguous reference reported throughout the solution",
             "A join entity and a service class shared the same identifier",
             "The join entity was renamed while its table mapping was preserved, so no migration was needed",
             "A clean build with no ambiguity warnings"),
            ("5", "Previous upload was never deleted and the existence check always failed",
             "The inherited controller member shadowed the file system type of the same name",
             "The calls were fully qualified to the file system type",
             "Uploaded a photograph, replaced it, and confirmed that the old file was removed from disk"),
            ("6", "Administrators could change the status of any booking",
             "Booking mutation was allocated to the platform operator rather than to the pandit",
             "The administrative list was made read-only and the controls were moved to the pandit panel with an ownership check",
             "Confirmed the controls are absent for administrators and present, scoped, for the owning pandit"),
            ("7", "Changing one dashboard chart's year changed the other chart",
             "Both charts shared a single year query parameter",
             "Each chart received its own parameter, its own year list and preservation of the other's selection",
             "Set the two years to different values and confirmed both selections were retained"),
            ("8", "About forty custom buttons rendered at full size",
             "The small-size modifier was defined only for the framework's button class, not the custom ones",
             "The modifier was defined for the custom button classes",
             "Confirmed the affected action rows render at the intended size"),
            ("9", "Manual verification was slow and error-prone across the whole application",
             "No automated test suite existed and building one was out of scope",
             "A scripted verification harness was built that posts real forms and reads the database back; every route was probed and recorded",
             "The recorded status codes and row counts provided a regression baseline for subsequent changes"),
        ]
    }),

    # ================= CHAPTER 7 =================
    ("newpage", None),
    ("h1", "CHAPTER 7: CONCLUSION AND RECOMMENDATIONS"),
    ("h2", "7.1 Conclusion"),
    ("p", "The internship at Texas Imaginology provided a complete cycle of professional software "
          "engineering, from requirement analysis through design, implementation, defect diagnosis "
          "and verification. The principal technical outcome was a working, locally deployed web "
          "platform that consolidates the Nepali religious calendar, festival and ritual "
          "knowledge, and pandit discovery into a single application, underpinned by a four-role "
          "authorization model that keeps one codebase coherent across four very different "
          "audiences. The platform was implemented in full: fourteen controllers and one hundred "
          "and thirty-one actions, twenty-five entities across ten migrations, eleven services, "
          "twenty view models and eighty-six views, supported by a custom responsive design system "
          "and a scripted verification harness."),
    ("p", "The internship also produced a concrete and durable lesson about the nature of "
          "verification. The most consequential defects found during the placement were not "
          "discovered by reading code but by comparing what the system reported with what the "
          "system had actually done. A subscription form that appeared to work failed whenever the "
          "browser omitted a header; a set of permissions that appeared to be enforced was "
          "allocated to the wrong party; a size modifier that appeared to be applied had never "
          "been defined. None of these would have been detected by a review that assumed the "
          "success path was correct. The habit of seeking independent evidence of an outcome, "
          "rather than trusting a success message, is the single most valuable professional "
          "practice acquired during the placement."),
    ("p", "Alongside the technical outcome, the internship developed a working command of a modern "
          "server-side technology stack, an understanding of how authorization and security "
          "controls compose into a defensible posture, and the collaborative and communicative "
          "habits required to work effectively within a small team on a shared codebase. The "
          "intern is satisfied that the objectives set out in Section 1.2 were met."),
    ("h2", "7.2 Recommendations to the Organization"),
    ("p", "The following recommendations are offered to Texas Imaginology on the basis of the "
          "experience of this placement."),
    ("bullets", [
        "Introduce automated integration tests for the authorization model and the booking "
        "workflow. Several of the defects described in Chapter 6 were silent failures in exactly "
        "these paths. Tests asserting that each role receives only its own navigation and its own "
        "data, and that a booking survives its full status lifecycle, would convert the "
        "verification discipline from a manual habit into a structural guarantee.",

        "Introduce a continuous-integration pipeline that builds the project and runs the test "
        "suite on every commit. The build is fast and clean, so the cost of the pipeline would be "
        "low and the benefit \u2014 catching a regression before it is demonstrated \u2014 would "
        "be immediate.",

        "Adopt a project convention for library and framework return values. Two of the defects "
        "described in Chapter 6 arose from an assumption about the shape of a value returned by "
        "the framework. A short written convention, requiring that the behaviour of a return type "
        "be verified before a defensive expression is built on it, would prevent a recurrence.",

        "Commission editorial review of the seeded content before public release. The "
        "demonstration content is structurally correct but is not an authoritative religious "
        "reference. Since the platform's credibility rests on the accuracy of its calendrical and "
        "procedural content, this is the highest-value non-engineering investment available.",

        "Consider a formal threat model. The security controls implemented are sound and were "
        "applied deliberately, but they were introduced in response to specific risks rather than "
        "derived from a systematic analysis. A lightweight threat model maintained alongside the "
        "code would identify gaps systematically rather than reactively.",

        "Plan the payment integration as a distinct workstream. The payment entity exists in the "
        "schema but has no surface, and settlement is currently arranged offline. Integrating a "
        "payment provider is not a small change: it introduces reconciliation, refunds and dispute "
        "handling, and it should be scoped and tested as its own increment.",
    ]),
    ("h2", "7.3 Recommendations to the Internship Programme"),
    ("bullets", [
        "The university is encouraged to continue offering an internship of this length. The depth "
        "of engagement required to reach a genuine understanding of an unfamiliar domain and to "
        "deliver a complete application is difficult to achieve in a shorter placement.",

        "Coursework in secure software development, and specifically in authorization models "
        "beyond simple role-based access control, would have prepared the intern better for the "
        "central design problem of this project. Introducing the separation of durable roles from "
        "contextual modes as a taught topic is recommended.",

        "Greater emphasis on testing and verification practice, including the design of tests for "
        "negative and failure paths, would align academic preparation more closely with "
        "professional expectations. The defects that mattered most in this placement were all "
        "failures of a negative path.",

        "Encouraging students to maintain a written engineering log during the placement would "
        "improve the quality of the final report and would cultivate a habit of reflective "
        "practice that is valuable throughout a career.",
    ]),

    # ================= REFERENCES =================
    ("newpage", None),
    ("h1", "REFERENCES"),
    ("refs", [
        "Anderson, R. (2020). Security engineering: A guide to building dependable distributed systems (3rd ed.). Wiley.",
        "Duckett, J. (2014). HTML and CSS: Design and build websites. Wiley.",
        "Evans, E. (2003). Domain-driven design: Tackling complexity in the heart of software. Addison-Wesley.",
        "Fielding, R. (2000). Architectural styles and the design of network-based software architectures (Doctoral dissertation). University of California, Irvine.",
        "Fowler, M. (2002). Patterns of enterprise application architecture. Addison-Wesley.",
        "Freeman, A. (2022). Pro ASP.NET Core 6: Develop cloud-ready web applications using MVC, Blazor, and Razor Pages (9th ed.). Apress.",
        "Gamma, E., Helm, R., Johnson, R., & Vlissides, J. (1994). Design patterns: Elements of reusable object-oriented software. Addison-Wesley.",
        "Microsoft. (2026). ASP.NET Core documentation. Microsoft Learn. https://learn.microsoft.com/aspnet/core",
        "Microsoft. (2026). Entity Framework Core documentation. Microsoft Learn. https://learn.microsoft.com/ef/core",
        "Microsoft. (2026). Introduction to Identity on ASP.NET Core. Microsoft Learn. https://learn.microsoft.com/aspnet/core/security/authentication/identity",
        "Microsoft. (2026). Razor syntax reference for ASP.NET Core. Microsoft Learn. https://learn.microsoft.com/aspnet/core/mvc/views/razor",
        "Nielsen, J. (1993). Usability engineering. Morgan Kaufmann.",
        "OWASP Foundation. (2025). OWASP Top 10:2021 \u2014 The ten most critical web application security risks. https://owasp.org/Top10/",
        "OWASP Foundation. (2025). OWASP Application Security Verification Standard. https://owasp.org/www-project-application-security-verification-standard/",
        "Saltzer, J. H., & Schroeder, M. D. (1975). The protection of information in computer systems. Proceedings of the IEEE, 63(9), 1278\u20131308. https://doi.org/10.1109/PROC.1975.9939",
        "Texas Imaginology. (2026). DharmaPatro: system architecture and development notes [Internal technical documentation]. Kathmandu, Nepal.",
        "World Wide Web Consortium. (2018). Web Content Accessibility Guidelines (WCAG) 2.1. https://www.w3.org/TR/WCAG21/",
    ]),
]

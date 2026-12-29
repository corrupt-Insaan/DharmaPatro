# -*- coding: utf-8 -*-
"""Report content - Part 1: front matter, Chapter 1-3."""

STUDENT = "Basanta Koirala"
LCID = "LC00017002266"
COMPANY_SUP = "Er. Manish Karki"
COLLEGE_SUP = "Mr. Durganand Panjiyar"

PROJECT = "DharmaPatro"
PROJECT_LONG = ("Design and Implementation of DharmaPatro: A Nepali Religious Services, "
                "Festival and Pandit-Booking Web Platform")

BLOCKS = [
    # ================= COVER =================
    ("cover_title", "DHARMAPATRO"),
    ("cover_sub", "A NEPALI RELIGIOUS SERVICES, FESTIVAL AND PANDIT-BOOKING PLATFORM"),
    ("cover_small", "AT"),
    ("cover_small", "TEXAS IMAGINOLOGY"),
    ("cover_name", STUDENT),
    ("cover_small", "(LCID: " + LCID + ")"),
    ("cover_gap", None),
    ("cover_decl", "FINAL YEAR INTERNSHIP REPORT SUBMITTED IN PARTIAL FULFILMENT FOR THE "
                   "DEGREE OF BACHELOR (HONOURS) OF INFORMATION TECHNOLOGY"),
    ("cover_small", "FACULTY OF COMPUTER SCIENCE IN MULTIMEDIA"),
    ("cover_small", "LINCOLN UNIVERSITY COLLEGE"),
    ("cover_small", "MALAYSIA"),
    ("cover_gap", None),
    ("cover_small", "SEPTEMBER, 2026"),

    # ================= INNER TITLE =================
    ("newpage", None),
    ("inner_title", PROJECT_LONG),
    ("inner_center", "LINCOLN UNIVERSITY COLLEGE"),
    ("inner_center", "Texas College of Management & IT"),
    ("inner_center_b", "INTERNSHIP REPORT"),
    ("inner_center", "Submitted in Partial Fulfillment of the Requirements for the Degree of"),
    ("inner_center_b", "Bachelor of Information Technology (BIT)"),
    ("inner_gap", None),
    ("inner_table", {
        "rows": [
            ("Submitted By", STUDENT),
            ("LCID", LCID),
            ("Program", "Bachelor of Information Technology (BIT)"),
            ("Semester / Year", "8th / 2026"),
            ("Internship Organization", "Texas Imaginology, Siphal, Chabahil, Kathmandu, Nepal"),
            ("Internship Duration", "15 July 2026 to 16 September 2026"),
            ("Supervisor (Company)", COMPANY_SUP + ", Internship Supervisor"),
            ("Supervisor (College)", COLLEGE_SUP + ", Internal Supervisor"),
            ("Submission Date", "18 September 2026"),
        ]
    }),

    # ================= RECOMMENDATION =================
    ("newpage", None),
    ("h1", "RECOMMENDATION"),
    ("p", "The internship programme of the Bachelor of Information Technology (BIT) programme "
          "requires every student to complete a supervised placement in an information technology "
          "organisation and to document the professional experience gained. This report has been "
          "prepared by " + STUDENT + " in partial fulfilment of that requirement."),
    ("p", "The student was placed with the software development team of Texas Imaginology, "
          "Kathmandu, for a period of nine weeks, and was assigned the design and implementation "
          "of the DharmaPatro platform. The work described in this report was carried out under "
          "the technical direction of the company supervisor and the academic supervision of the "
          "internal supervisor, and it was reviewed at weekly intervals throughout the placement."),
    ("p", "On the basis of the work examined, the student is recommended for the award of the "
          "marks associated with the internship report as prescribed by the Department of "
          "Computer Science."),
    ("sig_gap", None),
    ("sig_pair", [
        "(Mr. Dipak Adhikari)\nInternal Supervisor",
        "(Dr. ABC)\nExternal Supervisor",
    ]),

    # ================= CERTIFICATION =================
    ("newpage", None),
    ("h1", "CERTIFICATION"),
    ("p", "This is to certify that the internship report submitted by " + STUDENT + " has been "
          "examined and is found to be satisfactory in scope and quality as a partial fulfilment "
          "of the requirement for the degree of Bachelor of Information Technology."),
    ("p", "The specification of the certification shall be as given below:"),
    ("sig_gap", None),
    ("cert_table", {
        "rows": [
            ("(Mr. Dipak Adhikari)\nInternal Supervisor", "(Dr. ABC)\nExternal Supervisor"),
            ("Prof. Dr. Govinda Prasad Acharya\nChairperson, RDSC",
             "(Dr. Suman Thapaliya)\nDirector / Department Head"),
            ("Ms. Sarala Karki\nResearch Learning & Development", ""),
        ]
    }),

    # ================= DECLARATION =================
    ("newpage", None),
    ("h1", "DECLARATION OF AUTHENTICITY"),
    ("p", "I hereby declare that the internship report entitled \u201c" + PROJECT_LONG +
          "\u201d is submitted to the Office of the Dean, Lincoln University. It is my own original "
          "work and any assistance that I received while preparing this report is fully "
          "acknowledged and disclosed in the report. This report has been prepared under the "
          "prescribed format for the purpose of partial fulfilment of the requirement for the "
          "degree of Bachelor of Information Technology under the Faculty of Computer Science, "
          "Lincoln University, and will not be used for other purposes. I alone am responsible for "
          "any deficiencies that may remain in this report."),
    ("sig_gap", None),
    ("sig_block", "..............\n" + STUDENT + "\nLCID: " + LCID +
                  "\nTexas College of Management and IT\nLincoln University"),

    # ================= ACKNOWLEDGEMENTS =================
    ("newpage", None),
    ("h1", "ACKNOWLEDGEMENTS"),
    ("p", "It is a great pleasure for me to submit this report on the development of the "
          "DharmaPatro platform at Texas Imaginology as a part of my internship paper for the "
          "Bachelor of Information Technology programme."),
    ("p", "I am grateful to my company supervisor, " + COMPANY_SUP + ", for continuous guidance, "
          "useful critique and constructive recommendations throughout the placement and in the "
          "preparation of this report. I also thank the development team at Texas Imaginology for "
          "the code reviews and technical discussions that shaped the architecture described here."),
    ("p", "I extend my sincere thanks to my college supervisor, " + COLLEGE_SUP + ", Internal "
          "Supervisor, and to the faculty of Texas College of Management and IT for their academic "
          "direction. Finally, I thank my family and friends for their constant encouragement and "
          "support."),
    ("sig_gap", None),
    ("sig_block", "Sincerely,\n" + STUDENT + "\nLCID: " + LCID +
                  "\nTexas College of Management and IT\nLincoln University"),

    # ================= TOC =================
    ("newpage", None),
    ("h1_nolist", "TABLE OF CONTENTS"),
    ("toc", None),

    # ================= LIST OF FIGURES =================
    ("newpage", None),
    ("h1", "LIST OF FIGURES"),
    ("toc_figures", None),

    # ================= LIST OF TABLES =================
    ("newpage", None),
    ("h1", "LIST OF TABLES"),
    ("toc_tables", None),

    # ================= ABBREVIATIONS =================
    ("newpage", None),
    ("h1", "ABBREVIATIONS AND ACRONYMS"),
    ("plain_table", {
        "widths": [1.6, 4.4],
        "headers": ["Abbreviation", "Expansion"],
        "rows": [
            ("API", "Application Programming Interface"),
            ("ASP.NET", "Active Server Pages .NET"),
            ("BIT", "Bachelor of Information Technology"),
            ("BS", "Bikram Sambat (Nepali calendar era)"),
            ("CRUD", "Create, Read, Update, Delete"),
            ("CSS", "Cascading Style Sheets"),
            ("CSRF", "Cross-Site Request Forgery"),
            ("DI", "Dependency Injection"),
            ("EF Core", "Entity Framework Core"),
            ("HTML", "HyperText Markup Language"),
            ("HTTP", "HyperText Transfer Protocol"),
            ("IDOR", "Insecure Direct Object Reference"),
            ("JSON", "JavaScript Object Notation"),
            ("LCID", "Lincoln College Identification"),
            ("LINQ", "Language Integrated Query"),
            ("MVC", "Model-View-Controller"),
            ("ORM", "Object-Relational Mapper"),
            ("REST", "Representational State Transfer"),
            ("SEO", "Search Engine Optimisation"),
            ("SQL", "Structured Query Language"),
            ("TLS", "Transport Layer Security"),
            ("UI", "User Interface"),
            ("UX", "User Experience"),
        ]
    }),

    # ================= EXECUTIVE SUMMARY =================
    ("newpage", None),
    ("h1", "EXECUTIVE SUMMARY"),
    ("p", "This report documents a nine-week internship at Texas Imaginology, a Kathmandu-based "
          "software company, during which the intern designed and implemented DharmaPatro, a web "
          "platform that brings the Nepali religious calendar, festival knowledge, ritual guidance "
          "and pandit booking together in a single application. The platform addresses a "
          "fragmented domain: information about Nepali festivals, tithi and auspicious timings is "
          "scattered across printed calendars and social media, written procedures for puja and "
          "vrata are inconsistently recorded, and finding a pandit for a ceremony depends on "
          "personal contacts. DharmaPatro consolidates these into one verified, searchable service "
          "with four audiences: visitors who read content, members who book pandits, pandits who "
          "publish services and manage bookings, and administrators who curate the content."),
    ("p", "Delivery used ASP.NET Core MVC on .NET 10, Entity Framework Core 10 against SQL Server, "
          "and ASP.NET Core Identity. The intern implemented the domain model, the Bikram Sambat "
          "to Gregorian calendar engine, the panchang and muhurat services, the public content "
          "modules, the booking workflow, the messaging subsystem, the review system, three "
          "role-specific panels, a permission-based administrative panel, a role-scoped search "
          "facility and a custom responsive design system. The finished application comprises "
          "fourteen controllers, one hundred and thirty-one action methods, twenty-five entities, "
          "eleven services, twenty view models, eighty-six Razor views and ten applied migrations."),
    ("p", "Several defects were diagnosed and corrected. The most significant was a server error "
          "on every role-protected page, caused by the framework's default identity interface "
          "requiring a partial view the project did not provide. Others included a subscription "
          "form that failed when the browser omitted the referrer header, a session mode flag "
          "that leaked across logins, and a silent naming collision between a join entity and a "
          "service class. Each was reproduced, diagnosed to its root cause, corrected and verified "
          "against a running instance of the application. The principal professional lesson of the "
          "placement was that a success message is not evidence of success: verifying an outcome "
          "independently, against the database or the rendered response rather than a log line, was "
          "the practice that exposed the most consequential defects and is the practice this "
          "report recommends most strongly."),

    # ================= CHAPTER 1 =================
    ("newpage", None),
    ("h1", "CHAPTER 1: INTRODUCTION"),
    ("h2", "1.1 Background of the Study"),
    ("p", "An internship is a pre-professional experience that provides an opportunity to gain "
          "relevant knowledge and skills prior to starting a particular career field. Internships "
          "are relatively short-term in nature, with the primary focus on obtaining job training "
          "and on applying what has been learned in the classroom to the real world. Interns "
          "generally work under a supervisor who assigns specific tasks and evaluates the intern's "
          "overall work. The programme is designed to let students explore the links between "
          "academic preparation and field work, to consolidate a theoretical foundation through "
          "practical experience, and to acquire transferable skills in communication, teamwork, "
          "management and problem-solving."),
    ("p", "Higher education in information technology increasingly recognises that software "
          "engineering is not a solitary activity. The professional world is organised around "
          "teams, code review, version control, shared conventions and layered responsibility. "
          "This internship was therefore undertaken as a genuine engineering engagement rather "
          "than an academic exercise: the software produced is a working, locally deployed "
          "application with a real domain model, real authorization rules and real defects that "
          "had to be diagnosed and corrected."),
    ("p", "The specific domain of the placement was Nepali religious and cultural practice. "
          "Practising Hindus in Nepal depend on three kinds of information that are today spread "
          "across disconnected sources. The first is calendrical: which day of the Bikram Sambat "
          "month it is, what tithi and nakshatra apply, and which timings are auspicious for a "
          "given activity. The second is procedural: what a particular puja requires, what the "
          "samagri is, which mantra accompanies it, and how a vrata is observed. The third is "
          "personal: how to find a qualified pandit for a ceremony such as a griha pravesh, a "
          "wedding or a shraddha, and how to agree the date, place and price. DharmaPatro was "
          "conceived as a single platform that addresses all three."),
    ("h2", "1.2 Objectives of the Internship"),
    ("p", "The internship was undertaken with the following objectives:"),
    ("bullets", [
        "To relate theoretical knowledge of software engineering, database systems and web "
        "technologies to a production-style application with real users, real data and real "
        "authorization requirements, and to develop competence in the ASP.NET Core MVC framework, "
        "the Entity Framework Core object-relational mapper and SQL Server database design, "
        "including the migration workflow used to evolve a live schema.",

        "To gain hands-on experience in the design and implementation of a multi-role web "
        "application, specifically one in which four distinct user categories share a single "
        "codebase but must be presented with different navigation, different data and different "
        "privileges, and to apply application security controls in practice, including "
        "authentication, password and lockout policy, anti-forgery protection, role-based "
        "authorization, and the safe handling of user-uploaded files.",

        "To design and implement a domain-specific algorithm rather than a purely conventional "
        "business flow, namely the conversion between the Bikram Sambat and Gregorian calendars "
        "and the derivation of panchang and muhurat information from it.",

        "To experience professional software development practice, including requirement "
        "analysis, incremental delivery in weekly cycles, code review, defect diagnosis and "
        "verification, and the documentation of system architecture for future maintainers.",

        "To develop the soft skills expected of a professional developer, including time "
        "management, written and verbal technical communication, and the discipline of verifying "
        "work rather than assuming it.",
    ]),
    ("h2", "1.3 Scope and Limitations"),
    ("p", "The scope of this report covers the complete DharmaPatro web application as delivered "
          "at the end of the placement: the domain model and its persistence; the Bikram Sambat "
          "and Gregorian calendar conversion service and the panchang and muhurat services built "
          "upon it; the public content modules for festivals, puja guides and mantras; the pandit "
          "discovery facility; the identity subsystem; the booking workflow; the review and "
          "messaging subsystems; the member, pandit and administrative panels; the role-scoped "
          "search facility; the application startup pipeline; the responsive design system; and "
          "the database schema with its migration chain and seeding routine."),
    ("p", "The following limitations apply. First, the system was developed and verified in a "
          "local development environment, running on the loopback interface against a local SQL "
          "Server instance; it had not been deployed to a public production server at the time of "
          "writing, so production-specific behaviour such as HTTPS enforcement and secure-cookie "
          "policy was configured but could not be exercised end to end. Second, the payment entity "
          "exists in the schema but no payment gateway is integrated; bookings are confirmed by "
          "the pandit and settled offline."),
    ("p", "Third, the calendar conversion tables cover the Bikram Sambat years 2000 to 2099, which "
          "is sufficient for the intended lifetime of the data set but is not unbounded. Fourth, "
          "the seeded content for festivals, puja guides and mantras is representative "
          "demonstration data rather than an authoritative religious reference, and is intended to "
          "be replaced by editorial content before public release. Fifth, security testing was "
          "performed at the level of code review and targeted manual probing rather than by an "
          "independent third party, so the security posture described reflects the developer's own "
          "assessment. Finally, no native or hybrid mobile application was built; the platform is "
          "a server-rendered web application with a responsive presentation layer."),

    # ================= CHAPTER 2 =================
    ("newpage", None),
    ("h1", "CHAPTER 2: ORGANIZATION PROFILE"),
    ("h2", "2.1 Overview of the Organization"),
    ("p", "Texas Imaginology is a software development company based in Kathmandu, Nepal. It "
          "operates as a private firm serving clients with services including web design, web "
          "development, search engine optimisation, graphic design and web analytics. The company "
          "was established with the aim of advancing the growing prospect of information "
          "technology in Nepal by providing qualitative training, developing web-based and "
          "desktop-based applications, and delivering data-entry and design services."),
    ("p", "The company builds software products for clients and provides technical solutions for "
          "students undertaking final-year projects. It employs designers, software engineers and "
          "content specialists who together form one of the custom software development teams in "
          "Kathmandu working on software development outsourcing. It offers software and "
          "content-management services across multiple industries and provides practical, "
          "pragmatic solutions to the challenges those clients face. Getting software into the "
          "hands of its users is the single goal that drives the organisation, and its mix of "
          "design, development, content, testing and deployment skills allows it to cover that "
          "goal in one place."),
    ("p", "The intern was placed with the software development team and worked under the technical "
          "direction of the project manager and the administrative supervision of the internship "
          "supervisor. The engagement was structured so that the intern owned a complete vertical "
          "slice of a product rather than isolated tasks, which meant taking responsibility for "
          "requirement interpretation, data modelling, implementation, verification and "
          "documentation of the same system."),
    ("table", {
        "caption": "Table 2.1: Contact Information of Texas Imaginology",
        "widths": [2.0, 4.2],
        "headers": ["Item", "Detail"],
        "rows": [
            ("Name of the firm", "Texas Imaginology"),
            ("Address", "Siphal, Chabahil, Kathmandu, Nepal"),
            ("Type of firm", "Private"),
            ("Contact person", COMPANY_SUP + ", Internship Supervisor"),
            ("Project manager", COMPANY_SUP),
            ("Team", "Software Development Team"),
        ]
    }),
    ("table", {
        "caption": "Table 2.2: Duration and Terms of the Internship",
        "widths": [2.4, 3.8],
        "headers": ["Particular", "Detail"],
        "rows": [
            ("Start date of the internship", "15 July 2026"),
            ("End date of the internship", "16 September 2026"),
            ("Total duration", "9 weeks"),
            ("Position", "Full-Stack .NET Developer"),
            ("Company mentor", COMPANY_SUP + ", Project Manager"),
            ("Company supervisor", COMPANY_SUP + ", Internship Supervisor"),
            ("College supervisor", COLLEGE_SUP + ", Internal Supervisor"),
            ("Working hours", "12:00 to 16:00"),
            ("Working days", "6 days per week"),
        ]
    }),
    ("h2", "2.2 Mission, Vision, and Services"),
    ("p", "The mission of Texas Imaginology is to deliver reliable, well-engineered software and "
          "to develop the technical capability of the people who build it. The company's vision is "
          "to contribute to the growth of the Nepali information technology sector by producing "
          "software that meets international standards of quality while remaining grounded in "
          "local needs. The principal services offered by the organisation are summarised below."),
    ("p", "Website design and development. The company provides professional website design, "
          "development and maintenance services, undertaking projects on every platform and of "
          "any complexity using current technologies and industry trends."),
    ("p", "Search engine optimisation. The company assists clients in increasing visitor traffic "
          "to their websites by applying strategies and techniques that obtain high-ranking "
          "placement in the search result pages of major search engines."),
    ("p", "Graphic design. Graphic design is the process of visual communication and "
          "problem-solving through the correct use of typography, space and colour. The company "
          "provides logo design, planning, analysis, logical design, physical design, "
          "implementation and maintenance services."),
    ("p", "Web development and analytics. The company specialises in web development, transforming "
          "complex business logic into a usable web experience, and analyses and monitors whether "
          "website pages are functioning properly and which areas of a site are popular."),
    ("p", "Academic and final-year project support. The company provides technical guidance and "
          "development support for students building final-year projects. The DharmaPatro platform "
          "described in this report was developed under this service line, as a product engagement "
          "with an educational component rather than as a purely commercial contract."),
    ("h2", "2.3 Organizational Structure"),
    ("p", "Texas Imaginology operates a hierarchical organisational structure with distinct "
          "departments that coordinate to deliver the business process. The Chief Executive "
          "Officer is responsible for directing the operations and technology teams so that sound "
          "decisions are made and better outcomes are achieved for the business. The Chief "
          "Technology Officer is responsible for the technology vision and the development effort "
          "that delivers high-quality and cost-effective services and solutions. The Chief "
          "Operating Officer is responsible for operational management."),
    ("p", "Under the supervision of the project manager there are three functional teams. The "
          "management team is responsible for the overall management of the firm, with the Chief "
          "Executive Officer executing the plans and policies of the firm, the managing director "
          "implementing company policy and developing strategic plans, and the finance director "
          "preparing strategic plans and policies for finance. The software development team is "
          "responsible for development-related tasks under the supervision of the Chief Technology "
          "Officer, the product manager and the project manager; coding, designing and database "
          "design are among the tasks performed by this team. The software deployment technical "
          "team is responsible for testing, deployment and analysis of software during and after "
          "development, and comprises software testers, quality controllers, quality assurance "
          "personnel, technical engineers and technical support staff."),
    ("p", "The intern reported into the software development team and was accountable to the "
          "project manager for delivery and to the internship supervisor for professional conduct "
          "and reporting. Work was assigned as a product backlog rather than as a set of isolated "
          "exercises, and the intern attended the team's daily stand-up discussion and the weekly "
          "review."),

    # ================= CHAPTER 3 =================
    ("newpage", None),
    ("h1", "CHAPTER 3: INTERNSHIP ACTIVITIES"),
    ("h2", "3.1 Roles and Responsibilities"),
    ("p", "During the internship at Texas Imaginology, the objective was to meet the needs of an "
          "application intended for the Nepali religious and cultural community. The intern was "
          "assigned the position of full-stack .NET developer, and the responsibilities assigned "
          "were as follows."),
    ("bullets", [
        "To study the domain and document the requirements of the platform, covering the Nepali "
        "calendrical system, the festival and ritual content model, and the pandit booking "
        "workflow.",
        "To design the domain model and the relational schema, and to implement the Entity "
        "Framework Core context, entity configuration and migration chain.",
        "To implement the Bikram Sambat to Gregorian calendar conversion service and the panchang "
        "and muhurat services that derive daily religious information from it.",
        "To implement the public content modules: the monthly calendar, the panchang and tithi "
        "pages, the muhurat page, the festival catalogue and detail pages, the puja guide "
        "catalogue and detail pages, and the mantra library.",
        "To implement the identity subsystem: role-based registration, sign-in, sign-out, "
        "password change, forgotten-password reset and profile management.",
        "To implement the pandit discovery facility with filtering by service, rating, price, "
        "availability and location, together with the public pandit profile page.",
        "To implement the booking workflow, the review subsystem and the messaging subsystem.",
        "To implement the three role-specific panels: the member panel, the pandit panel and the "
        "administrative panel, including the content management modules, the pandit verification "
        "queue, the review moderation queue, the notification broadcast facility and the "
        "permission management screen.",
        "To implement the role-scoped search facility and the responsive presentation layer, "
        "including the design system, the navigation drawer and the accessibility features.",
        "To diagnose, fix and verify defects reported during testing, and to document the system "
        "architecture for future maintainers.",
    ]),
    ("h2", "3.2 Tools and Technologies Used"),
    ("p", "The technology stack was selected to keep the runtime, the object-relational mapper, "
          "the identity provider and the database within a single, well-integrated family. The "
          "principal tools and technologies used during the placement are listed below."),
    ("table", {
        "caption": "Table 3.1: Tools and Technologies Used",
        "widths": [1.7, 2.4, 2.1],
        "headers": ["Category", "Tool or technology", "Purpose"],
        "rows": [
            ("Runtime and framework", "ASP.NET Core MVC on .NET 10", "Application host, routing, model binding and view rendering"),
            ("Language", "C# 13", "Server-side implementation language"),
            ("ORM", "Entity Framework Core 10", "Object-relational mapping, LINQ query translation and migrations"),
            ("Database", "Microsoft SQL Server (LocalDB)", "Relational persistence"),
            ("Identity", "ASP.NET Core Identity", "Users, roles, password policy, lockout and claims"),
            ("Server-side views", "Razor (.cshtml)", "Server-rendered HTML views with layout and partial reuse"),
            ("Client-side scripting", "JavaScript (ES6), Fetch API", "Navigation drawer, theme toggle, search, confirmation dialogs"),
            ("Styling", "CSS3 with custom properties", "Design tokens, layout, responsive breakpoints, animation"),
            ("Icons and typography", "Font Awesome, Google Fonts", "Iconography and the Playfair Display, Poppins and Noto Sans Devanagari type system"),
            ("Migration tooling", "dotnet-ef 10.0.0", "Schema migrations and model snapshot generation"),
            ("Session state", "ASP.NET Core distributed memory cache", "The \u201cUse as a User\u201d mode switch"),
            ("Version control", "Git", "Source control and change tracking"),
            ("IDE", "Visual Studio", "Development, debugging and database tooling"),
            ("API testing", "Command-line HTTP client (PowerShell)", "Endpoint probing, form posting and end-to-end verification"),
            ("Database inspection", "sqlcmd", "Direct verification of persisted rows"),
        ]
    }),
    ("p", "The choice of a single technology family for the runtime, the object-relational mapper, "
          "the identity provider and the database was deliberate. Because ASP.NET Core Identity "
          "integrates natively with Entity Framework Core and with the ASP.NET Core authentication "
          "middleware, the application could implement a custom user entity, custom role handling "
          "and role-aware authorization without introducing a separate identity server or a second "
          "data-access technology. This reduced the number of moving parts that a small team had "
          "to maintain and made the authorization model auditable in a single codebase."),
    ("h2", "3.3 Daily and Weekly Tasks"),
    ("p", "Work was organised into weekly cycles. Each week began with a planning discussion with "
          "the project manager, during which the tasks for the week were agreed and prioritised. "
          "Development proceeded feature by feature, and each increment concluded with a build and "
          "a verification pass against a running instance of the application. At the end of each "
          "week the completed work was demonstrated, defects were logged, and the following week's "
          "scope was adjusted. Daily stand-up discussions covered progress, blockers and any "
          "decisions requiring the supervisor's input."),
    ("p", "The weekly work plan followed during the placement is summarised in Table 3.2. The plan "
          "was not rigid: the order of the middle weeks was adjusted twice, once to bring the "
          "calendar conversion work forward because other modules depended on it, and once to "
          "insert a defect-fixing week after the role-gating failure described in Chapter 6 was "
          "discovered."),
    ("table", {
        "caption": "Table 3.2: Weekly Work Plan",
        "widths": [0.6, 1.5, 1.4, 2.7],
        "headers": ["Week", "Working period", "Department", "Major tasks"],
        "rows": [
            ("1", "15\u201321 July 2026", "Development",
             "Induction and environment setup. Studied the domain requirements, the Nepali calendar and the festival and ritual content model. Documented the functional requirements of the four user categories."),
            ("2", "22\u201328 July 2026", "Development",
             "Designed the domain model and the relational schema. Implemented the Entity Framework Core context, entity configuration, indexes and relationships, and created the initial migration."),
            ("3", "29 July\u20134 August 2026", "Development",
             "Implemented the Bikram Sambat to Gregorian conversion engine and the panchang and muhurat services. Seeded the calendar reference data and the festival, puja and mantra content."),
            ("4", "5\u201311 August 2026", "Development",
             "Implemented the public content modules: the monthly calendar grid, the panchang and tithi page, the muhurat page, the festival catalogue and detail pages, the puja guide catalogue and the mantra library."),
            ("5", "12\u201318 August 2026", "Development",
             "Implemented the identity subsystem with role-based registration, sign-in, sign-out, password change and reset, and corrected the role-gating server error. Implemented pandit discovery with filtering."),
            ("6", "19\u201325 August 2026", "Development",
             "Implemented the booking workflow, the review subsystem and the member panel. Implemented the messaging subsystem and its migration."),
            ("7", "26 August\u20131 September 2026", "Development",
             "Implemented the pandit panel and the administrative panel, including content management, the pandit verification queue, review moderation, notification broadcast and permission management."),
            ("8", "2\u20138 September 2026", "Development",
             "Completed the presentation layer redesign and the design system, the role-scoped search facility, the contact and newsletter back ends, the legal pages and the administrator profile screens."),
            ("9", "9\u201316 September 2026", "Development and Testing",
             "Diagnosed and fixed the remaining defects. Performed the end-to-end verification of every route and workflow, cleaned the test data, and wrote the system architecture documentation."),
        ]
    }),
]

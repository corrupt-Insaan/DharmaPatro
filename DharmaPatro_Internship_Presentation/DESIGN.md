# DESIGN.md — DharmaPatro internship presentation

Derived from `IT_Internship_Presentation_Template` (12-slide institutional template).
The template's structure, palette, footer furniture and typographic tone are carried over;
its placeholder-driven layouts are replaced with purpose-built ones.

## Canvas

| Property | Value |
|---|---|
| Size | 1280 × 720 px (16:9) |
| Background | `#FFFFFF` |
| Safe margin | 64 px left / right, 30 px below the top bar |
| Content height | 482 px (720 − 56 top bar − 76 footer − 30 body padding − 56 title row − 20 gap) |
| Watermark | `assets/watermark_bust.png`, opacity 0.35, behind content |

## Palette (5 hex, ≤ 2 ramps)

| Token | Hex | Use |
|---|---|---|
| `RED` | `#E00000` | Top bar, footer rule, titles, accent bar, key numerals |
| `DEEP` | `#8A0000` | Secondary emphasis, hover-free depth, sub-headings on red |
| `INK` | `#1A1A1A` | Body text, table text |
| `MUTED` | `#5F5F5F` | Captions, labels, page indicator, footnotes |
| `SOFT` | `#F7F4F2` | Card surfaces, alternating rows, quiet panels |
| `LINE` | `#E6E2DF` | 1 px card and table borders |

White is the ground; `RED` is the only accent and appears **only** on the top bar, the footer
rule, titles, the title accent bar and one focal numeral per slide.

## Typography — one family, `Calibri` (the template theme's font)

| Level | Size | Weight | Colour |
|---|---|---|---|
| Slide title | 30 px | bold | `RED` |
| Section label / eyebrow | 12 px | bold, letterSpacing 1.5 | `MUTED` |
| Lead statement | 20 px | bold | `INK` |
| Body | 15 px | normal, lineHeight 1.5 | `INK` |
| Card title | 16 px | bold | `INK` |
| Caption | 12 px | normal | `MUTED` |
| Big numeral | 44 px | bold | `RED` |
| Page indicator | 13 px | normal | `MUTED` |

## Page furniture (identical on every slide)

```
Slide 1280×720
├─ TopBar   height 56  bg RED, full width
├─ Body     height 588 padding 30 64 0 64
│   ├─ TitleRow height 56  → accent bar 6×36 RED + title (30 bold RED) | right: "NN / 14"
│   └─ Content  height ≤ 482
└─ Footer   height 76  padding 0 64, borderTop 2px RED
    └─ Lincoln logo (h 34) · spacer · Texas logo (h 34)
```

The watermark bust sits centred at `top: 150, left: 415, width: 450, opacity: 0.35` on
content slides, and larger and centred on the title and closing slides.

## Layout per slide (no two consecutive slides share a structure)

| # | Layout |
|---|---|
| 1 | Title — centred stack on the watermark, red band top, logos footer |
| 2 | Outline — two columns of four numbered rows |
| 3 | Details — 3×2 labelled grid of detail cards |
| 4 | Organization — left profile card, right service list |
| 5 | Objectives — five numbered rows with red numerals |
| 6 | Work — nine-week strip across the top, responsibilities beneath |
| 7 | Project / problem — three stacked problem cards left, home screenshot right |
| 8 | Project / solution — architecture flow left, four-role table right |
| 9 | Technologies — 3×3 grouped technology grid |
| 10 | Screenshots — two large screenshots side by side with captions |
| 11 | Challenges — three challenge → solution rows |
| 12 | Skills — two columns, technical and soft |
| 13 | Results — three metric cards on top, recommendations beneath |
| 14 | Close — centred thank-you on the watermark |

## Image inventory

| File | Source | Content | Used on | Checked |
|---|---|---|---|---|
| `assets/lincoln_logo.png` | template material | Lincoln University College logo | all footers | yes |
| `assets/texas_logo.png` | template material | Texas College of Management & IT logo | all footers | yes |
| `assets/watermark_bust.png` | template material | grey bust watermark | all slides | yes |
| `assets/shot_home.png` | app capture | DharmaPatro home page | 7, 10 | yes |
| `assets/shot_calendar.png` | app capture | Nepali calendar page | 10 | yes |
| `assets/shot_admin.png` | app capture | super-administrator dashboard | 8, 10 | yes |
| `assets/shot_booking.png` | app capture | puja booking form | 10 | yes |
| `assets/shot_pandit.png` | app capture | pandit dashboard | 10 | yes |
| `assets/shot_pandit_profile.png` | app capture | public pandit profile | 10 | yes |

All images are local material or genuine captures of the running application. No generated
imagery is used, so the deck stays faithful to the real system.

## Density rules

- Content occupies 30–85 % of the body area; hero slides stay under 40 %.
- Maximum three images per slide, total image area ≤ 60 % of the body.
- Every slide has one visual anchor ≥ 44 px (big numeral, large screenshot, or red accent bar).
- Cards carry a `SOFT` fill or a 1 px `LINE` border so that blocks read as distinct regions.

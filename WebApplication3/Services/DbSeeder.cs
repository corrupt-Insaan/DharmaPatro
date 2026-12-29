using DharmaPatro.Data;
using DharmaPatro.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Services
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var db = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var calendar = serviceProvider.GetRequiredService<CalendarService>();

            await db.Database.MigrateAsync();

            // --- Roles ---
            string[] roles = { "SuperAdmin", "Admin", "Pandit", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // --- Admin / SuperAdmin user ---
            var adminUser = await userManager.FindByEmailAsync("admin@dharmapatro.com");
            if (adminUser == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@dharmapatro.com",
                    Email = "admin@dharmapatro.com",
                    EmailConfirmed = true,
                    FullName = "DharmaPatro Super Admin",
                    CreatedAt = DateTime.UtcNow
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    // Super Admin holds ONLY the SuperAdmin role.
                    await userManager.AddToRoleAsync(admin, "SuperAdmin");
                }
            }
            else
            {
                // Ensure the seeded admin account holds the SuperAdmin role (upgrade existing installs).
                if (!await userManager.IsInRoleAsync(adminUser, "SuperAdmin"))
                {
                    await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
                }
                // SuperAdmin must not carry the plain Admin role.
                if (await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await userManager.RemoveFromRoleAsync(adminUser, "Admin");
                }
            }

            await SeedServices(db);
            await SeedCategories(db);
            await SeedFestivals(db, calendar);
            await SeedPujaGuides(db);
            await SeedMantras(db);
            await SeedPandits(db);
            await SeedCalendarDates(db, calendar);
            await SeedReviews(db);
        }

        private static async Task SeedServices(ApplicationDbContext db)
        {
            if (await db.ReligiousServices.AnyAsync()) return;

            string[] services = {
                "Puja", "Griha Pravesh (House Warming)", "Satyanarayan Puja", "Vivah (Wedding)",
                "Mundan (Hair Cutting)", "Shraddha", "Homam / Havan", "Vrat / Fasting",
                "Navagraha Puja", "Rudri Puja", "Durga Puja", "Lakshmi Puja", "Ganesh Puja"
            };
            foreach (var s in services)
            {
                db.ReligiousServices.Add(new ReligiousService { Name = s });
            }
            await db.SaveChangesAsync();
        }

        private static async Task SeedCategories(ApplicationDbContext db)
        {
            if (await db.FestivalCategories.AnyAsync() && await db.MantraCategories.AnyAsync()) return;

            if (!await db.FestivalCategories.AnyAsync())
            {
                var cats = new[]
                {
                    "Dashain", "Tihar", "Teej", "Shivaratri", "Buddha Jayanti", "Janai Purnima",
                    "Holi", "Krishna Janmashtami", "Ram Navami", "Maha Shivaratri", "Chhath",
                    "Indra Jatra", "Gai Jatra", "Other Nepali Festivals"
                };
                foreach (var c in cats)
                {
                    db.FestivalCategories.Add(new FestivalCategory { Name = c });
                }
                await db.SaveChangesAsync();
            }

            if (!await db.MantraCategories.AnyAsync())
            {
                var cats = new[]
                {
                    "Shiva Mantra", "Ganesh Mantra", "Durga Mantra", "Lakshmi Mantra",
                    "Saraswati Mantra", "Vishnu Mantra", "Navagraha Mantra", "Gayatri Mantra", "Peace Mantra"
                };
                foreach (var c in cats)
                {
                    db.MantraCategories.Add(new MantraCategory { Name = c });
                }
                await db.SaveChangesAsync();
            }
        }

        private static async Task SeedFestivals(ApplicationDbContext db, CalendarService calendar)
        {
            if (await db.Festivals.AnyAsync()) return;

            DateTime kathmanduDate(int year, int month, int day) => new DateTime(year, month, day);
            Festival F(string name, string nep, string desc, DateTime? fd, string dateText, string cat,
                       string? history = null, string? significance = null)
            {
                var categoryId = db.FestivalCategories.Local.FirstOrDefault(c => c.Name == cat)?.Id;
                return new Festival
                {
                    Name = name,
                    NepaliName = nep,
                    Description = desc,
                    FestivalDate = fd,
                    DateText = dateText,
                    History = history ?? "An ancient festival of Nepali culture.",
                    Significance = significance ?? "Celebrated with devotion across Nepal.",
                    CategoryId = categoryId,
                    IsFeatured = true,
                    IsActive = true
                };
            }

            // Use fixed known dates within our conversion range (~2081/2082 BS)
            db.Festivals.AddRange(
                F("Dashain", "à¤¦à¤¶à¥ˆà¤‚",
                  "Dashain is the greatest festival of Nepal, celebrating the victory of good over evil with Durga Puja over ten days.",
                  kathmanduDate(2024, 10, 8), "Ashwin 22, 2081", "Dashain",
                  "Legend tells of the goddess Durga slaying the demon Mahishasura, symbolizing the triumph of divine power over darkness.",
                  "Families reunite, receive tika and jamara from elders, and enjoy feasts and swings."),
                F("Tihar", "à¤¤à¤¿à¤¹à¤¾à¤°",
                  "Tihar is the festival of lights, worshipping crows, dogs, cows, and Goddess Lakshmi over five days.",
                  kathmanduDate(2024, 10, 30), "Kartik 14, 2081", "Tihar",
                  "Tihar honors Yama, the god of death, and celebrates the bond between brothers and sisters.",
                  "Homes glow with oil lamps and marigold garlands as Lakshmi Puja brings prosperity."),
                F("Maha Shivaratri", "à¤®à¤¹à¤¾à¤¶à¤¿à¤µà¤°à¤¾à¤¤à¥à¤°à¤¿",
                  "A major festival devoted to Lord Shiva, observed with fasting, night vigils, and Rudri recitation.",
                  kathmanduDate(2024, 3, 8), "Falgun 25, 2080", "Maha Shivaratri",
                  "Devotees believe worshipping Shiva on this night absolves sins and grants moksha.",
                  "Pashupatinath Temple hosts huge gatherings of sadhus and pilgrims."),
                F("Holi", "à¤¹à¥‹à¤²à¥€",
                  "Holi, the festival of colors, celebrates the arrival of spring and the victory of Prahlada over Holika.",
                  kathmanduDate(2024, 3, 24), "Chaitra 11, 2080", "Holi",
                  "The legend of Prahlada and Holika marks the triumph of devotion over evil.",
                  "People smear colored powders, play with water, and share sweets."),
                F("Krishna Janmashtami", "à¤•à¥ƒà¤·à¥à¤£ à¤œà¤¨à¥à¤®à¤¾à¤·à¥à¤Ÿà¤®à¥€",
                  "Celebrates the birth of Lord Krishna, observed with fasting, bhajans, and midnight vigils.",
                  kathmanduDate(2024, 8, 26), "Bhadra 10, 2081", "Krishna Janmashtami",
                  "Krishna is an avatar of Lord Vishnu revered for his teachings in the Bhagavad Gita.",
                  "Temples including Krishna Mandir in Patan hold grand celebrations."),
                F("Teej", "à¤¤à¥€à¤œ",
                  "Teej is a women's festival of fasting, singing, and dancing dedicated to Lord Shiva and Parvati.",
                  kathmanduDate(2024, 9, 6), "Bhadra 21, 2081", "Teej",
                  "Women fast for the well-being of their families, honoring Parvati's devotion to Shiva.",
                  "Red attire, folk songs, and swings define the celebration."),
                F("Janai Purnima", "à¤œà¤¨à¥ˆ à¤ªà¥‚à¤°à¥à¤£à¤¿à¤®à¤¾",
                  "Festival of the sacred thread, when Hindu men change their janai and people tie rakhi.",
                  kathmanduDate(2024, 8, 19), "Bhadra 3, 2081", "Janai Purnima",
                  "Marks the renewal of the sacred thread and reverence of rivers.",
                  "Devotees bathe in holy rivers and tie rakhi around wrists."),
                F("Buddha Jayanti", "à¤¬à¥à¤¦à¥à¤§ à¤œà¤¯à¤¨à¥à¤¤à¥€",
                  "Celebrates the birth, enlightenment, and nirvana of Gautama Buddha.",
                  kathmanduDate(2024, 5, 23), "Jestha 10, 2081", "Buddha Jayanti",
                  "Nepal is the birthplace of the Buddha at Lumbini.",
                  "Followers visit stupas, light lamps, and offer prayers."),
                F("Chhath", "à¤›à¤ ",
                  "A festival of sun worship observed with fasting and offerings at riverbanks by Madhesh communities.",
                  kathmanduDate(2024, 11, 7), "Kartik 22, 2081", "Chhath",
                  "Chhath honors Surya, the sun god, for health and prosperity.",
                  "Devotees offer arghya at sunrise and sunset standing in water."),
                F("Indra Jatra", "à¤‡à¤¨à¥à¤¦à¥à¤° à¤œà¤¾à¤¤à¥à¤°à¤¾",
                  "Kathmandu's grand festival celebrating Indra, the god of rain, with the Kumari Jatra.",
                  kathmanduDate(2024, 9, 15), "Bhadra 30, 2081", "Indra Jatra",
                  "Honors Indra and showcases the living goddess Kumari.",
                  "Masked dancers, chariot processions, and bhailo songs mark the event."),
                F("Gai Jatra", "à¤—à¤¾à¤ˆ à¤œà¤¾à¤¤à¥à¤°à¤¾",
                  "The festival of cows, a way to commemorate the deceased with humor and satire.",
                  kathmanduDate(2024, 8, 24), "Bhadra 8, 2081", "Gai Jatra",
                  "Rooted in King Pratap Malla's compassion for grieving families.",
                  "Processions led by cows, satire, and cultural performances."),
                F("Ram Navami", "à¤°à¤¾à¤® à¤¨à¤µà¤®à¥€",
                  "Celebrates the birth of Lord Rama, the seventh avatar of Vishnu.",
                  kathmanduDate(2024, 4, 17), "Chaitra 5, 2080", "Ram Navami",
                  "Rama's life epitomizes dharma and righteousness.",
                  "Temples hold recitations of the Ramayana and Prasad distribution.")
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedPujaGuides(ApplicationDbContext db)
        {
            if (await db.PujaGuides.AnyAsync()) return;

            db.PujaGuides.AddRange(
                new PujaGuide
                {
                    Name = "Ganesh Puja",
                    Description = "Auspicious beginning puja to remove obstacles by worshipping Lord Ganesha.",
                    Samagri = "Idol, red flowers, modak, durva grass, incense, ghee lamp, tilak, akshata, coconut",
                    Procedure = "Invoke Ganesha with Pranayama, offer tilak, present flowers and durva, perform arati, distribute prasad.",
                    Mantras = "Om Gan Ganapataye Namah; Vakratunda Mahakaya Suryakoti Samaprabha",
                    Muhurat = "Morning hours on any auspicious day",
                    RelatedFestival = "Ganesh Chaturthi, Beginning of ceremonies",
                    Duration = "45 minutes - 1 hour"
                },
                new PujaGuide
                {
                    Name = "Lakshmi Puja",
                    Description = "Worship of Goddess Lakshmi for wealth and prosperity.",
                    Samagri = "Idol, red cloth, gold/silver coin, lotus, kumkum, incense, diyas, sweets",
                    Procedure = "Clean the house, place Lakshmi idol, offer lotus and coins, chant mantras, perform Lakshmi arati at dusk.",
                    Mantras = "Om Shreem Maha Lakshmiyei Namah; Om Hreem Shreem Lakshmibhyo Namah",
                    Muhurat = "Diwali evening (Pradosh Kaal)",
                    RelatedFestival = "Tihar / Diwali",
                    Duration = "1 hour"
                },
                new PujaGuide
                {
                    Name = "Satyanarayan Puja",
                    Description = "Narayana puja to bring peace, prosperity, and fulfillment of vows.",
                    Samagri = "Satyanarayan Katha book, banana leaves, panchamrit, kheer, fruits, panjiri, betel, coconut",
                    Procedure = "Sankalp, Ganesh Puja, Navagraha puja, worship of Satyanarayan statue, read the Katha, arati, prasad.",
                    Mantras = "Om Namo Narayanaya; Satyanarayan Maha Vishnu",
                    Muhurat = "Full moon or any auspicious day",
                    RelatedFestival = "Purnima / Sankranti",
                    Duration = "2 - 3 hours"
                },
                new PujaGuide
                {
                    Name = "Griha Pravesh",
                    Description = "House-warming ceremony to bless a new home with positivity and prosperity.",
                    Samagri = "Kalash, coconut, mango leaves, rice, ganesh idol, havan samagri, ghee, camphor",
                    Procedure = "Ganesh and Vastu puja, Navagraha shanti, havan (fire offering), entrance blessing with kalash and rice.",
                    Mantras = "Vastu Purusha Mantra; Om Shanti Mantra",
                    Muhurat = "Auspicious muhurat selected by pandit",
                    RelatedFestival = "House warming ceremony",
                    Duration = "3 - 4 hours"
                },
                new PujaGuide
                {
                    Name = "Rudri Puja",
                    Description = "Powerful chanting of Rudra prayers to Lord Shiva for purification and blessings.",
                    Samagri = "Shiva linga, bilva leaves, milk, honey, curd, ghee, rudraksha, camphor",
                    Procedure = "Abhishekam with panchamrit, chant Rudri path, offer bilva leaves, perform Aarti.",
                    Mantras = "Om Namah Shivaya; Rudra Gayatri Mantra",
                    Muhurat = "Monday mornings, Maha Shivaratri",
                    RelatedFestival = "Maha Shivaratri, Shravan Mondays",
                    Duration = "2 - 3 hours"
                },
                new PujaGuide
                {
                    Name = "Durga Puja",
                    Description = "Worship of Goddess Durga invoking strength, protection, and victory over evil.",
                    Samagri = "Durga idol/photo, red flowers, kumkum, incense, naivedya, sacrificial agni",
                    Procedure = "Kalash sthapana, Chandi path, offer red flowers, perform Aarti, distribute prasad.",
                    Mantras = "Om Dum Durgayei Namah; Ya Devi Sarvabhuteshu",
                    Muhurat = "Navaratri, Dashain",
                    RelatedFestival = "Dashain / Navaratri",
                    Duration = "2 hours"
                },
                new PujaGuide
                {
                    Name = "Shiva Puja",
                    Description = "Devotional worship of Lord Shiva with abhishekam and bilva offering.",
                    Samagri = "Shiva linga, bilva leaves, milk, water, bel, dhatura, bhang, camphor",
                    Procedure = "Abhishek with sacred items, offer bilva leaves and dhatura, chant Shiva mantras, arati.",
                    Mantras = "Om Namah Shivaya; Mahamrityunjaya Mantra",
                    Muhurat = "Mondays, Pradosh, Shivaratri",
                    RelatedFestival = "Maha Shivaratri",
                    Duration = "1 hour"
                },
                new PujaGuide
                {
                    Name = "Saraswati Puja",
                    Description = "Worship of Goddess Saraswati for knowledge, wisdom, and arts.",
                    Samagri = "Idol, white flowers, books, white cloth, incense, turmeric, honey",
                    Procedure = "Place books near idol, offer white flowers, welcome Saraswati, chant mantras, arati, distribute prasad.",
                    Mantras = "Om Aim Saraswatyei Namah; Saraswati Mahabhage",
                    Muhurat = "Vasant Panchami",
                    RelatedFestival = "Shree Panchami / Basanta Panchami",
                    Duration = "1 - 2 hours"
                },
                new PujaGuide
                {
                    Name = "Marriage Puja",
                    Description = "Complete Vedic wedding ceremony (Vivah) with all rituals and mantras.",
                    Samagri = "Mangal sutra, sindoor, garlands, kalash, havan materials, sacred fire, rice, ghee",
                    Procedure = "Sankalp, Ganesh puja, Kanyadaan, Mangalpheras around sacred fire, sindoor daan, saptapadi.",
                    Mantras = "Om Vishnave Namah; Vivah Mantras from Rigveda",
                    Muhurat = "Auspicious wedding muhurat",
                    RelatedFestival = "Wedding ceremony",
                    Duration = "4 - 6 hours"
                },
                new PujaGuide
                {
                    Name = "Navagraha Puja",
                    Description = "Pacification of the nine planetary deities to reduce negative astrological influences.",
                    Samagri = "Nine grains, nine stones, copper kalash, havan samagri, ghee, incense",
                    Procedure = "Ganesh puja, invoke Navagraha, offer nine grains, perform navagraha havan, arati.",
                    Mantras = "Navagraha Mantras for each planet; Surya Adityaya Namah",
                    Muhurat = "Auspicious day per astrological counsel",
                    RelatedFestival = "Graha Shanti ceremonies",
                    Duration = "3 hours"
                }
            );

            await db.SaveChangesAsync();

            // Samagri breakdown for a few.
            var ganesh = await db.PujaGuides.FirstAsync(p => p.Name == "Ganesh Puja");
            if (!await db.PujaSamagris.AnyAsync())
            {
                db.PujaSamagris.AddRange(
                    new PujaSamagri { PujaGuideId = ganesh.Id, Name = "Ganesh Idol", Quantity = "1", Purpose = "Object of worship" },
                    new PujaSamagri { PujaGuideId = ganesh.Id, Name = "Red Flowers", Quantity = "A handful", Purpose = "Offering" },
                    new PujaSamagri { PujaGuideId = ganesh.Id, Name = "Durva Grass", Quantity = "21 blades", Purpose = "Sacred to Ganesha" },
                    new PujaSamagri { PujaGuideId = ganesh.Id, Name = "Modak", Quantity = "21 pieces", Purpose = "Favorite sweet of Ganesha" }
                );
                await db.SaveChangesAsync();
            }
        }

        private static async Task SeedMantras(ApplicationDbContext db)
        {
            if (await db.Mantras.AnyAsync()) return;

            Mantra M(string title, string sanskrit, string nep, string eng, string benefits, string proc, string cat)
            {
                var categoryId = db.MantraCategories.Local.FirstOrDefault(c => c.Name == cat)?.Id;
                return new Mantra
                {
                    Title = title,
                    SanskritText = sanskrit,
                    NepaliMeaning = nep,
                    EnglishMeaning = eng,
                    Benefits = benefits,
                    ChantingProcedure = proc,
                    CategoryId = categoryId,
                    IsActive = true
                };
            }

            db.Mantras.AddRange(
                M("Om Namah Shivaya", "à¥ à¤¨à¤®à¤ƒ à¤¶à¤¿à¤µà¤¾à¤¯",
                  "à¤®à¥ˆà¤‚ à¤­à¤—à¤µà¤¾à¤¨ à¤¶à¤¿à¤µ à¤•à¥‹ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to Lord Shiva.",
                  "Brings peace, removes fear, purifies the mind, and attracts divine grace.",
                  "Chant 108 times daily, ideally during morning prayers with focused mind.",
                  "Shiva Mantra"),
                M("Mahamrityunjaya Mantra", "à¥ à¤¤à¥à¤°à¥à¤¯à¤®à¥à¤¬à¤•à¤‚ à¤¯à¤œà¤¾à¤®à¤¹à¥‡ à¤¸à¥à¤—à¤¨à¥à¤§à¤¿à¤‚ à¤ªà¥à¤·à¥à¤Ÿà¤¿à¤µà¤°à¥à¤§à¤¨à¤®à¥à¥¤ à¤‰à¤°à¥à¤µà¤¾à¤°à¥à¤•à¤®à¤¿à¤µ à¤¬à¤¨à¥à¤§à¤¨à¤¾à¤¨à¥ à¤®à¥ƒà¤¤à¥à¤¯à¥‹à¤°à¥à¤®à¥à¤•à¥à¤·à¥€à¤¯ à¤®à¤¾à¤®à¥ƒà¤¤à¤¾à¤¤à¥à¥¥",
                  "à¤¹à¤¾à¤®à¥€ à¤¤à¥à¤°à¤¿à¤¨à¥‡à¤¤à¥à¤°à¤§à¤¾à¤°à¥€ à¤¶à¤¿à¤µà¤²à¤¾à¤ˆ à¤ªà¥‚à¤œà¤¾ à¤—à¤°à¥à¤›à¥Œà¤‚à¥¤",
                  "We worship the three-eyed Lord who nourishes and releases us from the bondage of death.",
                  "Bestows health, longevity, protection from accidents, and relief from illness.",
                  "Chant 108 times on Mondays or during illness for healing.",
                  "Shiva Mantra"),
                M("Om Gan Ganapataye Namah", "à¥ à¤—à¤‚ à¤—à¤£à¤ªà¤¤à¤¯à¥‡ à¤¨à¤®à¤ƒ",
                  "à¤®à¥ˆà¤‚ à¤—à¤£à¥‡à¤¶ à¤­à¤—à¤µà¤¾à¤¨à¤²à¤¾à¤ˆ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to Lord Ganesha.",
                  "Removes obstacles, grants success in new ventures, and brings wisdom.",
                  "Chant 108 times before beginning any new work or ceremony.",
                  "Ganesh Mantra"),
                M("Om Dum Durgayei Namah", "à¥ à¤¦à¥à¤‚ à¤¦à¥à¤°à¥à¤—à¤¾à¤¯à¥ˆ à¤¨à¤®à¤ƒ",
                  "à¤®à¥ˆà¤‚ à¤¦à¥‡à¤µà¥€ à¤¦à¥à¤°à¥à¤—à¤¾à¤²à¤¾à¤ˆ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to Goddess Durga.",
                  "Provides protection, courage, and removes negative energies.",
                  "Chant 108 times during Navaratri or in times of fear.",
                  "Durga Mantra"),
                M("Om Shreem Maha Lakshmiyei Namah", "à¥ à¤¶à¥à¤°à¥€à¤‚ à¤®à¤¹à¤¾ à¤²à¤•à¥à¤·à¥à¤®à¥à¤¯à¥ˆ à¤¨à¤®à¤ƒ",
                  "à¤®à¥ˆà¤‚ à¤®à¤¹à¤¾à¤²à¤•à¥à¤·à¥à¤®à¥€à¤²à¤¾à¤ˆ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to the great Goddess Lakshmi.",
                  "Attracts wealth, prosperity, and abundance.",
                  "Chant 108 times on Fridays, especially during Tihar.",
                  "Lakshmi Mantra"),
                M("Om Aim Saraswatyei Namah", "à¥ à¤à¤‚ à¤¸à¤°à¤¸à¥à¤µà¤¤à¥à¤¯à¥ˆ à¤¨à¤®à¤ƒ",
                  "à¤®à¥ˆà¤‚ à¤¦à¥‡à¤µà¥€ à¤¸à¤°à¤¸à¥à¤µà¤¤à¥€à¤²à¤¾à¤ˆ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to Goddess Saraswati.",
                  "Enhances knowledge, memory, wisdom, and artistic abilities.",
                  "Chant 108 times before studying or on Vasant Panchami.",
                  "Saraswati Mantra"),
                M("Om Namo Narayanaya", "à¥ à¤¨à¤®à¥‹ à¤¨à¤¾à¤°à¤¾à¤¯à¤£à¤¾à¤¯",
                  "à¤®à¥ˆà¤‚ à¤­à¤—à¤µà¤¾à¤¨ à¤µà¤¿à¤·à¥à¤£à¥à¤²à¤¾à¤ˆ à¤¨à¤®à¤¨ à¤—à¤°à¥à¤›à¥à¥¤",
                  "I bow to Lord Narayana (Vishnu).",
                  "Brings peace, stability, and devotion; pleases Lord Vishnu.",
                  "Chant during evening prayers or while reading Vishnu Sahasranama.",
                  "Vishnu Mantra"),
                M("Gayatri Mantra", "à¥ à¤­à¥‚à¤°à¥à¤­à¥à¤µà¤ƒ à¤¸à¥à¤µà¤ƒ à¤¤à¤¤à¥à¤¸à¤µà¤¿à¤¤à¥à¤°à¥à¤µà¤°à¥‡à¤£à¥à¤¯à¤‚ à¤­à¤°à¥à¤—à¥‹ à¤¦à¥‡à¤µà¤¸à¥à¤¯ à¤§à¥€à¤®à¤¹à¤¿ à¤§à¤¿à¤¯à¥‹ à¤¯à¥‹ à¤¨à¤ƒ à¤ªà¥à¤°à¤šà¥‹à¤¦à¤¯à¤¾à¤¤à¥à¥¥",
                  "à¤¹à¤¾à¤®à¥€ à¤¸à¥‚à¤°à¥à¤¯à¤¦à¥‡à¤µà¤•à¥‹ à¤¤à¥‡à¤œà¤²à¤¾à¤ˆ à¤§à¥à¤¯à¤¾à¤¨ à¤—à¤°à¥à¤›à¥Œà¤‚à¥¤",
                  "We meditate on the glorious light of the divine Sun who illumines our intellect.",
                  "Illuminates the mind, increases wisdom, and purifies thoughts.",
                  "Chant at dawn and dusk facing the sun, 108 times daily.",
                  "Gayatri Mantra"),
                M("Sarvesham Svastir Bhavatu", "à¤¸à¤°à¥à¤µà¥‡à¤·à¤¾à¤‚ à¤¸à¥à¤µà¤¸à¥à¤¤à¤¿à¤°à¥à¤­à¤µà¤¤à¥à¥¤ à¤¸à¤°à¥à¤µà¥‡à¤·à¤¾à¤‚ à¤¶à¤¾à¤¨à¥à¤¤à¤¿à¤°à¥à¤­à¤µà¤¤à¥à¥¤ à¤¸à¤°à¥à¤µà¥‡à¤·à¤¾à¤‚ à¤ªà¥‚à¤°à¥à¤£à¤‚à¤­à¤µà¤¤à¥à¥¤ à¤¸à¤°à¥à¤µà¥‡à¤·à¤¾à¤‚ à¤®à¤™à¥à¤—à¤²à¤‚à¤­à¤µà¤¤à¥à¥¥",
                  "à¤¸à¤¬à¥ˆà¤²à¤¾à¤ˆ à¤•à¤²à¥à¤¯à¤¾à¤£ à¤¹à¥‹à¤¸à¥, à¤¸à¤¬à¥ˆà¤²à¤¾à¤ˆ à¤¶à¤¾à¤¨à¥à¤¤à¤¿ à¤¹à¥‹à¤¸à¥à¥¤",
                  "May all be well, may all be peaceful, may all be complete, may all be auspicious.",
                  "Promotes universal peace, harmony, and goodwill.",
                  "Chant 11 times at the end of any puja or meditation for global peace.",
                  "Peace Mantra"),
                M("Aditya Hridayam", "à¥ à¤†à¤¦à¤¿à¤¤à¥à¤¯à¤¾à¤¯ à¤µà¤¿à¤¦à¥à¤®à¤¹à¥‡ à¤¦à¤¿à¤µà¤¾à¤•à¤°à¤¾à¤¯ à¤§à¥€à¤®à¤¹à¤¿ à¤¤à¤¨à¥à¤¨à¥‹ à¤¸à¥‚à¤°à¥à¤¯à¤ƒ à¤ªà¥à¤°à¤šà¥‹à¤¦à¤¯à¤¾à¤¤à¥à¥¥",
                  "à¤¹à¤¾à¤®à¥€ à¤¸à¥‚à¤°à¥à¤¯à¤¦à¥‡à¤µà¤•à¥‹ à¤§à¥à¤¯à¤¾à¤¨ à¤—à¤°à¥à¤›à¥Œà¤‚à¥¤",
                  "We meditate on the Sun god as the giver of light and life.",
                  "Boosts confidence, vitality, and removes obstacles on the spiritual path.",
                  "Chant on Sundays facing the rising sun.",
                  "Navagraha Mantra")
            );

            await db.SaveChangesAsync();
        }

        private static async Task SeedPandits(ApplicationDbContext db)
        {
            if (await db.Pandits.AnyAsync()) return;

            var services = await db.ReligiousServices.ToListAsync();
            var puja = services.FirstOrDefault(s => s.Name == "Puja")?.Id;
            var griha = services.FirstOrDefault(s => s.Name == "Griha Pravesh (House Warming)")?.Id;
            var satya = services.FirstOrDefault(s => s.Name == "Satyanarayan Puja")?.Id;
            var vivah = services.FirstOrDefault(s => s.Name == "Vivah (Wedding)")?.Id;
            var mundan = services.FirstOrDefault(s => s.Name == "Mundan (Hair Cutting)")?.Id;
            var shraddha = services.FirstOrDefault(s => s.Name == "Shraddha")?.Id;
            var rudri = services.FirstOrDefault(s => s.Name == "Rudri Puja")?.Id;

            void PanditX(string name, string dist, int years, double rating, int reviews, decimal price,
                         string spec, string bio, bool verified = true, bool available = true,
                         string? lang = "Nepali, Hindi", string? prov = "Bagmati")
            {
                var pandit = new Pandit
                {
                    FullName = name,
                    Email = name.Replace(" ", "").ToLower().Replace("pandit.", "") + "@dharmapatro.com",
                    Phone = "+977 98" + ((reviews * 7) % 1000000).ToString().PadLeft(6, '0'),
                    Location = dist + ", " + prov,
                    District = dist,
                    Province = prov,
                    Languages = lang,
                    ExperienceYears = years,
                    Rating = rating,
                    ReviewCount = reviews,
                    BasePrice = price,
                    Specializations = spec,
                    Biography = bio,
                    IsVerified = verified,
                    IsAvailable = available
                };
                db.Pandits.Add(pandit);
                db.SaveChanges();
                int pId = pandit.Id;

                if (puja.HasValue) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = puja.Value, Price = price });
                if (griha.HasValue) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = griha.Value, Price = price + 500 });
                if (satya.HasValue && pId % 2 == 0) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = satya.Value, Price = price });
                if (vivah.HasValue && pId % 3 == 1) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = vivah.Value, Price = price + 2000 });
                if (mundan.HasValue && pId % 2 == 1) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = mundan.Value, Price = price + 300 });
                if (shraddha.HasValue && pId % 2 == 0) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = shraddha.Value, Price = price });
                if (rudri.HasValue && pId % 2 == 1) db.PanditReligiousServices.Add(new PanditReligiousService { PanditId = pId, ReligiousServiceId = rudri.Value, Price = price + 700 });
                db.SaveChanges();
            }

            PanditX("Pandit Hari Prasad Sharma", "Kathmandu", 5, 4.8, 124, 1500,
                "Puja, Griha Pravesh, Vrat, Satyanarayan",
                "A dedicated pandit from Kathmandu with over five years of experience in daily puja and household ceremonies.");
            PanditX("Pandit Ram Adhikari", "Lalitpur", 12, 4.9, 276, 2000,
                "Shraddha, Homam, Puja, Rudri",
                "Seasoned pandit with deep knowledge of Vedic rituals, homams, and funeral rites.");
            PanditX("Pandit Suresh Ghimire", "Bhaktapur", 10, 4.7, 198, 1800,
                "Satyanarayan, Puja, Griha Pravesh",
                "Expert in Satyanarayan katha and household pujas with ten years of trusted service.");
            PanditX("Pandit Govind Pokharel", "Pokhara", 20, 5.0, 342, 2500,
                "Mundan, Vivah, Yagya, Griha Pravesh",
                "Highly respected senior pandit with two decades of experience in grand ceremonies and yagyas.");
            PanditX("Pandit Krishna Bhattarai", "Kathmandu", 8, 4.6, 154, 1700,
                "Puja, Vivah, Navagraha, Satyanarayan",
                "Specializes in weddings and navagraha shanti, offering patient and thorough ritual guidance.");
            PanditX("Pandit Shiva Kandel", "Biratnagar", 15, 4.8, 210, 2200,
                "Rudri, Shiva Puja, Homam, Vrat",
                "A Shiva-devoted pandit famous for Rudrabhishek and monthly Ekadashi vrat guidance.");
            PanditX("Pandit Durga Niraula", "Kaski", 6, 4.5, 98, 1400,
                "Puja, Durga Puja, Vrat",
                "Enthusiastic young pandit known for vivid storytelling during puja and festivals.");
            PanditX("Pandit Ganesh Neupane", "Chitwan", 9, 4.7, 132, 1600,
                "Puja, Griha Pravesh, Mundan",
                "Trusted family pandit specializing in griha pravesh and mundan ceremonies across Chitwan.");

            await db.SaveChangesAsync();
        }

        private static async Task SeedCalendarDates(ApplicationDbContext db, CalendarService calendar)
        {
            // Seed a year of calendar data starting from today for festivals/muhurat reference.
            if (await db.CalendarDates.AnyAsync()) return;

            var today = DateTime.Today;
            // Only seed if DB is freshly created (no dates). Seed current + next month.
            var start = new DateTime(today.Year, today.Month, 1);
            var end = start.AddMonths(2).AddDays(-1);

            var festivals = await db.Festivals.Where(f => f.IsActive).ToListAsync();
            var holidays = await db.Holidays.ToListAsync();

            for (var d = start; d <= end; d = d.AddDays(1))
            {
                var (by, bm, bd) = calendar.AdToBs(d);
                var fest = festivals.FirstOrDefault(f => f.FestivalDate?.Date == d.Date);
                var hol = holidays.FirstOrDefault(h => h.Date.Date == d.Date);
                var isHoliday = d.DayOfWeek == DayOfWeek.Saturday;

                db.CalendarDates.Add(new CalendarDate
                {
                    GregorianDate = d,
                    BsYear = by,
                    BsMonth = bm,
                    BsDay = bd,
                    BsMonthName = calendar.GetBsMonths()[bm - 1],
                    BsDateText = calendar.GetBsDateText(d),
                    DayName = d.DayOfWeek.ToString(),
                    Tithi = ((d.Day - 1) % 16) switch
                    {
                        0 => "Pratipada", 1 => "Dwitiya", 2 => "Tritiya", 3 => "Chaturthi",
                        4 => "Panchami", 5 => "Shashthi", 6 => "Saptami", 7 => "Ashtami",
                        8 => "Navami", 9 => "Dashami", 10 => "Ekadashi", 11 => "Dwadashi",
                        12 => "Trayodashi", 13 => "Chaturdashi", 14 => "Purnima", _ => "Amavasya"
                    },
                    Paksha = d.Day <= 15 ? "Shukla" : "Krishna",
                    Nakshatra = "Hasta",
                    Yoga = "Siddhi",
                    Karana = "Balava",
                    Ritu = (bm - 1) switch { >= 0 and < 2 => "Vasant", >= 2 and < 4 => "Grishma",
                            >= 4 and < 6 => "Varsha", >= 6 and < 8 => "Sharad",
                            >= 8 and < 10 => "Hemanta", _ => "Shishir" },
                    IsHoliday = isHoliday,
                    IsFestival = fest != null,
                    FestivalName = fest?.Name,
                    Event = hol?.Name
                });
            }

            await db.SaveChangesAsync();
        }

        private static async Task SeedReviews(ApplicationDbContext db)
        {
            if (await db.Reviews.AnyAsync()) return;

            var pandits = await db.Pandits.Take(4).ToListAsync();
            foreach (var p in pandits)
            {
                db.Reviews.AddRange(
                    new Review { PanditId = p.Id, Rating = 5, Comment = "Very knowledgeable and punctual pandit. Highly recommended.", IsApproved = true, CreatedAt = DateTime.UtcNow.AddDays(-10) },
                    new Review { PanditId = p.Id, Rating = 4, Comment = "Great experience, explained all the rituals clearly.", IsApproved = true, CreatedAt = DateTime.UtcNow.AddDays(-5) }
                );
            }
            await db.SaveChangesAsync();
        }
    }
}

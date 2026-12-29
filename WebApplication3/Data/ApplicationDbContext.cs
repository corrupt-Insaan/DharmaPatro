using DharmaPatro.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DharmaPatro.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Pandit> Pandits => Set<Pandit>();
        public DbSet<PanditReligiousService> PanditReligiousServices => Set<PanditReligiousService>();
        public DbSet<ReligiousService> ReligiousServices => Set<ReligiousService>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<Review> Reviews => Set<Review>();
        public DbSet<Festival> Festivals => Set<Festival>();
        public DbSet<FestivalCategory> FestivalCategories => Set<FestivalCategory>();
        public DbSet<PujaGuide> PujaGuides => Set<PujaGuide>();
        public DbSet<PujaSamagri> PujaSamagris => Set<PujaSamagri>();
        public DbSet<Mantra> Mantras => Set<Mantra>();
        public DbSet<MantraCategory> MantraCategories => Set<MantraCategory>();
        public DbSet<VratKatha> VratKathas => Set<VratKatha>();
        public DbSet<ReligiousArticle> ReligiousArticles => Set<ReligiousArticle>();
        public DbSet<CalendarDate> CalendarDates => Set<CalendarDate>();
        public DbSet<Tithi> Tithis => Set<Tithi>();
        public DbSet<Muhurat> Muhurats => Set<Muhurat>();
        public DbSet<Holiday> Holidays => Set<Holiday>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<Newsletter> Newsletters => Set<Newsletter>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Booking>()
                .Property(b => b.Status)
                .HasMaxLength(20);

            builder.Entity<Pandit>()
                .Property(p => p.Rating)
                .HasPrecision(3, 1);

            builder.Entity<Review>()
                .Property(r => r.Type)
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Entity<Pandit>()
                .Property(p => p.BasePrice)
                .HasPrecision(18, 2);

            builder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            builder.Entity<PanditReligiousService>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);

            builder.Entity<Booking>()
                .HasIndex(b => b.BookingDate);
            builder.Entity<Booking>()
                .HasIndex(b => b.Status);
            builder.Entity<Pandit>()
                .HasIndex(p => p.IsVerified);

            builder.Entity<PanditReligiousService>()
                .ToTable("PanditServices");
            builder.Entity<CalendarDate>()
                .HasIndex(p => p.GregorianDate);
            builder.Entity<Festival>()
                .HasIndex(p => p.FestivalDate);

            builder.Entity<Conversation>()
                .HasOne(c => c.Pandit)
                .WithMany(p => p!.Conversations)
                .HasForeignKey(c => c.PanditId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Conversation>()
                .HasOne(c => c.User)
                .WithMany(u => u!.Conversations)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Message>()
                .HasOne(m => m.Conversation)
                .WithMany(c => c!.Messages)
                .HasForeignKey(m => m.ConversationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Message>()
                .HasOne(m => m.SenderUser)
                .WithMany()
                .HasForeignKey(m => m.SenderUserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

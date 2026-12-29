using Microsoft.AspNetCore.Identity;

namespace DharmaPatro.Models
{
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string? FullName { get; set; }

        [PersonalData]
        public string? Address { get; set; }

        [PersonalData]
        public string? ProfilePicture { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string? Permissions { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Review>? Reviews { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
        public ICollection<Conversation>? Conversations { get; set; }

        public bool HasPermission(string permission)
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
        };
    }
}

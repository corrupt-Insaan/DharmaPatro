namespace DharmaPatro.ViewModels
{
    public class UserDetailViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string? ProfilePicture { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<string> Roles { get; set; } = new();
        public int TotalBookings { get; set; }
        public int TotalReviews { get; set; }
        public decimal TotalSpent { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;
using DharmaPatro.Models;

namespace DharmaPatro.ViewModels
{
    public class BookingViewModel
    {
        public int PanditId { get; set; }
        public Pandit? Pandit { get; set; }

        public int? ServiceId { get; set; }
        public List<ReligiousService> Services { get; set; } = new();

        [Required]
        [Display(Name = "Booking Date")]
        [DataType(DataType.Date)]
        public DateTime BookingDate { get; set; } = DateTime.Today;

        [Required]
        [Display(Name = "Booking Time")]
        public TimeSpan BookingTime { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        [Display(Name = "Your Name")]
        public string CustomerName { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        public string? Address { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
}

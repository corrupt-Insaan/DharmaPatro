using System.ComponentModel.DataAnnotations;

namespace DharmaPatro.ViewModels
{
    public class ReviewViewModel
    {
        public int? PanditId { get; set; }

        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5.")]
        public int Rating { get; set; } = 5;

        [Required]
        [StringLength(1000, ErrorMessage = "Review comment cannot exceed 1000 characters.")]
        public string Comment { get; set; } = string.Empty;
    }
}

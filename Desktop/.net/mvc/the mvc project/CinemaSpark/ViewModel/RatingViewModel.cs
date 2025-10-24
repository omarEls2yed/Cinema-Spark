using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class RatingViewModel
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public string ApplicationUserId { get; set; }

        [Required(ErrorMessage = "The score is required.")]
        [Range(1, 10, ErrorMessage = "The rating must be between 1 and 10.")]
        [Display(Name = "Your Rating")]
        public int Score { get; set; }

        [StringLength(5000, ErrorMessage = "Your review is too long.")]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Your Review")]
        public string? ReviewText { get; set; }


    }
}

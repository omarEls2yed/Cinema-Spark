using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class AwardViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "The award name is required.")]
        [Display(Name = "Award name")]
        public string AwardName { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class GenreViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "The genre name is required.")]
        [StringLength(50)]
        [Display(Name = "Genre Name")]
        public string GenreName { get; set; }
    }
}

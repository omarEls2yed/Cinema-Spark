using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class PersonInMovieViewModel
    {
        public int MovieId { get; set; }
        public string MovieTitle { get; set; }
        public string RoleName { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public string? PosterImageUrl { get; set; }
    }

    public class PersonViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The first name is required.")]
        [StringLength(100)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [StringLength(100)]
        [Display(Name = "Last Name")]
        public string? LastName { get; set; }

        [Display(Name = "Biography")]
        [DataType(DataType.MultilineText)]
        public string? Bio { get; set; }

        [Display(Name = "Nationality")]
        [StringLength(50, ErrorMessage = "Nationality cannot be longer than 50 characters.")]
        public string? Nationality { get; set; }

        [Required(ErrorMessage = "Please upload a profile picture.")]
        [Display(Name = "Profile Picture")]
        public IFormFile? ProfileImageFile { get; set; }

        public string? ProfileImageUrl { get; set; }

        [Display(Name = "Date of birth")]
        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public List<PersonInMovieViewModel> Filmography { get; set; } = new List<PersonInMovieViewModel>();
    }
}

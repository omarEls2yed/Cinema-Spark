using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class MovieCastViewModel
    {
        public int MovieId { get; set; }
        public string? MovieTitle { get; set; }

        [Required(ErrorMessage = "Please select a person from the list.")]
        [Display(Name = "Person")]
        public int PersonId { get; set; }

        public string? PersonFullName { get; set; }
        public string? Nationality { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? ProfileImageUrl { get; set; }
        public IEnumerable<SelectListItem>? AvailablePersons { get; set; }

        [Required(ErrorMessage = "The role name is required.")]
        [StringLength(100, ErrorMessage = "The role name cannot be longer than 100 characters.")]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }
    }
}
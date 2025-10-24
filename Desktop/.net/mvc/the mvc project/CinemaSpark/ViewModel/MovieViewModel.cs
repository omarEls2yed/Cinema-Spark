using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CinemaSpark.ViewModel
{
    public class MovieViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "The movie must have a title.")]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(5000, ErrorMessage = "The synopsis is too long.")]
        [DataType(DataType.MultilineText)]
        public string? Synopsis { get; set; }

        [Display(Name = "Release Date")]
        [DataType(DataType.Date)]
        public DateTime? ReleaseDate { get; set; }

        [Display(Name = "Poster Image")]
        public IFormFile? PosterImageFile { get; set; }

        public string? PosterImageUrl { get; set; }

        [Display(Name = "YouTube Trailer URL")]
        [Url]
        public string? TrailerUrl { get; set; }

        [Display(Name = "Runtime (Minutes)")]
        public int? RuntimeMinutes { get; set; }

        [Display(Name = "MPAA Rating")]
        public string? RatingMPAA { get; set; }

        [Display(Name = "Country of Origin")]
        public string? CountryOfOrigin { get; set; }

        public string? Language { get; set; }

        [DataType(DataType.Currency)]
        public decimal? Budget { get; set; }

        [StringLength(5000, ErrorMessage = "The tagline is too long.")]
        [DataType(DataType.MultilineText)]
        public string? Tagline { get; set; }

        [Display(Name = "Genres")]
        public List<int>? SelectedGenreIds { get; set; } = new List<int>();

        [Display(Name = "Awards")]
        public List<int>? SelectedAwardIds { get; set; } = new List<int>();

        [NotMapped]
        public IEnumerable<SelectListItem>? AvailableGenres { get; set; }

        [NotMapped]
        public IEnumerable<SelectListItem>? AvailableAwards { get; set; }

        public ICollection<Rating>? Ratings { get; set; } = new HashSet<Rating>();
        public ICollection<MovieCast>? MovieCasts { get; set; } = new HashSet<MovieCast>();
        public ICollection<MovieGenre> MovieGenres { get; set; } = new HashSet<MovieGenre>();

        public bool IsInCurrentUserWatchlist { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace CinemaSpark.ViewModel
{
    public class WatchlistItemViewModel
    {
        public int MovieId { get; set; }

        [Display(Name = "Title")]
        public string MovieTitle { get; set; }

        [Display(Name = "Poster")]
        public string? PosterImageUrl { get; set; }

    }
}

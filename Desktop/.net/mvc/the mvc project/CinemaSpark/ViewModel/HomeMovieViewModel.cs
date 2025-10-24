namespace CinemaSpark.ViewModel
{
    public class HomeMovieViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string? PosterImageUrl { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public double AverageRating { get; set; } = 0; 
    }
}

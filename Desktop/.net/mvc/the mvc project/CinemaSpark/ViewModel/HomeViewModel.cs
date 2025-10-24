namespace CinemaSpark.ViewModel
{
    public class HomeViewModel
    {
        public HomeViewModel()
        {
            TopMovies = new List<HomeMovieViewModel>();
            TopActors = new List<HomeActorViewModel>();
        }

        public IEnumerable<HomeMovieViewModel> TopMovies { get; set; }
        public IEnumerable<HomeActorViewModel> TopActors { get; set; }
    }
}

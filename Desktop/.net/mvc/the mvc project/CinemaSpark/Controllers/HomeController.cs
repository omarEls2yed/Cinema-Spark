using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using CinemaSpark.ViewModel;

namespace CinemaSpark.Controllers
{
    public class HomeController(
       IUnitOfWorkRepository unitOfWorkRepository,
       IMapper mapper,
       ILogger<HomeController> logger) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<HomeController> _logger = logger;

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel();

            try
            {
                var allMovies = await _unitOfWorkRepository.MovieRepository.GetAllAsync();

                var moviesWithRatings = allMovies
                    .Where(m => m.Ratings.Any()) 
                    .OrderByDescending(m => m.Ratings.Average(r => r.Score))
                    .Take(10)
                    .ToList();

                viewModel.TopMovies = _mapper.Map<IEnumerable<HomeMovieViewModel>>(moviesWithRatings);

                var allPeople = await _unitOfWorkRepository.PersonRepository.GetAllAsync();

                var topActors = allPeople
                    .Where(p => p.MovieCasts.Any()) 
                    .OrderByDescending(p => p.MovieCasts.Count)
                    .Take(10)
                    .ToList();

                viewModel.TopActors = _mapper.Map<IEnumerable<HomeActorViewModel>>(topActors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page data.");
            }

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}

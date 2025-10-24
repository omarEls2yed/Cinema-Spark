using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.ViewModel;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CinemaSpark.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MovieCastController(
        IUnitOfWorkRepository unitOfWorkRepository,
        IMapper mapper,
        ILogger<MovieCastController> logger) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<MovieCastController> _logger = logger;
      
        private async Task<IEnumerable<SelectListItem>> GetAllPeopleSelectListAsync(int movieId)
        {
            var AllPeople = await _unitOfWorkRepository.PersonRepository.GetAllAsync();
            var existingCastIds = await _unitOfWorkRepository.MovieCastRepository.FindAnyAsync(e => e.MovieId == movieId);
            var People = existingCastIds.Select(e=>e.PersonId).ToHashSet();
            var PeopleNotInTheMovie = AllPeople.Where(e => !People.Contains(e.Id));
            return PeopleNotInTheMovie.Select(p => new SelectListItem
            {
                Value = p.Id.ToString(),
                Text = $"{p.FirstName} {p.LastName}"
            });
        }
        public async Task<IActionResult> Index(int MovieId)
        {
            var Movie = await _unitOfWorkRepository.MovieRepository.GetById(MovieId);
            if (Movie is null) return NotFound();
            ViewBag.MovieName = Movie.Title;
            ViewBag.MovieId = Movie.Id;
            var MovieCast = await _unitOfWorkRepository.MovieCastRepository.FindAnyAsync(e => e.MovieId == MovieId);
            var MappedMovieCast = _mapper.Map<IEnumerable<MovieCastViewModel>>(MovieCast);
            return View(MappedMovieCast);
        }
        [HttpGet]
        public async Task<IActionResult> Add(int MovieId)
        {
            var Movie = await _unitOfWorkRepository.MovieRepository.GetById(MovieId);
            if (Movie is null) return NotFound();
            var viewModel = new MovieCastViewModel()
            {
                MovieId = Movie.Id,
                MovieTitle = Movie.Title,
                AvailablePersons = await GetAllPeopleSelectListAsync(MovieId)
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(MovieCastViewModel Model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                   var MappedModel = _mapper.Map<MovieCast>(Model);
                   await _unitOfWorkRepository.MovieCastRepository.AddAsync(MappedModel);
                   await _unitOfWorkRepository.CompleteAsync();
                   return RedirectToAction(nameof(Index), new { movieId = Model.MovieId });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error adding cast member to movie {MovieId}", Model.MovieId);
                    ModelState.AddModelError("", "An unexpected error occurred.");
                }
            }
            var movie = await _unitOfWorkRepository.MovieRepository.GetById(Model.MovieId);
            Model.MovieTitle = movie?.Title;
            Model.AvailablePersons = await GetAllPeopleSelectListAsync(Model.MovieId);
            return View(Model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int movieId, int personId)
        {
            var movieCast = (await _unitOfWorkRepository.MovieCastRepository
                    .FindAnyAsync(mc => mc.MovieId == movieId && mc.PersonId == personId))
                .FirstOrDefault();
            if (movieCast == null) return NotFound();
            var viewModel = _mapper.Map<MovieCastViewModel>(movieCast);
            ViewBag.MovieTitle = viewModel.MovieTitle;
            ViewBag.PersonFullName = viewModel.PersonFullName;
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieCastViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var movieCastToUpdate = (await _unitOfWorkRepository.MovieCastRepository
                            .FindAnyAsync(mc => mc.MovieId == model.MovieId && mc.PersonId == model.PersonId))
                        .FirstOrDefault();
                    if (movieCastToUpdate == null) return NotFound();
                    movieCastToUpdate.RoleName = model.RoleName;
                    _unitOfWorkRepository.MovieCastRepository.Update(movieCastToUpdate);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index), new { movieId = model.MovieId });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating role for person {PersonId} in movie {MovieId}", model.PersonId, model.MovieId);
                    ModelState.AddModelError("", "An unexpected error occurred while updating the role.");
                }
            }
            var movie = await _unitOfWorkRepository.MovieRepository.GetById(model.MovieId);
            var person = await _unitOfWorkRepository.PersonRepository.GetById(model.PersonId);
            if (movie != null) ViewBag.MovieTitle = movie.Title;
            if (person != null) ViewBag.PersonFullName = $"{person.FirstName} {person.LastName}";
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Remove(int PersonId ,int MovieId)
        {
            var MatchedRow = (await _unitOfWorkRepository.MovieCastRepository.FindAnyAsync(movie =>
                movie.MovieId == MovieId && movie.PersonId == PersonId)).FirstOrDefault();
            if (MatchedRow is null) return NotFound();
            var MappedModel = _mapper.Map<MovieCastViewModel>(MatchedRow);
            return View(MappedModel);
        }

        [HttpPost, ActionName("Remove")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(MovieCastViewModel model)
        {
            var movieCastToDelete = (await _unitOfWorkRepository.MovieCastRepository
                    .FindAnyAsync(mc => mc.MovieId == model.MovieId && mc.PersonId == model.PersonId))
                .FirstOrDefault();
            if (movieCastToDelete != null)
            {
                _unitOfWorkRepository.MovieCastRepository.Delete(movieCastToDelete);
                await _unitOfWorkRepository.CompleteAsync();
            }
            return RedirectToAction(nameof(Index), new { movieId = model.MovieId });
        }
    }
}

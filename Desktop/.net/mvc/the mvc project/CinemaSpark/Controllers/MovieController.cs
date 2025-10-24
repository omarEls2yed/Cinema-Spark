using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.HelperMethods;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace CinemaSpark.Controllers
{
    public class MovieController(
        IUnitOfWorkRepository unitOfWorkRepository,
        IMapper mapper,
        ILogger<MovieController> logger,
        UserManager<ApplicationUser> userManager) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<MovieController> _logger = logger;
        private readonly UserManager<ApplicationUser> _userManager = userManager; 

        private async Task<IEnumerable<SelectListItem>> GetAllGenresSelectListAsync()
        {
            // instead of the ViewBag
            var genres = await _unitOfWorkRepository.GenreRepository.GetAllAsync();
            return genres.Select(g => new SelectListItem { Value = g.Id.ToString(), Text = g.GenreName });
        }
        private async Task<IEnumerable<SelectListItem>> GetAllPeopleSelectListAsync()
        {
            var people = await _unitOfWorkRepository.PersonRepository.GetAllAsync();
            return people.Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.FirstName} {p.LastName}" });
        }
        private async Task<IEnumerable<SelectListItem>> GetAllAwardsSelectListAsync()
        {
            var awards = await _unitOfWorkRepository.AwardRepository.GetAllAsync();
            return awards.Select(a => new SelectListItem { Value = a.Id.ToString(), Text = a.AwardName });
        }
        private void UpdateMovieRelationships(Movie movie, MovieViewModel model)
        {
            movie.MovieGenres.Clear();
            if (model.SelectedGenreIds != null)
            {
                foreach (var genreId in model.SelectedGenreIds)
                {
                    movie.MovieGenres.Add(new MovieGenre { GenreId = genreId });
                }
            }
           
            movie.MovieAwards.Clear();
            if (model.SelectedAwardIds != null)
            {
                foreach (var awardId in model.SelectedAwardIds)
                {
                    movie.MovieAwards.Add(new MovieAward { AwardId = awardId });
                }
            }
        }
        public async Task<IActionResult> Index(string? searchValue)
        {
            IEnumerable<Movie>? Movies;
            if (string.IsNullOrWhiteSpace(searchValue))
                Movies = await _unitOfWorkRepository.MovieRepository.GetAllAsync();
            else
                Movies = await _unitOfWorkRepository.MovieRepository.FindAnyAsync(M =>
                    M.Title.ToLower().Contains(searchValue.ToLower()));
            var mappedmovie = _mapper.Map<IEnumerable<MovieViewModel>>(Movies);
            return View(mappedmovie);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var MovieViewModel = new MovieViewModel()
            {
                AvailableGenres = await GetAllGenresSelectListAsync(),
                AvailableAwards = await GetAllAwardsSelectListAsync(),
            };
            return View(MovieViewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var MappedModel = _mapper.Map<Movie>(model);
                    if (!string.IsNullOrEmpty(MappedModel.TrailerUrl))
                        MappedModel.TrailerUrl = VideoHelper.GetYouTubeEmbedUrl(MappedModel.TrailerUrl);
                    if (model.PosterImageFile is not null)
                        MappedModel.PosterImageUrl = DocumentSettings.UploadFile(model.PosterImageFile,"images");
                    UpdateMovieRelationships(MappedModel, model);
                    await _unitOfWorkRepository.MovieRepository.AddAsync(MappedModel);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception e)
                {
                    _logger.LogError(e, "Error creating movie.");
                    ModelState.AddModelError("", "An unexpected error occurred while creating the movie.");
                }
            }
            model.AvailableAwards = await GetAllAwardsSelectListAsync();
            model.AvailableGenres = await GetAllGenresSelectListAsync();
            return View(model);
        }
        public async Task<IActionResult> Details(int id)
        {
            var model = await _unitOfWorkRepository.MovieRepository.GetById(id);
            if (model is null) return NotFound();
            var mappedmodel = _mapper.Map<MovieViewModel>(model);
            if (User.Identity.IsAuthenticated)
            {
                var userId = _userManager.GetUserId(User);
                var isInWatchlist = (await _unitOfWorkRepository.WatchlistItemRepository
                        .FindAnyAsync(wi => wi.ApplicationUserId == userId && wi.MovieId == id))
                    .Any();
                mappedmodel.IsInCurrentUserWatchlist = isInWatchlist;
            }
            return View(mappedmodel);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _unitOfWorkRepository.MovieRepository.GetById(id);
            if (model is null) return NotFound();
            var mappedmodel = _mapper.Map<MovieViewModel>(model);
            mappedmodel.AvailableAwards = await GetAllAwardsSelectListAsync();
            mappedmodel.AvailableGenres = await GetAllGenresSelectListAsync();
            return View(mappedmodel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MovieViewModel model,[FromRoute]int id)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var MovieToUpdate = await _unitOfWorkRepository.MovieRepository.GetById(id);
                    if (MovieToUpdate is null) return NotFound();
                    _mapper.Map(model, MovieToUpdate);
                    if (model.PosterImageFile is not null)
                        MovieToUpdate.PosterImageUrl = DocumentSettings.UploadFile(model.PosterImageFile, "images");
                    if (!string.IsNullOrWhiteSpace(model.TrailerUrl))
                        MovieToUpdate.TrailerUrl = VideoHelper.GetYouTubeEmbedUrl(model.TrailerUrl);
                    UpdateMovieRelationships(MovieToUpdate, model);
                    _unitOfWorkRepository.MovieRepository.Update(MovieToUpdate);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating movie with ID {MovieId}", id);
                    ModelState.AddModelError("", "An unexpected error occurred while updating the movie.");
                }
            }
            model.AvailableAwards = await GetAllAwardsSelectListAsync();
            model.AvailableGenres = await GetAllGenresSelectListAsync();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _unitOfWorkRepository.MovieRepository.GetById(id);
            if (model is null) return NotFound();
            var mappedmodel = _mapper.Map<MovieViewModel>(model);
            return View(mappedmodel);
        }

        [HttpPost, ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            try
            {
                var MovieToDelete = await _unitOfWorkRepository.MovieRepository.GetById(id);
                if (MovieToDelete is null) return NotFound();
                MovieToDelete.MovieGenres.Clear();
                MovieToDelete.MovieCasts.Clear();
                MovieToDelete.MovieAwards.Clear();
                if (!string.IsNullOrWhiteSpace(MovieToDelete.PosterImageUrl))
                    DocumentSettings.DeleteFile(MovieToDelete.PosterImageUrl, "images");
                _unitOfWorkRepository.MovieRepository.Delete(MovieToDelete);
                await _unitOfWorkRepository.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting movie with ID {MovieId}", id);
                return RedirectToAction(nameof(Delete), new { id = id, error = true });
            }
        }

    }
}
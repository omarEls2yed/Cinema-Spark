using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;

namespace CinemaSpark.Controllers
{
    public class RatingController(
        IUnitOfWorkRepository unitOfWorkRepository,
        IMapper mapper,
        ILogger<RatingController> logger) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        private readonly ILogger<RatingController> _logger = logger;
        //  to show all the rating accourding to a movie
        public async Task<IActionResult> Index(int MovieId)
        {
            var Movie = await _unitOfWorkRepository.MovieRepository.GetById(MovieId);
            ViewBag.AllRatings = Movie?.Ratings;
            var Model = new RatingViewModel() { MovieId = MovieId };
            return View(Model);
        }

        [HttpGet]
        public async Task<IActionResult> AddRate(int movieId, string applicationUserId)
        {
            var ratingExists = (await _unitOfWorkRepository.RatingRepository.FindAnyAsync(r =>
                r.ApplicationUserId == applicationUserId && r.MovieId == movieId)).FirstOrDefault();

            var movie = await _unitOfWorkRepository.MovieRepository.GetById(movieId);
            ViewBag.MovieTitle = movie?.Title;
            var viewModel = new RatingViewModel
            {
                MovieId = movieId,
                ApplicationUserId = applicationUserId
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRate(RatingViewModel model)
        {
            var ratingExists = (await _unitOfWorkRepository.RatingRepository.FindAnyAsync(r =>
                r.ApplicationUserId == model.ApplicationUserId && r.MovieId == model.MovieId)).Any();
            if (ratingExists)
            {
                TempData["RatingError"] = "You have already submitted a rating for this movie. Please edit or delete your existing review.";
                return RedirectToAction("Details", "Movie", new { id = model.MovieId });
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var mappedModel = _mapper.Map<Rating>(model);
                    mappedModel.DatePosted = DateTime.UtcNow;
                    await _unitOfWorkRepository.RatingRepository.AddAsync(mappedModel);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction("Details", "Movie", new { id = model.MovieId });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error adding rating for user {UserId} on movie {MovieId}",
                        model.ApplicationUserId, model.MovieId);
                    TempData["RatingError"] = "An unexpected error occurred while saving your rating.";
                    return RedirectToAction("Details", "Movie", new { id = model.MovieId });
                }
            }
            TempData["RatingError"] = "The score must be between 1 and 10.";
            return RedirectToAction("Details", "Movie", new { id = model.MovieId });
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int ratingId)
        {
            var rating = await _unitOfWorkRepository.RatingRepository.GetById(ratingId);
            if (rating is null) return NotFound();

            var movie = await _unitOfWorkRepository.MovieRepository.GetById(rating.MovieId);
            ViewBag.MovieTitle = movie?.Title;

            var viewModel = _mapper.Map<RatingViewModel>(rating);
            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RatingViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingRating = await _unitOfWorkRepository.RatingRepository.GetById(model.Id);
                    if (existingRating is null) return NotFound();
                    _mapper.Map(model, existingRating);
                    _unitOfWorkRepository.RatingRepository.Update(existingRating);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction("Details", "Movie", new { id = model.MovieId });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error Editing Rate for user {UserId} on movie {MovieId}",
                        model.ApplicationUserId, model.MovieId);
                    ModelState.AddModelError("", "An unexpected error occurred while editing your rating.");
                }
            }
            var movie = await _unitOfWorkRepository.MovieRepository.GetById(model.MovieId);
            ViewBag.MovieTitle = movie?.Title;
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int ratingId)
        {
            var rating = await _unitOfWorkRepository.RatingRepository.GetById(ratingId);
            if (rating is null) return NotFound();

            var movie = await _unitOfWorkRepository.MovieRepository.GetById(rating.MovieId);
            ViewBag.MovieTitle = movie?.Title;

            var viewModel = _mapper.Map<RatingViewModel>(rating);
            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(RatingViewModel model)
        {
            try
            {
                var ratingToDelete = await _unitOfWorkRepository.RatingRepository.GetById(model.Id);
                if (ratingToDelete is null) return NotFound();

                var movieId = ratingToDelete.MovieId; 

                _unitOfWorkRepository.RatingRepository.Delete(ratingToDelete);
                await _unitOfWorkRepository.CompleteAsync();

                return RedirectToAction("Details", "Movie", new { id = movieId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error Deleting Rate for rating ID {RatingId}", model.Id);
                ModelState.AddModelError("", "An unexpected error occurred while deleting your rating.");
                var movie = await _unitOfWorkRepository.MovieRepository.GetById(model.MovieId);
                ViewBag.MovieTitle = movie?.Title;
                return View("Delete", model);
            }
        }
    }
}

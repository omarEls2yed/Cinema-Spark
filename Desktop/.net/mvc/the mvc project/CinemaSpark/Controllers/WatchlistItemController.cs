using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CinemaSpark.Controllers
{
    public class WatchlistItemController(IUnitOfWorkRepository unitOfWorkRepository, IMapper mapper) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Toggle(int MovieId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();
            var Existing =
                (await _unitOfWorkRepository.WatchlistItemRepository.FindAnyAsync(t =>
                    t.MovieId == MovieId && t.ApplicationUserId == userId))
                .FirstOrDefault();
            bool isWatched = false;
            if (Existing != null)
            {
                _unitOfWorkRepository.WatchlistItemRepository.Delete(Existing);
                isWatched = false;
            }
            else
            {
                isWatched = true;
                var NewWatchList = new WatchlistItem()
                {
                    ApplicationUserId = userId,
                    MovieId = MovieId
                };
                await _unitOfWorkRepository.WatchlistItemRepository.AddAsync(NewWatchList);
            }
            await _unitOfWorkRepository.CompleteAsync();
            return Json(new { success = true, watched = isWatched });
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();
            var theCurrentUserWatchlist = await _unitOfWorkRepository.WatchlistItemRepository.FindAnyAsync(e => e.ApplicationUserId == userId);
            var viewModel = _mapper.Map<IEnumerable<WatchlistItemViewModel>>(theCurrentUserWatchlist);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int movieId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();
            var itemToRemove = (await _unitOfWorkRepository.WatchlistItemRepository
                    .FindAnyAsync(wi => wi.ApplicationUserId == userId && wi.MovieId == movieId))
                .FirstOrDefault();
            if (itemToRemove != null)
            {
                _unitOfWorkRepository.WatchlistItemRepository.Delete(itemToRemove);
                await _unitOfWorkRepository.CompleteAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

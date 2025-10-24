using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaSpark.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AwardController(IUnitOfWorkRepository unitOfWorkRepository, IMapper mapper) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        public async Task<IActionResult> Index(string? searchValue)
        {
            IEnumerable<Award>? awards;
            if (!string.IsNullOrWhiteSpace(searchValue))
                awards = await _unitOfWorkRepository.AwardRepository.FindAnyAsync(a => a.AwardName.ToLower().Contains(searchValue.ToLower()));
            else
                awards = await _unitOfWorkRepository.AwardRepository.GetAllAsync();
            var awardViewModels = _mapper.Map<IEnumerable<AwardViewModel>>(awards);
            return View(awardViewModels);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AwardViewModel model)
        {
            if (ModelState.IsValid)
            {
                var mappedAward = _mapper.Map<Award>(model);
                await _unitOfWorkRepository.AwardRepository.AddAsync(mappedAward);
                await _unitOfWorkRepository.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        public async Task<IActionResult> Details(int id)
        {
            var model = await _unitOfWorkRepository.AwardRepository.GetById(id);
            if (model == null) return NotFound();
            var mappedViewModel = _mapper.Map<AwardViewModel>(model);
            return View(mappedViewModel);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _unitOfWorkRepository.AwardRepository.GetById(id);
            if (model == null) return NotFound();
            var mappedViewModel = _mapper.Map<AwardViewModel>(model);
            return View(mappedViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AwardViewModel model, [FromRoute] int id)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var awardToUpdate = await _unitOfWorkRepository.AwardRepository.GetById(id);
                    if (awardToUpdate is null) return NotFound();
                    _mapper.Map(model, awardToUpdate);
                    _unitOfWorkRepository.AwardRepository.Update(awardToUpdate);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the data.");
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var model = await _unitOfWorkRepository.AwardRepository.GetById(id);
            if (model == null) return NotFound();
            var mappedViewModel = _mapper.Map<AwardViewModel>(model);
            return View(mappedViewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var awardToDelete = await _unitOfWorkRepository.AwardRepository.GetById(id);
                if (awardToDelete == null) return NotFound();
                _unitOfWorkRepository.AwardRepository.Delete(awardToDelete);
                await _unitOfWorkRepository.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                return RedirectToAction(nameof(Delete), new { id = id, error = true });
            }
        }
    }
}


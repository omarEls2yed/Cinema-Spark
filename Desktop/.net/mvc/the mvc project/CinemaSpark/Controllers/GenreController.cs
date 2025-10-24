using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.ViewModel;
using DataAccessLayer.dbContext;
using DataAccessLayer.Models;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CinemaSpark.Controllers
{
    [Authorize(Roles = "Admin")]
    public class GenreController(IUnitOfWorkRepository unitOfWorkRepository,IMapper mapper) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        public async Task<IActionResult> Index(string? searchvalue)
        {
            IEnumerable<Genre>? Genres;
            if (!string.IsNullOrWhiteSpace(searchvalue))
            {
                Genres = await _unitOfWorkRepository.GenreRepository.FindAnyAsync(g =>
                    g.GenreName.ToLower().Contains(searchvalue.ToLower()));
            }
            else
                Genres = await _unitOfWorkRepository.GenreRepository.GetAllAsync();
            var MappedModel = _mapper.Map<IEnumerable<GenreViewModel>>(Genres);
            return View(MappedModel);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GenreViewModel model)
        {
            if (ModelState.IsValid)
            {
                var MappedModel = _mapper.Map<Genre>(model);
                await _unitOfWorkRepository.GenreRepository.AddAsync(MappedModel);
                await _unitOfWorkRepository.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }
        public async Task<IActionResult> Details(int id)
        {
            var model = await _unitOfWorkRepository.GenreRepository.GetById(id);
            if (model is null) return NotFound();
            var MappedModel = _mapper.Map<GenreViewModel>(model);
            return View(MappedModel);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _unitOfWorkRepository.GenreRepository.GetById(id);
            if (model is null) return NotFound();
            var MappedModel = _mapper.Map<GenreViewModel>(model);
            return View(MappedModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GenreViewModel model , [FromRoute]int id)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                try
                {
                    var GenreToEdit = await _unitOfWorkRepository.GenreRepository.GetById(id);
                    if (GenreToEdit is null) return NotFound();
                    _mapper.Map(model, GenreToEdit);
                    _unitOfWorkRepository.GenreRepository.Update(GenreToEdit);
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
            var model = await _unitOfWorkRepository.GenreRepository.GetById(id);
            if (model is null) return NotFound();
            var MappedModel = _mapper.Map<GenreViewModel>(model);
            return View(MappedModel);
        }

        [HttpPost,ActionName(nameof(Delete))]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            try
            {
                var GenreToDelete = await _unitOfWorkRepository.GenreRepository.GetById(id);
                if (GenreToDelete is null) return NotFound();
                _unitOfWorkRepository.GenreRepository.Delete(GenreToDelete);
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

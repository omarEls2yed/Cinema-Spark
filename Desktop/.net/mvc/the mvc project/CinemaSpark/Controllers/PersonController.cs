using AutoMapper;
using BusinessLogicLayer.Interfaces;
using CinemaSpark.HelperMethods;
using CinemaSpark.ViewModel;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace CinemaSpark.Controllers
{
    public class PersonController(
        IUnitOfWorkRepository unitOfWorkRepository,
        IMapper mapper,
        IWebHostEnvironment host,
        ILogger<PersonController> logger) : Controller
    {
        private readonly IUnitOfWorkRepository _unitOfWorkRepository = unitOfWorkRepository;
        private readonly IMapper _mapper = mapper;
        private readonly IWebHostEnvironment _host = host;
        private readonly ILogger<PersonController> _logger = logger;

        public async Task<IActionResult> Index(string? searchValue)
        {
            IEnumerable<Person> persons;
            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                var lowerSearch = searchValue.ToLower();
                persons = await _unitOfWorkRepository.PersonRepository.FindAnyAsync(p =>
                    p.FirstName.ToLower().Contains(lowerSearch) ||
                    (p.LastName != null && p.LastName.ToLower().Contains(lowerSearch))
                );
            }
            else persons = await _unitOfWorkRepository.PersonRepository.GetAllAsync();
            var mappedViewModel = _mapper.Map<IEnumerable<PersonViewModel>>(persons);
            return View(mappedViewModel);
        }

        public async Task<IActionResult> Details(int id)
        {
            var person = (await _unitOfWorkRepository.PersonRepository.FindAnyAsync(p => p.Id == id)).FirstOrDefault();
            if (person == null) return NotFound();
            var mappedViewModel = _mapper.Map<PersonViewModel>(person);
            return View(mappedViewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PersonViewModel model)
        {
            if (model.ProfileImageFile != null)
            {
                if (!DocumentSettings.IsImageFile(model.ProfileImageFile))
                    ModelState.AddModelError("ProfileImageFile", "Invalid file type. Please upload a valid image file (e.g., .jpg, .png).");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var person = _mapper.Map<Person>(model);
                    if (model.ProfileImageFile != null)
                        person.ProfileImageUrl = DocumentSettings.UploadFile(model.ProfileImageFile, "images");
                    await _unitOfWorkRepository.PersonRepository.AddAsync(person);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while creating a new person.");
                    ModelState.AddModelError(string.Empty, "An unexpected error occurred while saving the data.");
                }
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var person = await _unitOfWorkRepository.PersonRepository.GetById(id);
            if (person == null) return NotFound();
            var mappedViewModel = _mapper.Map<PersonViewModel>(person);
            return View(mappedViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PersonViewModel model, [FromRoute] int id)
        {
            if (id != model.Id) return BadRequest();
            if (model.ProfileImageFile != null)
            {
                if (!DocumentSettings.IsImageFile(model.ProfileImageFile))
                    ModelState.AddModelError("ProfileImageFile", "Invalid file type. Please upload a valid image file.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var personToUpdate = await _unitOfWorkRepository.PersonRepository.GetById(id);
                    if (personToUpdate == null) return NotFound();
                    if (model.ProfileImageFile != null)
                    {
                        if (!string.IsNullOrEmpty(personToUpdate.ProfileImageUrl))
                            DocumentSettings.DeleteFile(personToUpdate.ProfileImageUrl, "images");
                        personToUpdate.ProfileImageUrl = DocumentSettings.UploadFile(model.ProfileImageFile, "images");
                    }
                    _mapper.Map(model, personToUpdate);
                    _unitOfWorkRepository.PersonRepository.Update(personToUpdate);
                    await _unitOfWorkRepository.CompleteAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while updating person with ID {PersonId}", id);
                    ModelState.AddModelError(string.Empty, "An unexpected error occurred while saving the data.");
                }
            }
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _unitOfWorkRepository.PersonRepository.GetById(id);
            if (person == null) return NotFound();
            var mappedViewModel = _mapper.Map<PersonViewModel>(person);
            return View(mappedViewModel);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var personToDelete = await _unitOfWorkRepository.PersonRepository.GetById(id);
            if (personToDelete == null) return NotFound();
            try
            {
                if (!string.IsNullOrEmpty(personToDelete.ProfileImageUrl))
                    DocumentSettings.DeleteFile(personToDelete.ProfileImageUrl, "images");
                _unitOfWorkRepository.PersonRepository.Delete(personToDelete);
                await _unitOfWorkRepository.CompleteAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while deleting person with ID {PersonId}", id);
                ModelState.AddModelError(string.Empty, "An error occurred while deleting the data.");
                var mappedViewModel = _mapper.Map<PersonViewModel>(personToDelete);
                return View("Delete", mappedViewModel);
            }
        }
    }
}


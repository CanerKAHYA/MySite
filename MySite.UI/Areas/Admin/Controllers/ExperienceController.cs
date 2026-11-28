using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Experience;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    public class ExperienceController : AdminBaseController
    {
        private readonly IExperienceService _experienceService;

        public ExperienceController(IExperienceService experienceService) => _experienceService = experienceService;

        public IActionResult Index() => View(_experienceService.GetAll());

        [HttpGet]
        public IActionResult Create() => View(new ExperienceCreateDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ExperienceCreateDto dto)
        {
            var result = _experienceService.Add(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                return View(dto);
            }
            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dto = _experienceService.GetForEdit(id);
            return dto is null ? NotFound() : View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ExperienceUpdateDto dto)
        {
            var result = _experienceService.Update(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                return View(dto);
            }
            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var result = _experienceService.Delete(id);
            if (result.IsSuccess) Success(result.Message); else Error(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

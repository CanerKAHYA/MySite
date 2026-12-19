using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Skill;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    public class SkillController : AdminBaseController
    {
        private readonly ISkillService _skillService;

        public SkillController(ISkillService skillService) => _skillService = skillService;

        public IActionResult Index() => View(_skillService.GetAll());

        [HttpGet]
        public IActionResult Create() => View(new SkillCreateDto { Level = 50 });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(SkillCreateDto dto)
        {
            var result = _skillService.Add(dto);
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
            var dto = _skillService.GetForEdit(id);
            return dto is null ? NotFound() : View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(SkillUpdateDto dto)
        {
            var result = _skillService.Update(dto);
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
            var result = _skillService.Delete(id);
            if (result.IsSuccess) Success(result.Message); else Error(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

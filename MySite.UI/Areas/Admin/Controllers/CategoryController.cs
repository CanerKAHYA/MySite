using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Category;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    public class CategoryController : AdminBaseController
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService) => _categoryService = categoryService;

        public IActionResult Index() => View(_categoryService.GetAll());

        [HttpGet]
        public IActionResult Create() => View(new CategoryCreateDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CategoryCreateDto dto)
        {
            var result = _categoryService.Add(dto);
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
            var dto = _categoryService.GetForEdit(id);
            return dto is null ? NotFound() : View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CategoryUpdateDto dto)
        {
            var result = _categoryService.Update(dto);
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
            var result = _categoryService.Delete(id);
            if (result.IsSuccess) Success(result.Message); else Error(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Project;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    public class ProjectController : AdminBaseController
    {
        private readonly IProjectService _projectService;
        private readonly ICategoryService _categoryService;

        public ProjectController(IProjectService projectService, ICategoryService categoryService)
        {
            _projectService = projectService;
            _categoryService = categoryService;
        }

        public IActionResult Index() => View(_projectService.GetAll());

        [HttpGet]
        public IActionResult Create()
        {
            LoadCategories();
            return View(new ProjectCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ProjectCreateDto dto)
        {
            var result = _projectService.Add(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                LoadCategories(dto.CategoryId);
                return View(dto);
            }
            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var dto = _projectService.GetForEdit(id);
            if (dto is null) return NotFound();
            LoadCategories(dto.CategoryId);
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ProjectUpdateDto dto)
        {
            var result = _projectService.Update(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                LoadCategories(dto.CategoryId);
                return View(dto);
            }
            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var result = _projectService.Delete(id);
            if (result.IsSuccess) Success(result.Message); else Error(result.Message);
            return RedirectToAction(nameof(Index));
        }

        // Kategori açılır listesi (dropdown) için veri
        private void LoadCategories(int? selectedId = null)
            => ViewBag.Categories = new SelectList(_categoryService.GetAll(), "Id", "Name", selectedId);
    }
}

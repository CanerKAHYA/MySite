using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Message;
using MySite.UI.Extensions;
using MySite.UI.Models;

namespace MySite.UI.Controllers
{
    // Ziyaretçi tarafı. Dikkat: DbContext değil, Core'daki servis interface'leri kullanılıyor.
    public class HomeController : Controller
    {
        private readonly IAboutService _aboutService;
        private readonly IProjectService _projectService;
        private readonly ICategoryService _categoryService;
        private readonly ISkillService _skillService;
        private readonly IExperienceService _experienceService;
        private readonly IMessageService _messageService;

        public HomeController(IAboutService aboutService, IProjectService projectService,
                              ICategoryService categoryService, ISkillService skillService,
                              IExperienceService experienceService, IMessageService messageService)
        {
            _aboutService = aboutService;
            _projectService = projectService;
            _categoryService = categoryService;
            _skillService = skillService;
            _experienceService = experienceService;
            _messageService = messageService;
        }

        public IActionResult Index()
        {
            var model = new HomeIndexViewModel
            {
                About = _aboutService.Get(),
                Skills = _skillService.GetAll().Take(6).ToList(),
                Projects = _projectService.GetAll().Take(3).ToList()
            };
            return View(model);
        }

        public IActionResult About()
        {
            var model = new AboutPageViewModel
            {
                About = _aboutService.Get(),
                Experiences = _experienceService.GetAll()
            };
            return View(model);
        }

        public IActionResult Projects(int? categoryId)
        {
            var model = new ProjectsViewModel
            {
                Projects = _projectService.GetAll(categoryId),
                Categories = _categoryService.GetAll().Where(c => c.ProjectCount > 0).ToList(),
                SelectedCategoryId = categoryId
            };
            return View(model);
        }

        public IActionResult ProjectDetail(int id)
        {
            var project = _projectService.GetById(id);
            if (project is null) return NotFound();
            return View(project);
        }

        public IActionResult Skills() => View(_skillService.GetAll());

        [HttpGet]
        public IActionResult Contact()
        {
            ViewBag.About = _aboutService.Get();
            return View(new MessageCreateDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(MessageCreateDto dto)
        {
            var result = _messageService.Send(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                ViewBag.About = _aboutService.Get();
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            ViewBag.StatusCode = statusCode;
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

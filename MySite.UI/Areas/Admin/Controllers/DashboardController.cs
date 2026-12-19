using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Auth;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    public class DashboardController : AdminBaseController
    {
        private readonly IDashboardService _dashboardService;
        private readonly IMessageService _messageService;
        private readonly IAuthService _authService;

        public DashboardController(IDashboardService dashboardService, IMessageService messageService, IAuthService authService)
        {
            _dashboardService = dashboardService;
            _messageService = messageService;
            _authService = authService;
        }

        public IActionResult Index()
        {
            ViewBag.LatestMessages = _messageService.GetAll().Take(5).ToList();
            return View(_dashboardService.GetSummary());
        }

        [HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordDto());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(ChangePasswordDto dto)
        {
            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");
            var result = _authService.ChangePassword(adminId, dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                return View(new ChangePasswordDto());
            }

            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

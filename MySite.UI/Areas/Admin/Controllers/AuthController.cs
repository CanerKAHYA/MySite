using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.Auth;
using MySite.UI.Abstract;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly ICookieAuthService _cookieAuthService;

        public AuthController(IAuthService authService, ICookieAuthService cookieAuthService)
        {
            _authService = authService;
            _cookieAuthService = cookieAuthService;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");
            return View(new LoginDto { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = _authService.Login(dto);
            if (!result.IsSuccess || result.Data is null)
            {
                ModelState.AddServiceResult(result);
                dto.Password = string.Empty;
                return View(dto);
            }

            await _cookieAuthService.SignInAsync(HttpContext, result.Data);

            // Açık yönlendirme (open redirect) saldırısına karşı sadece site içi adreslere dön.
            if (!string.IsNullOrEmpty(dto.ReturnUrl) && Url.IsLocalUrl(dto.ReturnUrl))
                return LocalRedirect(dto.ReturnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _cookieAuthService.SignOutAsync(HttpContext);
            return RedirectToAction(nameof(Login));
        }
    }
}

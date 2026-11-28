using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;
using MySite.DTO.Concrete.About;
using MySite.UI.Extensions;

namespace MySite.UI.Areas.Admin.Controllers
{
    // Hakkımda tek kayıt olduğu için listeleme yerine doğrudan düzenleme ekranı vardır.
    public class AboutController : AdminBaseController
    {
        private readonly IAboutService _aboutService;

        public AboutController(IAboutService aboutService) => _aboutService = aboutService;

        [HttpGet]
        public IActionResult Index() => View(_aboutService.Get());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(AboutDto dto)
        {
            var result = _aboutService.Update(dto);
            if (!result.IsSuccess)
            {
                ModelState.AddServiceResult(result);
                return View(dto);
            }

            Success(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

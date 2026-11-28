using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MySite.UI.Areas.Admin.Controllers
{
    // Tüm admin controller'ları bundan türer: Admin alanında ve giriş zorunlu ([Authorize]).
    [Area("Admin")]
    [Authorize]
    public abstract class AdminBaseController : Controller
    {
        protected void Success(string message) => TempData["Success"] = message;
        protected void Error(string message) => TempData["Error"] = message;
    }
}

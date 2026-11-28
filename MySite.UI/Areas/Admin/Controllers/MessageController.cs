using Microsoft.AspNetCore.Mvc;
using MySite.Core.Abstract;

namespace MySite.UI.Areas.Admin.Controllers
{
    // İletişim formundan gelen mesajlar: listele, oku (okundu işaretle), sil.
    public class MessageController : AdminBaseController
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService) => _messageService = messageService;

        public IActionResult Index() => View(_messageService.GetAll());

        public IActionResult Detail(int id)
        {
            var message = _messageService.GetById(id, markAsRead: true);
            return message is null ? NotFound() : View(message);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var result = _messageService.Delete(id);
            if (result.IsSuccess) Success(result.Message); else Error(result.Message);
            return RedirectToAction(nameof(Index));
        }
    }
}

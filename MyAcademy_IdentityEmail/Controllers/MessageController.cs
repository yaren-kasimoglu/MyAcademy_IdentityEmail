using Microsoft.AspNetCore.Mvc;
using MyAcademy_IdentityEmail.Context;

namespace MyAcademy_IdentityEmail.Controllers
{
    public class MessageController : Controller
    {
        private readonly EmailContext _emailContext;

        public MessageController(EmailContext emailContext)
        {
            _emailContext = emailContext;
        }

        public IActionResult Inbox()
        {
            var values=_emailContext.Messages.ToList();
            return View(values);
        }

        public IActionResult SendBox()
        {
            return View();
        }

        public IActionResult CreateMessage()
        {
            return View();
        }
    }
}

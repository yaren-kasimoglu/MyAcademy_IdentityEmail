using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_IdentityEmail.Context;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;

namespace MyAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public MessageController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Inbox()
        {
            var user = await _userManager.GetUserAsync(User);

            var values = await _context.MessageRecipients
                .Where(r => r.ReceiverId == user!.Id && !r.IsDeleted && !r.Message.IsDraft)
                .Include(r => r.Message).ThenInclude(m => m.Sender)
                .Include(r => r.Message).ThenInclude(m => m.Category)
                .OrderByDescending(r => r.Message.SendDate)
                .ToListAsync();

            return View(values);
        }

        public async Task<IActionResult> Sendbox()
        {
            var user = await _userManager.GetUserAsync(User);

            var values = await _context.Messages
                .Where(m => m.SenderId == user!.Id && !m.IsDraft && !m.IsDeletedBySender)
                .Include(m => m.Category)
                .Include(m => m.Recipients).ThenInclude(r => r.Receiver)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            return View(values);
        }

        [HttpGet]
        public IActionResult CreateMessage()
        {
            return View(new CreateMessageViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMessage(CreateMessageViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var sender = await _userManager.GetUserAsync(User);
            var receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);

            if (receiver == null)
            {
                ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta ile kayıtlı bir kullanıcı yok.");
                return View(model);
            }

            var message = new Message
            {
                SenderId = sender!.Id,
                Subject = model.Subject,
                MessageDetail = model.MessageDetail,
                SendDate = DateTime.Now,
                CategoryId = model.CategoryId
            };

            message.Recipients.Add(new MessageRecipient
            {
                ReceiverId = receiver.Id,
                Type = RecipientType.To
            });

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return RedirectToAction("Sendbox");
        }

        public async Task<IActionResult> MessageDetail(int id)
        {
            var user = await _userManager.GetUserAsync(User);

            var message = await _context.Messages
                .Include(m => m.Sender)
                .Include(m => m.Category)
                .Include(m => m.Recipients).ThenInclude(r => r.Receiver)
                .FirstOrDefaultAsync(m => m.MessageId == id);

            if (message == null)
                return NotFound();

            var isSender = message.SenderId == user!.Id;
            var myCopy = message.Recipients.FirstOrDefault(r => r.ReceiverId == user.Id);

            // Ne gönderen ne alıcıysa bu mesajı göremez
            if (!isSender && myCopy == null)
                return NotFound();

            // Alıcı ilk kez açıyorsa okundu olarak işaretle
            if (myCopy != null && !myCopy.IsRead)
            {
                myCopy.IsRead = true;
                myCopy.ReadDate = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            ViewBag.IsSender = isSender;
            return View(message);
        }
    }
}
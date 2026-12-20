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

        public async Task<IActionResult> Inbox(int? categoryId)
        {
            var userId = _userManager.GetUserId(User);

            var values = await _context.MessageRecipients
                .Where(r => r.ReceiverId == userId && !r.IsDeleted && !r.Message.IsDraft)
                .Where(r => categoryId == null || r.Message.CategoryId == categoryId)
                .Include(r => r.Message).ThenInclude(m => m.Sender)
                .Include(r => r.Message).ThenInclude(m => m.Category)
                .OrderByDescending(r => r.Message.SendDate)
                .ToListAsync();

            if (categoryId != null)
            {
                var category = await _context.Categories.FindAsync(categoryId);
                if (category == null)
                    return NotFound();

                ViewData["PageTitle"] = "Etiket: " + category.CategoryName;
                ViewData["PageSubtitle"] = "Bu etiketle gelen mesajlarınız.";
                ViewData["EmptyText"] = "Bu etikete ait mesaj yok.";
            }

            return View(values);
        }

        public async Task<IActionResult> Starred()
        {
            var userId = _userManager.GetUserId(User);

            var values = await _context.MessageRecipients
                .Where(r => r.ReceiverId == userId && r.IsStarred && !r.IsDeleted && !r.Message.IsDraft)
                .Include(r => r.Message).ThenInclude(m => m.Sender)
                .Include(r => r.Message).ThenInclude(m => m.Category)
                .OrderByDescending(r => r.Message.SendDate)
                .ToListAsync();

            ViewData["PageTitle"] = "Yıldızlı Mesajlar";
            ViewData["PageSubtitle"] = "Yıldızladığınız mesajlar burada listelenir.";
            ViewData["EmptyText"] = "Henüz yıldızlı mesajınız yok.";

            return View("Inbox", values);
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

        public async Task<IActionResult> Drafts()
        {
            var userId = _userManager.GetUserId(User);

            var values = await _context.Messages
                .Where(m => m.SenderId == userId && m.IsDraft && !m.IsDeletedBySender)
                .Include(m => m.Category)
                .Include(m => m.Recipients).ThenInclude(r => r.Receiver)
                .OrderByDescending(m => m.SendDate)
                .ToListAsync();

            ViewData["IsDrafts"] = true;
            return View("SendBox", values);
        }

        [HttpGet]
        public async Task<IActionResult> CreateMessage(int? draftId)
        {

            await LoadCategoriesAsync();
            // Normal "Yeni Mesaj": boş form
            if (draftId == null)
                return View(new CreateMessageViewModel());

            // Taslak düzenleme: taslağı bul ve formu onunla doldur
            var userId = _userManager.GetUserId(User);
            var draft = await _context.Messages
                .Include(m => m.Recipients).ThenInclude(r => r.Receiver)
                .FirstOrDefaultAsync(m => m.MessageId == draftId && m.SenderId == userId
                                          && m.IsDraft && !m.IsDeletedBySender);

            if (draft == null)
                return NotFound();

            var model = new CreateMessageViewModel
            {
                DraftId = draft.MessageId,
                ReceiverEmail = draft.Recipients.FirstOrDefault()?.Receiver.Email ?? "",
                Subject = draft.Subject,
                MessageDetail = draft.MessageDetail,
                CategoryId = draft.CategoryId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(CreateMessageViewModel model, string? submitType)
        {
            await LoadCategoriesAsync();

            var userId = _userManager.GetUserId(User)!;
            bool isDraft = submitType == "draft";

            // Taslakta alanlar boş olabilir, gönderirken hepsi zorunlu
            if (isDraft)
                ModelState.Clear();
            else if (!ModelState.IsValid)
                return View(model);

            AppUser? receiver = null;
            if (!string.IsNullOrWhiteSpace(model.ReceiverEmail))
            {
                receiver = await _userManager.FindByEmailAsync(model.ReceiverEmail);

                if (receiver == null && !isDraft)
                {
                    ModelState.AddModelError(nameof(model.ReceiverEmail), "Bu e-posta ile kayıtlı bir kullanıcı yok.");
                    return View(model);
                }
            }

            Message? message;

            if (model.DraftId.HasValue)
            {
                // Var olan taslağı güncelle
                message = await _context.Messages
                    .Include(m => m.Recipients)
                    .FirstOrDefaultAsync(m => m.MessageId == model.DraftId && m.SenderId == userId && m.IsDraft);

                if (message == null)
                    return NotFound();

                message.Recipients.Clear(); // eski alıcıyı kaldır, aşağıda güncelini ekleyeceğiz
            }
            else
            {
                // Yeni mesaj
                message = new Message { SenderId = userId };
                _context.Messages.Add(message);
            }

            message.Subject = model.Subject ?? "";
            message.MessageDetail = model.MessageDetail ?? "";
            message.CategoryId = model.CategoryId;
            message.SendDate = DateTime.Now;
            message.IsDraft = isDraft;

            if (receiver != null)
            {
                message.Recipients.Add(new MessageRecipient
                {
                    ReceiverId = receiver.Id,
                    Type = RecipientType.To
                });
            }

            await _context.SaveChangesAsync();

            if (isDraft)
            {
                TempData["Info"] = "Taslak kaydedildi.";
                return RedirectToAction("CreateMessage", new { draftId = message.MessageId });
            }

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
            ViewBag.IsDeleted = myCopy?.IsDeleted ?? false;
            return View(message);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleStar(int id, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            var myCopy = await _context.MessageRecipients
                .FirstOrDefaultAsync(r => r.MessageId == id && r.ReceiverId == userId);

            if (myCopy == null)
                return NotFound();

            myCopy.IsStarred = !myCopy.IsStarred;
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Inbox");
        }

        public async Task<IActionResult> Trash()
        {
            var userId = _userManager.GetUserId(User);

            var values = await _context.MessageRecipients
                .Where(r => r.ReceiverId == userId && r.IsDeleted)
                .Include(r => r.Message).ThenInclude(m => m.Sender)
                .Include(r => r.Message).ThenInclude(m => m.Category)
                .OrderByDescending(r => r.Message.SendDate)
                .ToListAsync();

            ViewData["PageTitle"] = "Çöp Kutusu";
            ViewData["PageSubtitle"] = "Sildiğiniz mesajlar. Geri alarak gelen kutusuna taşıyabilirsiniz.";
            ViewData["EmptyText"] = "Çöp kutunuz boş.";
            ViewData["IsTrash"] = true;

            return View("Inbox", values);
        }

        [HttpPost]
        public async Task<IActionResult> MoveToTrash(int id)
        {
            var userId = _userManager.GetUserId(User);
            var myCopy = await _context.MessageRecipients
                .FirstOrDefaultAsync(r => r.MessageId == id && r.ReceiverId == userId);

            if (myCopy == null)
                return NotFound();

            myCopy.IsDeleted = true;
            await _context.SaveChangesAsync();

            TempData["Info"] = "Mesaj çöp kutusuna taşındı.";
            return RedirectToAction("Inbox");
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var userId = _userManager.GetUserId(User);
            var myCopy = await _context.MessageRecipients
                .FirstOrDefaultAsync(r => r.MessageId == id && r.ReceiverId == userId);

            if (myCopy == null)
                return NotFound();

            myCopy.IsDeleted = false;
            await _context.SaveChangesAsync();

            return RedirectToAction("Trash");
        }

        [HttpPost]
        public async Task<IActionResult> BulkAction(List<int> ids, string operation, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            if (ids.Count > 0)
            {
                // Sadece bu kullanıcının kendi kopyalarını getir
                var myCopies = await _context.MessageRecipients
                    .Where(r => r.ReceiverId == userId && ids.Contains(r.MessageId))
                    .ToListAsync();

                foreach (var copy in myCopies)
                {
                    switch (operation)
                    {
                        case "read":
                            copy.IsRead = true;
                            copy.ReadDate ??= DateTime.Now;
                            break;
                        case "unread":
                            copy.IsRead = false;
                            break;
                        case "delete":
                            copy.IsDeleted = true;
                            break;
                    }
                }

                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Inbox");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSent(List<int> ids, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            if (ids.Count > 0)
            {
                // Sadece bu kullanıcının GÖNDERDİĞİ mesajlar
                var myMessages = await _context.Messages
                    .Where(m => m.SenderId == userId && ids.Contains(m.MessageId))
                    .ToListAsync();

                foreach (var message in myMessages)
                {
                    message.IsDeletedBySender = true;
                }

                await _context.SaveChangesAsync();
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Sendbox");
        }

        private async Task LoadCategoriesAsync()
        {
            ViewBag.Categories = await _context.Categories
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
        }

    }
}
using System.Globalization;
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
    public class DashboardController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public DashboardController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var userId = user!.Id;

            // Ortak sorgular: bana gelen kopyalar ve benim gönderdiklerim
            var myInbox = _context.MessageRecipients
                .Where(r => r.ReceiverId == userId && !r.Message.IsDraft);
            var mySent = _context.Messages
                .Where(m => m.SenderId == userId && !m.IsDeletedBySender);

            var model = new DashboardViewModel
            {
                FullName = (user.Name + " " + user.Surname).Trim(),
                InboxCount = await myInbox.CountAsync(r => !r.IsDeleted),
                UnreadCount = await myInbox.CountAsync(r => !r.IsDeleted && !r.IsRead),
                StarredCount = await myInbox.CountAsync(r => !r.IsDeleted && r.IsStarred),
                TrashCount = await myInbox.CountAsync(r => r.IsDeleted),
                SentCount = await mySent.CountAsync(m => !m.IsDraft),
                DraftCount = await mySent.CountAsync(m => m.IsDraft)
            };

            // --- Son 7 gün ---
            var startDate = DateTime.Today.AddDays(-6); // bugün dahil 7 gün

            var receivedDates = await myInbox
                .Where(r => r.Message.SendDate >= startDate)
                .Select(r => r.Message.SendDate)
                .ToListAsync();

            var sentDates = await mySent
                .Where(m => !m.IsDraft && m.SendDate >= startDate)
                .Select(m => m.SendDate)
                .ToListAsync();

            var tr = new CultureInfo("tr-TR");
            for (int i = 0; i < 7; i++)
            {
                var day = startDate.AddDays(i);
                model.DayLabels.Add(day.ToString("d MMM ddd", tr));            // "14 Ara Pzt"
                model.ReceivedPerDay.Add(receivedDates.Count(d => d.Date == day));
                model.SentPerDay.Add(sentDates.Count(d => d.Date == day));
            }

            // --- Etiketlere göre gelen mesajlar ---
            var categoryGroups = await myInbox
                .Where(r => !r.IsDeleted)
                .GroupBy(r => r.Message.Category != null ? r.Message.Category.CategoryName : "Etiketsiz")
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .ToListAsync();

            model.CategoryNames = categoryGroups.Select(x => x.Name).ToList();
            model.CategoryCounts = categoryGroups.Select(x => x.Count).ToList();

            return View(model);
        }
    }
}
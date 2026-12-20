using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_IdentityEmail.Context;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;

namespace MyAcademy_IdentityEmail.ViewComponents.MessageLayoutViewComponents
{
    public class _MessageLayoutSidebarComponentPartial : ViewComponent
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public _MessageLayoutSidebarComponentPartial(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);

            var model = new SidebarViewModel
            {
                UnreadCount = await _context.MessageRecipients
                    .CountAsync(r => r.ReceiverId == userId && !r.IsRead && !r.IsDeleted && !r.Message.IsDraft),

                DraftCount = await _context.Messages
                    .CountAsync(m => m.SenderId == userId && m.IsDraft && !m.IsDeletedBySender),

                StarredCount = await _context.MessageRecipients
                    .CountAsync(r => r.ReceiverId == userId && r.IsStarred && !r.IsDeleted),

                Categories = await _context.Categories
                    .OrderBy(c => c.CategoryId)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}
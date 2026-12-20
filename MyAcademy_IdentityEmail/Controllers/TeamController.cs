using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAcademy_IdentityEmail.Context;
using MyAcademy_IdentityEmail.Entities;

namespace MyAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class TeamController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public TeamController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var teams = await _context.TeamGroups
                .Where(t => t.OwnerId == userId)
                .OrderBy(t => t.Name)
                .ToListAsync();
            return View(teams);
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, string memberEmails)
        {
            var emails = (memberEmails ?? "")
                .Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(e => e.Trim().ToLowerInvariant())
                .Distinct()
                .ToList();

            if (string.IsNullOrWhiteSpace(name) || emails.Count == 0)
            {
                TempData["TeamError"] = "Ekip adı ve en az bir üye gerekli.";
                return RedirectToAction("Index");
            }

            var notFound = new List<string>();
            foreach (var email in emails)
            {
                if (await _userManager.FindByEmailAsync(email) == null)
                    notFound.Add(email);
            }

            if (notFound.Count > 0)
            {
                TempData["TeamError"] = "Kayıtlı olmayan e-postalar: " + string.Join(", ", notFound);
                return RedirectToAction("Index");
            }

            _context.TeamGroups.Add(new TeamGroup
            {
                Name = name.Trim(),
                OwnerId = _userManager.GetUserId(User)!,
                MemberEmails = string.Join(", ", emails)
            });
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            var team = await _context.TeamGroups
                .FirstOrDefaultAsync(t => t.TeamGroupId == id && t.OwnerId == userId);

            if (team == null)
                return NotFound();

            _context.TeamGroups.Remove(team);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
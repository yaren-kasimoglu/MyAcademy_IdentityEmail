using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;

namespace MyAcademy_IdentityEmail.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public ProfileController(UserManager<AppUser> userManager, IWebHostEnvironment env)
        {
            _userManager = userManager;
            _env = env;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            return View(ToViewModel(user!));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid)
            {
                model.UserName = user!.UserName;
                model.Email = user.Email;
                model.ImageUrl = user.ImageUrl;
                return View(model);
            }

            user!.Name = model.Name;
            user.Surname = model.Surname;
            user.Description = model.Description;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Profiliniz güncellendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadPhoto(IFormFile? photo)
        {
            if (photo == null || photo.Length == 0)
            {
                TempData["PhotoError"] = "Lütfen bir fotoğraf seçin.";
                return RedirectToAction("Index");
            }

            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var extension = Path.GetExtension(photo.FileName).ToLowerInvariant();

            if (!allowed.Contains(extension))
            {
                TempData["PhotoError"] = "Sadece JPG, PNG veya WEBP yükleyebilirsiniz.";
                return RedirectToAction("Index");
            }

            if (photo.Length > 2 * 1024 * 1024)
            {
                TempData["PhotoError"] = "Fotoğraf en fazla 2 MB olabilir.";
                return RedirectToAction("Index");
            }

            var folder = Path.Combine(_env.WebRootPath, "uploads", "profiles");
            Directory.CreateDirectory(folder); // klasör yoksa oluşturur, varsa bir şey yapmaz

            var fileName = Guid.NewGuid() + extension;
            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            var user = await _userManager.GetUserAsync(User);

            // Eski fotoğrafı diskten sil
            if (!string.IsNullOrEmpty(user!.ImageUrl))
            {
                var oldPath = Path.Combine(_env.WebRootPath, user.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            user.ImageUrl = "/uploads/profiles/" + fileName;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Profil fotoğrafınız güncellendi.";
            return RedirectToAction("Index");
        }


        private static ProfileViewModel ToViewModel(AppUser user) => new()
        {
            Name = user.Name,
            Surname = user.Surname,
            Description = user.Description,
            UserName = user.UserName,
            Email = user.Email,
            ImageUrl = user.ImageUrl
        };
    }
}
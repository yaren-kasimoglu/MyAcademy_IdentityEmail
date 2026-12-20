using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;
using MyAcademy_IdentityEmail.Services;

namespace MyAcademy_IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly EmailService _emailService;

        public RegisterController(UserManager<AppUser> userManager, EmailService emailService)
        {
            _userManager = userManager;
            _emailService = emailService;
        }

        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
        {
            if (!ModelState.IsValid)
                return View(userRegisterViewModel);

            int validationCode = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000); //tahmin edilemeyen kod üretmek içinr andomdan çevrildi

            AppUser appUser = new AppUser()
            {
                Name = userRegisterViewModel.Name,
                Surname = userRegisterViewModel.Surname,
                Email = userRegisterViewModel.Email,
                UserName = userRegisterViewModel.UserName,
                ValidCode = validationCode,
                ValidCodeExpiresAt = DateTime.UtcNow.AddMinutes(3)
            };

            var result = await _userManager.CreateAsync(appUser, userRegisterViewModel.Password);

            if (result.Succeeded)
            {
                await _emailService.SendEmailAsync(
                    userRegisterViewModel.Email,
                    userRegisterViewModel.Name + " " + userRegisterViewModel.Surname,
                    "Doğrulama Kodu",
                    "Doğrulama Kodunuz: " + validationCode
                );

                return RedirectToAction("ConfirmEmail", new { email = userRegisterViewModel.Email });
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(userRegisterViewModel);
        }

        [HttpGet]
        public IActionResult ConfirmEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("SignUp");

            return View(new ConfirmEmailViewModel { Email = email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmEmail(ConfirmEmailViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            if (user == null || user.ValidCode == null)
            {
                ModelState.AddModelError("", "Doğrulama kodu geçersiz.");
                return View(model);
            }

            if (user.ValidCodeExpiresAt < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Kodun süresi doldu. Lütfen yeni kod isteyin.");
                return View(model);
            }

            if (user.ValidCode.ToString() != model.Code)
            {
                ModelState.AddModelError("", "Doğrulama kodu hatalı.");
                return View(model);
            }

            user.EmailConfirmed = true;
            user.ValidCode = null;
            user.ValidCodeExpiresAt = null;
            await _userManager.UpdateAsync(user);

            TempData["Success"] = "E-postanız doğrulandı, giriş yapabilirsiniz.";
            return RedirectToAction("SignIn", "Login");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendCode(string email) //ykodu yeniden gönder
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null || user.EmailConfirmed)
                return RedirectToAction("SignIn", "Login");

            int newCode = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000);
            user.ValidCode = newCode;
            user.ValidCodeExpiresAt = DateTime.UtcNow.AddMinutes(3);
            await _userManager.UpdateAsync(user);

            await _emailService.SendEmailAsync(
                user.Email!,
                user.Name + " " + user.Surname,
                "Yeni Doğrulama Kodu",
                "Yeni doğrulama kodunuz: " + newCode
            );

            TempData["Info"] = "Yeni kod gönderildi. Eski kod artık geçersiz.";
            return RedirectToAction("ConfirmEmail", new { email = user.Email });
        }
    }
}
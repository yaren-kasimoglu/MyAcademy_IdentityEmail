
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;
using MyAcademy_IdentityEmail.Services;

namespace MyAcademy_IdentityEmail.Controllers
{
    public class LoginController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly EmailService _emailService;

        public LoginController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        EmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(UserLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);

            if (user == null)
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                user,
                model.Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Inbox", "Message");
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError("", "Hesabınız geçici olarak kilitlendi.");
            }
            else if (result.IsNotAllowed && !user.EmailConfirmed)
            {
                TempData["Info"] = "Giriş yapabilmek için önce e-postanızı doğrulamalısınız.";
                return RedirectToAction("ConfirmEmail", "Register", new { email = user.Email });
            }
            //else if (result.RequiresTwoFactor)
            //{
            //    ModelState.AddModelError("", "İki aşamalı doğrulama gerekiyor.");
            //}
            else
            {
                ModelState.AddModelError("", "Kullanıcı adı veya şifre hatalı.");
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("SignIn");
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);

            // Kullanıcı yoksa da aynı mesajı gösteriyoruz: kimin kayıtlı olduğu dışarıdan anlaşılmasın
            if (user != null && user.EmailConfirmed)
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);

                var link = Url.Action("ResetPassword", "Login",
                    new { email = user.Email, token = token },
                    Request.Scheme);

                await _emailService.SendEmailAsync(
                    user.Email!,
                    user.Name + " " + user.Surname,
                    "Şifre Sıfırlama",
                    "Şifrenizi sıfırlamak için bu bağlantıya tıklayın:\n\n" + link
                );
            }

            TempData["Success"] = "E-posta adresiniz kayıtlıysa şifre sıfırlama bağlantısı gönderildi.";
            return RedirectToAction("ForgotPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword(string email, string token)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(token))
                return RedirectToAction("SignIn");

            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                ModelState.AddModelError("", "Bağlantı geçersiz veya süresi dolmuş.");
                return View(model);
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (result.Succeeded)
            {
                await _userManager.SetLockoutEndDateAsync(user, null); // kilitliyse kilidi aç
                TempData["Success"] = "Şifreniz güncellendi, yeni şifrenizle giriş yapabilirsiniz.";
                return RedirectToAction("SignIn");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }
    }
}

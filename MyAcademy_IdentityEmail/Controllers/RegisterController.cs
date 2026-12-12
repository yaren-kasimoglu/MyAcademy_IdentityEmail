using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;                   
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;
using MyAcademy_IdentityEmail.Entities;
using MyAcademy_IdentityEmail.Models;
using MyAcademy_IdentityEmail.Settings;

namespace MyAcademy_IdentityEmail.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SmtpSettings _smtp;

        public RegisterController(UserManager<AppUser> userManager, IOptions<SmtpSettings> smtpOptions)
        {
            _userManager = userManager;
            _smtp = smtpOptions.Value;
        }

        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]                 // ← CSRF koruması (madde 16)
        public async Task<IActionResult> SignUp(UserRegisterViewModel userRegisterViewModel)
        {
            Random random = new Random();

            int validationCode = random.Next(100000, 1000000);

            AppUser appUser = new AppUser()
            {
                Name = userRegisterViewModel.Name,
                Surname = userRegisterViewModel.Surname,
                Email = userRegisterViewModel.Email,
                UserName = userRegisterViewModel.UserName,
                ValidCode = validationCode
            };

            var result = await _userManager.CreateAsync(appUser, userRegisterViewModel.Password);

            if (result.Succeeded)
            {
                MimeMessage mimeMessage = new MimeMessage();

                MailboxAddress mailboxAddressFrom = new MailboxAddress(_smtp.SenderName, _smtp.SenderEmail); 
                mimeMessage.From.Add(mailboxAddressFrom);

                MailboxAddress mailboxAddressTo = new MailboxAddress(
                    userRegisterViewModel.Name + " " + userRegisterViewModel.Surname,
                    userRegisterViewModel.Email
                );
                mimeMessage.To.Add(mailboxAddressTo);

                mimeMessage.Subject = "Doğrulama Kodu";

                var bodyBuilder = new BodyBuilder();
                bodyBuilder.TextBody = "Doğrulama Kodunuz: " + validationCode;
                mimeMessage.Body = bodyBuilder.ToMessageBody();

                using SmtpClient smtpClient = new SmtpClient();                         

                smtpClient.Connect(_smtp.Host, _smtp.Port, SecureSocketOptions.StartTls); 
                smtpClient.Authenticate(_smtp.SenderEmail, _smtp.Password);              
                smtpClient.Send(mimeMessage);
                smtpClient.Disconnect(true);

                return RedirectToAction("SignIn", "Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View(userRegisterViewModel);
        }
    }
}
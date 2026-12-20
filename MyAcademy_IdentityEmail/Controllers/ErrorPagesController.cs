using Microsoft.AspNetCore.Mvc;

namespace MyAcademy_IdentityEmail.Controllers
{
    public class ErrorPagesController : Controller
    {
        public IActionResult Page401() => ErrorView("401", "bi-shield-lock",
            "Giriş yapmanız gerekiyor",
            "Bu sayfayı görmek için önce hesabınıza giriş yapmalısınız.");

        public IActionResult Page403() => ErrorView("403", "bi-slash-circle",
            "Bu sayfaya erişim izniniz yok",
            "Görüntülemeye çalıştığınız içerik başka bir kullanıcıya ait.");

        public IActionResult Page404() => ErrorView("404", "bi-envelope-x",
            "Aradığınız sayfa bulunamadı",
            "Bu adres taşınmış, silinmiş ya da hiç var olmamış olabilir.");

        public IActionResult Page500() => ErrorView("500", "bi-exclamation-triangle",
            "Beklenmeyen bir hata oluştu",
            "Sorun bizde. Lütfen biraz sonra tekrar deneyin.");

        private IActionResult ErrorView(string code, string icon, string title, string text)
        {
            ViewData["Code"] = code;
            ViewData["Icon"] = icon;
            ViewData["ErrorTitle"] = title;
            ViewData["ErrorText"] = text;
            return View("ErrorPage");
        }
    }
}
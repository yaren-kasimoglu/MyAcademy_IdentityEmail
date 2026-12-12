using System.ComponentModel.DataAnnotations;

namespace MyAcademy_IdentityEmail.Models
{
    public class ConfirmEmailViewModel
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğrulama kodu zorunludur.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Kod 6 haneli bir sayı olmalıdır.")]
        public string Code { get; set; } = string.Empty;
    }
}
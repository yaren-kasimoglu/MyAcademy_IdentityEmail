using System.ComponentModel.DataAnnotations;

namespace MyAcademy_IdentityEmail.Models
{
    public class CreateMessageViewModel
    {
        [Required(ErrorMessage = "Alıcı e-postası zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        public string ReceiverEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "Konu zorunludur.")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mesaj içeriği zorunludur.")]
        [StringLength(5000)]
        public string MessageDetail { get; set; } = string.Empty;

        public int? CategoryId { get; set; }

        public int? DraftId { get; set; }
    }
}
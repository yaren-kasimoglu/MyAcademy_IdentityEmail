using System.ComponentModel.DataAnnotations;

namespace MyAcademy_IdentityEmail.Models
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Ad zorunludur.")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad zorunludur.")]
        [StringLength(50)]
        public string Surname { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? ImageUrl { get; set; }
    }
}
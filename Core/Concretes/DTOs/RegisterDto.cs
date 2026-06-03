using System.ComponentModel.DataAnnotations;

namespace Core.Concretes.DTOs
{
    public class RegisterDto
    {
        [Required]
        [Display(Name = "Adınız", Prompt = "Adınız")]
        public string FirstName { get; set; } = null!;

        [Required]
        [Display(Name = "Soyadınız", Prompt = "Soyadınız")]
        public string LastName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [Display(Name = "E-posta Adresiniz", Prompt = "E-posta Adresiniz")]
        public string Email { get; set; } = null!;

        [Required]
        [Display(Name = "İl", Prompt = "İl")]
        public string City { get; set; } = null!;

        [Required]
        [Display(Name = "İlçe", Prompt = "İlçe")]
        public string District { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Parolanız", Prompt = "Parolanız")]
        public string Password { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Parolanızı Doğrulayın", Prompt = "Parolanızı Doğrulayın")]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}

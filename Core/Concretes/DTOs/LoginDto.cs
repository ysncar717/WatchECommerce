using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Concretes.DTOs
{
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        [Display(Name = "E-posta Adresiniz", Prompt = "E-posta Adresiniz")]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password", Prompt = "Parolanız")]
        public string Password { get; set; } = null!;

        [Display(Name = "Sizi Hatırlayalım")]
        public bool RememberMe { get; set; }
    }
}  
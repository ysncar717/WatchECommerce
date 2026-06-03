using AutoMapper;
using Core.Abstracts.IServices;
using Core.Concretes.DTOs;
using Core.Concretes.Entities;
using Microsoft.AspNetCore.Identity;
using Utilities.Responses;

namespace Business.Services
{
    public class LoginService : ILoginService
    {
       private readonly UserManager<ApplicationUser> userManager;
       private readonly SignInManager<ApplicationUser> signInManager;
       private readonly IMapper mapper;

       public LoginService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IMapper mapper)
       {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.mapper = mapper;
       }

        public async Task<IResult> LoginAsync(LoginDto model)
        {
            // Model validasyonu
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                return Result.Failure("Email ve şifre boş olamaz!", 400);
            }

            // Giriş denemesi
            var result = await signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);

            if (result.Succeeded)
            {
                return Result.Success();
            }
            else if (result.IsLockedOut)
            {
                // Hesap kilitli - çok fazla başarısız giriş denemesi
                return Result.Failure(
                    "Hesabınız güvenlik nedeniyle kilitlenmiştir. Lütfen daha sonra tekrar deneyin.",
                    403);
            }
            else if (result.IsNotAllowed)
            {
                // Kullanıcı giriş yapmaya izin verilmiyor (email onayı gerekli vb.)
                return Result.Failure(
                    "Bu hesapla giriş yapmaya izin verilmemiştir. Hesabınızı doğrulayın.",
                    403);
            }
            else if (result.RequiresTwoFactor)
            {
                // İki faktörlü kimlik doğrulama gerekli
                return Result.Failure(
                    "İki faktörlü kimlik doğrulama gereklidir.",
                    400);
            }
            else
            {
                // Genel başarısız giriş (yanlış kullanıcı adı veya şifre)
                return Result.Failure(
                    "Email veya şifre yanlış!",
                    401);
            }
        }
        

        public async Task LogoutAsync()  // Logging out the user
        {
            // Aktif oturumu sonlandırır
            await signInManager.SignOutAsync();
        }

        public async Task<IResult> RegisterAsync(RegisterDto model)
        {
            
            var applicationUser = mapper.Map<ApplicationUser>(model);
            
            applicationUser.UserName = model.Email;

            applicationUser.Address = "Belirtilmemiş";

            var result = await userManager.CreateAsync(applicationUser, model.Password);

            if (result.Succeeded)
            {
                return Result.Success();
            }
            else
            {
                
                return Result.Failure(result.Errors.Select(x => x.Description));
            }
        }
    }
}

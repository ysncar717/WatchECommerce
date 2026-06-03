using Core.Concretes.DTOs;
using Utilities.Responses;

namespace Core.Abstracts.IServices
{
    public interface ILoginService
    {
        Task<IResult> LoginAsync(LoginDto model);
        Task<IResult> RegisterAsync(RegisterDto model);
        Task LogoutAsync ();
    }
}

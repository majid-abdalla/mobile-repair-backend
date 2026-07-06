using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<bool> ChangePasswordAsync(ChangePasswordDto dto);
    }
}
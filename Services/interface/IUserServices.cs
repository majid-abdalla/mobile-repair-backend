using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync(bool includeInactive);
        Task<UserResponseDto> GetByIdAsync(int userId);
        Task<UserResponseDto> CreateAsync(UserCreateDto dto);
        Task<bool> SetActiveStatusAsync(int userId, bool isActive);
    }
}
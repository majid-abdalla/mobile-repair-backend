using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IDeviceBrandService
    {
        Task<List<DeviceBrandResponseDto>> GetAllAsync(bool includeInactive);
        Task<DeviceBrandResponseDto> GetByIdAsync(int brandId);
        Task<DeviceBrandResponseDto> CreateAsync(DeviceBrandCreateDto dto);
        Task<DeviceBrandResponseDto> UpdateAsync(int brandId, DeviceBrandUpdateDto dto);
        Task<bool> SetActiveStatusAsync(int brandId, bool isActive);
    }
}
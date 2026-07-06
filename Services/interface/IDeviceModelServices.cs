using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IDeviceModelService
    {
        Task<List<DeviceModelResponseDto>> GetAllAsync(int? brandId, bool includeInactive);
        Task<DeviceModelResponseDto> GetByIdAsync(int modelId);
        Task<DeviceModelResponseDto> CreateAsync(DeviceModelCreateDto dto);
        Task<DeviceModelResponseDto> UpdateAsync(int modelId, DeviceModelUpdateDto dto);
        Task<bool> SetActiveStatusAsync(int modelId, bool isActive);
    }
}
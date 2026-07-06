using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.Models;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface IDeviceModelRepository
    {
        Task<List<DeviceModel>> GetAllAsync(int? brandId, bool includeInactive);
        Task<DeviceModel?> GetByIdAsync(int modelId);
        Task<DeviceModel?> GetByBrandAndNameAsync(int brandId, string modelName);
        Task<int> CreateAsync(DeviceModel model);
        Task<bool> UpdateAsync(DeviceModel model);
        Task<bool> SetActiveStatusAsync(int modelId, bool isActive);
    }
}
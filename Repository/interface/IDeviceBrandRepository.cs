using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface IDeviceBrandRepository
    {
        Task<List<DeviceBrand>> GetAllAsync(bool includeInactive);
        Task<DeviceBrand?> GetByIdAsync(int brandId);
        Task<DeviceBrand?> GetByNameAsync(string brandName);
        Task<int> CreateAsync(DeviceBrand brand);
        Task<bool> UpdateAsync(DeviceBrand brand);
        Task<bool> SetActiveStatusAsync(int brandId, bool isActive);
    }
}
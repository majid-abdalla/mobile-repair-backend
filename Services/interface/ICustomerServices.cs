using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<PagedResultDto<CustomerResponseDto>> GetAllAsync(string? searchTerm, int pageNumber, int pageSize);
        Task<CustomerResponseDto> GetByIdAsync(int customerId);
        Task<CustomerResponseDto> CreateAsync(CustomerCreateDto dto);
        Task<CustomerResponseDto> UpdateAsync(int customerId, CustomerUpdateDto dto);
        Task<bool> SetActiveStatusAsync(int customerId, bool isActive);
        Task<bool> DeleteAsync(int customerId);  // ← cusub
    }
}
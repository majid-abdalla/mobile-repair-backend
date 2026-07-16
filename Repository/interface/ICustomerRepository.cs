using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.Models;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<(List<Customer> Items, int TotalCount)> GetAllAsync(string? searchTerm, int pageNumber, int pageSize);
        Task<Customer?> GetByIdAsync(int customerId);
        Task<Customer?> GetByPhoneAsync(string phone);
        Task<int> CreateAsync(Customer customer);
        Task<bool> UpdateAsync(Customer customer);
        Task<bool> SetActiveStatusAsync(int customerId, bool isActive);
        Task<bool> HasRepairsAsync(int customerId);  // ← cusub
        Task<bool> DeleteAsync(int customerId);       // ← cusub
    }
}
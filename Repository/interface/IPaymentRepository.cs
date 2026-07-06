using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.Models;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface IPaymentRepository
    {
        Task<(List<Payment> Items, int TotalCount)> GetAllAsync(
            DateTime? fromDate, DateTime? toDate, string? paymentMethod, int pageNumber, int pageSize);

        Task<List<Payment>> GetByRepairIdAsync(int repairId);

        Task<Payment?> GetByIdAsync(int paymentId);

        Task<int> CreateAsync(Payment payment);

        Task<decimal> GetTotalPaidByRepairIdAsync(int repairId);
    }
}
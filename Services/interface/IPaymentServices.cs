using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<PagedResultDto<PaymentResponseDto>> GetAllAsync(
            DateTime? fromDate, DateTime? toDate, string? paymentMethod, int pageNumber, int pageSize);

        Task<List<PaymentResponseDto>> GetByRepairIdAsync(int repairId);

        Task<PaymentResponseDto> GetByIdAsync(int paymentId);

        Task<PaymentResponseDto> CreateAsync(PaymentCreateDto dto, int receivedByUserId);

        Task<RepairBalanceDto> GetBalanceAsync(int repairId);
    }
}
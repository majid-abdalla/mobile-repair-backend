using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IRepairRepository _repairRepository;

        private static readonly string[] ValidPaymentMethods =
            { "Cash", "Card", "MobileMoney", "BankTransfer" };

        public PaymentService(IPaymentRepository paymentRepository, IRepairRepository repairRepository)
        {
            _paymentRepository = paymentRepository;
            _repairRepository = repairRepository;
        }

        public async Task<PagedResultDto<PaymentResponseDto>> GetAllAsync(
            DateTime? fromDate, DateTime? toDate, string? paymentMethod, int pageNumber, int pageSize)
        {
            var (items, totalCount) = await _paymentRepository.GetAllAsync(fromDate, toDate, paymentMethod, pageNumber, pageSize);

            return new PagedResultDto<PaymentResponseDto>
            {
                Items = items.ConvertAll(MapToResponse),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<PaymentResponseDto>> GetByRepairIdAsync(int repairId)
        {
            var payments = await _paymentRepository.GetByRepairIdAsync(repairId);
            return payments.ConvertAll(MapToResponse);
        }

        public async Task<PaymentResponseDto> GetByIdAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment is null)
                throw new KeyNotFoundException($"Payment with id {paymentId} was not found.");

            return MapToResponse(payment);
        }

        public async Task<PaymentResponseDto> CreateAsync(PaymentCreateDto dto, int receivedByUserId)
        {
            if (Array.IndexOf(ValidPaymentMethods, dto.PaymentMethod) == -1)
                throw new ArgumentException($"'{dto.PaymentMethod}' is not a valid payment method.");

            if (dto.Amount <= 0)
                throw new ArgumentException("Payment amount must be greater than zero.");

            var repair = await _repairRepository.GetByIdAsync(dto.RepairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {dto.RepairId} was not found.");

            if (repair.Status == "Cancelled")
                throw new InvalidOperationException("Cannot register a payment for a cancelled repair.");

            var costBasis = repair.ActualCost ?? repair.EstimatedCost;
            if (costBasis is not null)
            {
                var alreadyPaid = await _paymentRepository.GetTotalPaidByRepairIdAsync(dto.RepairId);
                if (alreadyPaid + dto.Amount > costBasis)
                {
                    var remaining = costBasis.Value - alreadyPaid;
                    throw new InvalidOperationException(
                        $"Payment exceeds the remaining balance. Remaining balance is {remaining:0.00}.");
                }
            }

            var payment = new Payment
            {
                RepairId = dto.RepairId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                ReceivedBy = receivedByUserId
            };

            var newId = await _paymentRepository.CreateAsync(payment);
            var created = await _paymentRepository.GetByIdAsync(newId);

            return MapToResponse(created!);
        }

        public async Task<RepairBalanceDto> GetBalanceAsync(int repairId)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            var totalPaid = await _paymentRepository.GetTotalPaidByRepairIdAsync(repairId);
            var totalCost = repair.ActualCost ?? repair.EstimatedCost;

            return new RepairBalanceDto
            {
                RepairId = repairId,
                TotalCost = totalCost,
                TotalPaid = totalPaid,
                Balance = totalCost is null ? null : totalCost - totalPaid
            };
        }

        private static PaymentResponseDto MapToResponse(Payment payment)
        {
            return new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                RepairId = payment.RepairId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                ReceivedBy = payment.ReceivedBy,
                ReceivedByName = payment.ReceivedByName
            };
        }
    }
}
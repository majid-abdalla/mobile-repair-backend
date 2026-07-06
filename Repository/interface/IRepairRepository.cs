using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface IRepairRepository
    {
        Task<(List<Repair> Items, int TotalCount)> GetAllAsync(
            string? status, int? customerId, int? technicianId, int pageNumber, int pageSize);

        Task<Repair?> GetByIdAsync(int repairId);

        Task<int> CreateAsync(Repair repair);

        Task<bool> UpdateIssueDescriptionAsync(int repairId, string issueDescription);

        Task<bool> AssignTechnicianAsync(int repairId, int technicianId);

        Task<bool> UpdateStatusAsync(int repairId, string status, DateTime? completedDate);

        Task<bool> UpdateCostsAsync(int repairId, decimal? estimatedCost, decimal? actualCost);
    }
}
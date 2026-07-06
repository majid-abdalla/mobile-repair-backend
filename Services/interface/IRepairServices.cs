using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;

namespace MobileRepairMangmentSystem.Services.Interfaces
{
    public interface IRepairService
    {
        Task<PagedResultDto<RepairResponseDto>> GetAllAsync(
            string? status, int? customerId, int? technicianId, int pageNumber, int pageSize);

        Task<RepairResponseDto> GetByIdAsync(int repairId);

        Task<RepairResponseDto> CreateAsync(RepairCreateDto dto, int registeredByUserId);

        Task<RepairResponseDto> UpdateIssueDescriptionAsync(int repairId, RepairUpdateIssueDto dto);

        Task<RepairResponseDto> AssignTechnicianAsync(int repairId, RepairAssignTechnicianDto dto);

        Task<RepairResponseDto> UpdateStatusAsync(int repairId, RepairStatusUpdateDto dto);

        Task<RepairResponseDto> UpdateCostsAsync(int repairId, RepairUpdateCostsDto dto);
    }
}
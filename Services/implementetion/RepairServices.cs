using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class RepairService : IRepairService
    {
        private readonly IRepairRepository _repairRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IDeviceModelRepository _modelRepository;
        private readonly IUserRepository _userRepository;

        private static readonly string[] ValidStatuses =
            { "Received", "InProgress", "Completed", "Delivered", "Cancelled" };

        // Defines which status a repair is allowed to move to next.
        // Delivered and Cancelled are terminal - no further transitions out of them.
        private static readonly Dictionary<string, string[]> AllowedTransitions = new()
        {
            ["Received"] = new[] { "InProgress", "Cancelled" },
            ["InProgress"] = new[] { "Completed", "Cancelled" },
            ["Completed"] = new[] { "Delivered" },
            ["Delivered"] = Array.Empty<string>(),
            ["Cancelled"] = Array.Empty<string>()
        };

        public RepairService(
            IRepairRepository repairRepository,
            ICustomerRepository customerRepository,
            IDeviceModelRepository modelRepository,
            IUserRepository userRepository)
        {
            _repairRepository = repairRepository;
            _customerRepository = customerRepository;
            _modelRepository = modelRepository;
            _userRepository = userRepository;
        }

        public async Task<PagedResultDto<RepairResponseDto>> GetAllAsync(
            string? status, int? customerId, int? technicianId, int pageNumber, int pageSize)
        {
            var (items, totalCount) = await _repairRepository.GetAllAsync(status, customerId, technicianId, pageNumber, pageSize);

            return new PagedResultDto<RepairResponseDto>
            {
                Items = items.ConvertAll(MapToResponse),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<RepairResponseDto> GetByIdAsync(int repairId)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            return MapToResponse(repair);
        }

        public async Task<RepairResponseDto> CreateAsync(RepairCreateDto dto, int registeredByUserId)
        {
            var customer = await _customerRepository.GetByIdAsync(dto.CustomerId);
            if (customer is null)
                throw new KeyNotFoundException($"Customer with id {dto.CustomerId} was not found.");
            if (!customer.IsActive)
                throw new InvalidOperationException("Cannot register a repair for an inactive customer.");

            var model = await _modelRepository.GetByIdAsync(dto.ModelId);
            if (model is null)
                throw new KeyNotFoundException($"Device model with id {dto.ModelId} was not found.");
            if (!model.IsActive)
                throw new InvalidOperationException("Cannot register a repair for an inactive device model.");

            var repair = new Repair
            {
                CustomerId = dto.CustomerId,
                ModelId = dto.ModelId,
                IssueDescription = dto.IssueDescription,
                RegisteredBy = registeredByUserId,
                EstimatedCost = dto.EstimatedCost
            };

            var newId = await _repairRepository.CreateAsync(repair);
            var created = await _repairRepository.GetByIdAsync(newId);

            return MapToResponse(created!);
        }

        public async Task<RepairResponseDto> UpdateIssueDescriptionAsync(int repairId, RepairUpdateIssueDto dto)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            await _repairRepository.UpdateIssueDescriptionAsync(repairId, dto.IssueDescription);

            var updated = await _repairRepository.GetByIdAsync(repairId);
            return MapToResponse(updated!);
        }

        public async Task<RepairResponseDto> AssignTechnicianAsync(int repairId, RepairAssignTechnicianDto dto)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            if (repair.Status != "Received" && repair.Status != "InProgress")
                throw new InvalidOperationException($"Cannot assign a technician to a repair that is already {repair.Status}.");

            var technician = await _userRepository.GetByIdAsync(dto.TechnicianId);
            if (technician is null)
                throw new KeyNotFoundException($"User with id {dto.TechnicianId} was not found.");
            if (technician.Role != "Technician")
                throw new InvalidOperationException("Selected user is not a Technician.");
            if (!technician.IsActive)
                throw new InvalidOperationException("Selected technician is inactive.");

            await _repairRepository.AssignTechnicianAsync(repairId, dto.TechnicianId);

            // Assigning a technician to a freshly-received repair automatically starts work on it.
            if (repair.Status == "Received")
            {
                await _repairRepository.UpdateStatusAsync(repairId, "InProgress", null);
            }

            var updated = await _repairRepository.GetByIdAsync(repairId);
            return MapToResponse(updated!);
        }

        public async Task<RepairResponseDto> UpdateStatusAsync(int repairId, RepairStatusUpdateDto dto)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            if (Array.IndexOf(ValidStatuses, dto.Status) == -1)
                throw new ArgumentException($"'{dto.Status}' is not a valid repair status.");

            if (Array.IndexOf(AllowedTransitions[repair.Status], dto.Status) == -1)
                throw new InvalidOperationException($"Cannot change status from {repair.Status} to {dto.Status}.");

            DateTime? completedDate = dto.Status switch
            {
                "Completed" => DateTime.UtcNow,
                "Delivered" => repair.CompletedDate,
                _ => null
            };

            await _repairRepository.UpdateStatusAsync(repairId, dto.Status, completedDate);

            var updated = await _repairRepository.GetByIdAsync(repairId);
            return MapToResponse(updated!);
        }

        public async Task<RepairResponseDto> UpdateCostsAsync(int repairId, RepairUpdateCostsDto dto)
        {
            var repair = await _repairRepository.GetByIdAsync(repairId);
            if (repair is null)
                throw new KeyNotFoundException($"Repair with id {repairId} was not found.");

            await _repairRepository.UpdateCostsAsync(repairId, dto.EstimatedCost, dto.ActualCost);

            var updated = await _repairRepository.GetByIdAsync(repairId);
            return MapToResponse(updated!);
        }

        private static RepairResponseDto MapToResponse(Repair repair)
        {
            return new RepairResponseDto
            {
                RepairId = repair.RepairId,
                CustomerId = repair.CustomerId,
                CustomerName = repair.CustomerName ?? string.Empty,
                ModelId = repair.ModelId,
                ModelName = repair.ModelName ?? string.Empty,
                IssueDescription = repair.IssueDescription,
                Status = repair.Status,
                TechnicianId = repair.TechnicianId,
                TechnicianName = repair.TechnicianName,
                RegisteredBy = repair.RegisteredBy,
                EstimatedCost = repair.EstimatedCost,
                ActualCost = repair.ActualCost,
                ReceivedDate = repair.ReceivedDate,
                CompletedDate = repair.CompletedDate
            };
        }
    }
}
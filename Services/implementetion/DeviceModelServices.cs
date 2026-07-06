using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class DeviceModelService : IDeviceModelService
    {
        private readonly IDeviceModelRepository _modelRepository;
        private readonly IDeviceBrandRepository _brandRepository;

        public DeviceModelService(IDeviceModelRepository modelRepository, IDeviceBrandRepository brandRepository)
        {
            _modelRepository = modelRepository;
            _brandRepository = brandRepository;
        }

        public async Task<List<DeviceModelResponseDto>> GetAllAsync(int? brandId, bool includeInactive)
        {
            var models = await _modelRepository.GetAllAsync(brandId, includeInactive);
            return models.ConvertAll(MapToResponse);
        }

        public async Task<DeviceModelResponseDto> GetByIdAsync(int modelId)
        {
            var model = await _modelRepository.GetByIdAsync(modelId);
            if (model is null)
                throw new KeyNotFoundException($"Device model with id {modelId} was not found.");

            return MapToResponse(model);
        }

        public async Task<DeviceModelResponseDto> CreateAsync(DeviceModelCreateDto dto)
        {
            var brand = await _brandRepository.GetByIdAsync(dto.BrandId);
            if (brand is null)
                throw new KeyNotFoundException($"Device brand with id {dto.BrandId} was not found.");

            var existing = await _modelRepository.GetByBrandAndNameAsync(dto.BrandId, dto.ModelName);
            if (existing is not null)
                throw new InvalidOperationException("This model name already exists for the selected brand.");

            var model = new DeviceModel
            {
                BrandId = dto.BrandId,
                ModelName = dto.ModelName
            };

            var newId = await _modelRepository.CreateAsync(model);
            var created = await _modelRepository.GetByIdAsync(newId);

            return MapToResponse(created!);
        }

        public async Task<DeviceModelResponseDto> UpdateAsync(int modelId, DeviceModelUpdateDto dto)
        {
            var model = await _modelRepository.GetByIdAsync(modelId);
            if (model is null)
                throw new KeyNotFoundException($"Device model with id {modelId} was not found.");

            var brand = await _brandRepository.GetByIdAsync(dto.BrandId);
            if (brand is null)
                throw new KeyNotFoundException($"Device brand with id {dto.BrandId} was not found.");

            var existing = await _modelRepository.GetByBrandAndNameAsync(dto.BrandId, dto.ModelName);
            if (existing is not null && existing.ModelId != modelId)
                throw new InvalidOperationException("This model name already exists for the selected brand.");

            model.BrandId = dto.BrandId;
            model.ModelName = dto.ModelName;
            await _modelRepository.UpdateAsync(model);

            var updated = await _modelRepository.GetByIdAsync(modelId);
            return MapToResponse(updated!);
        }

        public async Task<bool> SetActiveStatusAsync(int modelId, bool isActive)
        {
            var model = await _modelRepository.GetByIdAsync(modelId);
            if (model is null)
                throw new KeyNotFoundException($"Device model with id {modelId} was not found.");

            return await _modelRepository.SetActiveStatusAsync(modelId, isActive);
        }

        private static DeviceModelResponseDto MapToResponse(DeviceModel model)
        {
            return new DeviceModelResponseDto
            {
                ModelId = model.ModelId,
                BrandId = model.BrandId,
                BrandName = model.BrandName ?? string.Empty,
                ModelName = model.ModelName,
                IsActive = model.IsActive,
                CreatedAt = model.CreatedAt
            };
        }
    }
}
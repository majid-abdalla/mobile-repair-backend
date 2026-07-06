using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class DeviceBrandService : IDeviceBrandService
    {
        private readonly IDeviceBrandRepository _brandRepository;

        public DeviceBrandService(IDeviceBrandRepository brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<List<DeviceBrandResponseDto>> GetAllAsync(bool includeInactive)
        {
            var brands = await _brandRepository.GetAllAsync(includeInactive);
            return brands.ConvertAll(MapToResponse);
        }

        public async Task<DeviceBrandResponseDto> GetByIdAsync(int brandId)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            if (brand is null)
                throw new KeyNotFoundException($"Device brand with id {brandId} was not found.");

            return MapToResponse(brand);
        }

        public async Task<DeviceBrandResponseDto> CreateAsync(DeviceBrandCreateDto dto)
        {
            var existing = await _brandRepository.GetByNameAsync(dto.BrandName);
            if (existing is not null)
                throw new InvalidOperationException("A device brand with this name already exists.");

            var brand = new DeviceBrand
            {
                BrandName = dto.BrandName
            };

            var newId = await _brandRepository.CreateAsync(brand);
            var created = await _brandRepository.GetByIdAsync(newId);

            return MapToResponse(created!);
        }

        public async Task<DeviceBrandResponseDto> UpdateAsync(int brandId, DeviceBrandUpdateDto dto)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            if (brand is null)
                throw new KeyNotFoundException($"Device brand with id {brandId} was not found.");

            var existing = await _brandRepository.GetByNameAsync(dto.BrandName);
            if (existing is not null && existing.BrandId != brandId)
                throw new InvalidOperationException("Another device brand is already using this name.");

            brand.BrandName = dto.BrandName;
            await _brandRepository.UpdateAsync(brand);

            return MapToResponse(brand);
        }

        public async Task<bool> SetActiveStatusAsync(int brandId, bool isActive)
        {
            var brand = await _brandRepository.GetByIdAsync(brandId);
            if (brand is null)
                throw new KeyNotFoundException($"Device brand with id {brandId} was not found.");

            return await _brandRepository.SetActiveStatusAsync(brandId, isActive);
        }

        private static DeviceBrandResponseDto MapToResponse(DeviceBrand brand)
        {
            return new DeviceBrandResponseDto
            {
                BrandId = brand.BrandId,
                BrandName = brand.BrandName,
                IsActive = brand.IsActive,
                CreatedAt = brand.CreatedAt
            };
        }
    }
}
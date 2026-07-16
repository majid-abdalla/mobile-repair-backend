using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public async Task<PagedResultDto<CustomerResponseDto>> GetAllAsync(string? searchTerm, int pageNumber, int pageSize)
        {
            var (items, totalCount) = await _customerRepository.GetAllAsync(searchTerm, pageNumber, pageSize);
            return new PagedResultDto<CustomerResponseDto>
            {
                Items = items.ConvertAll(MapToResponse),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<CustomerResponseDto> GetByIdAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer is null)
                throw new KeyNotFoundException($"Customer with id {customerId} was not found.");
            return MapToResponse(customer);
        }

        public async Task<CustomerResponseDto> CreateAsync(CustomerCreateDto dto)
        {
            var existing = await _customerRepository.GetByPhoneAsync(dto.Phone);
            if (existing is not null)
                throw new InvalidOperationException("A customer with this phone number already exists.");

            var customer = new Customer
            {
                FullName = dto.FullName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };

            var newId = await _customerRepository.CreateAsync(customer);
            var created = await _customerRepository.GetByIdAsync(newId);
            return MapToResponse(created!);
        }

        public async Task<CustomerResponseDto> UpdateAsync(int customerId, CustomerUpdateDto dto)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer is null)
                throw new KeyNotFoundException($"Customer with id {customerId} was not found.");

            var existing = await _customerRepository.GetByPhoneAsync(dto.Phone);
            if (existing is not null && existing.CustomerId != customerId)
                throw new InvalidOperationException("Another customer is already using this phone number.");

            customer.FullName = dto.FullName;
            customer.Phone = dto.Phone;
            customer.Email = dto.Email;
            customer.Address = dto.Address;
            await _customerRepository.UpdateAsync(customer);
            return MapToResponse(customer);
        }

        public async Task<bool> SetActiveStatusAsync(int customerId, bool isActive)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer is null)
                throw new KeyNotFoundException($"Customer with id {customerId} was not found.");
            return await _customerRepository.SetActiveStatusAsync(customerId, isActive);
        }

        // ← CUSUB
        public async Task<bool> DeleteAsync(int customerId)
        {
            var customer = await _customerRepository.GetByIdAsync(customerId);
            if (customer is null)
                throw new KeyNotFoundException($"Customer with id {customerId} was not found.");

            var hasRepairs = await _customerRepository.HasRepairsAsync(customerId);
            if (hasRepairs)
                throw new InvalidOperationException(
                    "Cannot delete this customer — they have existing repairs.");

            return await _customerRepository.DeleteAsync(customerId);
        }

        private static CustomerResponseDto MapToResponse(Customer customer)
        {
            return new CustomerResponseDto
            {
                CustomerId = customer.CustomerId,
                FullName = customer.FullName,
                Phone = customer.Phone,
                Email = customer.Email,
                Address = customer.Address,
                IsActive = customer.IsActive,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Helpers;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        private static readonly string[] ValidRoles = { "Admin", "Receptionist", "Technician" };

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserResponseDto>> GetAllAsync(bool includeInactive)
        {
            var users = await _userRepository.GetAllAsync(includeInactive);
            return users.ConvertAll(MapToResponse);
        }

        public async Task<UserResponseDto> GetByIdAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new KeyNotFoundException($"User with id {userId} was not found.");

            return MapToResponse(user);
        }

        public async Task<UserResponseDto> CreateAsync(UserCreateDto dto)
        {
            if (Array.IndexOf(ValidRoles, dto.Role) == -1)
                throw new ArgumentException($"'{dto.Role}' is not a valid role.");

            var existing = await _userRepository.GetByEmailAsync(dto.Email);
            if (existing is not null)
                throw new InvalidOperationException("A user with this email already exists.");

            var (hash, salt) = PasswordHelper.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = dto.Role
            };

            var newId = await _userRepository.CreateAsync(user);
            var created = await _userRepository.GetByIdAsync(newId);

            return MapToResponse(created!);
        }

        public async Task<bool> SetActiveStatusAsync(int userId, bool isActive)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user is null)
                throw new KeyNotFoundException($"User with id {userId} was not found.");

            return await _userRepository.SetActiveStatusAsync(userId, isActive);
        }

        private static UserResponseDto MapToResponse(User user)
        {
            return new UserResponseDto
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
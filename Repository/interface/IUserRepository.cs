using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.Models;

namespace MobileRepairMangmentSystem.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync(bool includeInactive);
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByIdAsync(int userId);
        Task<User?> GetByResetTokenAsync(string token);
        Task<int> CreateAsync(User user);
        Task<bool> UpdatePasswordAsync(int userId, string passwordHash, string passwordSalt);
        Task<bool> SetPasswordResetTokenAsync(int userId, string token, DateTime expiry);
        Task<bool> SetActiveStatusAsync(int userId, bool isActive);
    }
}
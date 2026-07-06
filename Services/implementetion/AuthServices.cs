using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MobileRepairMangmentSystem.DTOs;
using MobileRepairMangmentSystem.Helpers;
using MobileRepairMangmentSystem.Repositories.Interfaces;
using MobileRepairMangmentSystem.Services.Interfaces;

namespace MobileRepairMangmentSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtHelper _jwtHelper;
        private readonly EmailHelper _emailHelper;
        private const int ResetTokenValidityMinutes = 30;

        public AuthService(IUserRepository userRepository, JwtHelper jwtHelper, EmailHelper emailHelper)
        {
            _userRepository = userRepository;
            _jwtHelper = jwtHelper;
            _emailHelper = emailHelper;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user is null || !user.IsActive)
                throw new UnauthorizedAccessException("Invalid email or password.");

            bool passwordValid = PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash, user.PasswordSalt);
            if (!passwordValid)
                throw new UnauthorizedAccessException("Invalid email or password.");

            var token = _jwtHelper.GenerateToken(user.UserId, user.Email, user.Role);

            return new LoginResponseDto
            {
                Token = token,
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            };
        }

        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user is null || !user.IsActive)
                throw new KeyNotFoundException("No active account found for that email.");

            var token = Guid.NewGuid().ToString("N");
            var expiry = DateTime.UtcNow.AddMinutes(ResetTokenValidityMinutes);

            await _userRepository.SetPasswordResetTokenAsync(user.UserId, token, expiry);

            _emailHelper.SendPasswordResetEmail(user.Email, token);

            return true;
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmPassword)
                throw new ArgumentException("New password and confirmation do not match.");

            var user = await _userRepository.GetByResetTokenAsync(dto.Token);

            if (user is null || user.PasswordResetTokenExpiry is null || user.PasswordResetTokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Reset token is invalid or has expired.");

            var (hash, salt) = PasswordHelper.HashPassword(dto.NewPassword);

            return await _userRepository.UpdatePasswordAsync(user.UserId, hash, salt);
        }
    }
}
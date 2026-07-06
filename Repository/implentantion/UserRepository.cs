using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using MobileRepairMangmentSystem.Data;
using MobileRepairMangmentSystem.Models;
using MobileRepairMangmentSystem.Repositories.Interfaces;

namespace MobileRepairMangmentSystem.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(AppDbContext db, ILogger<UserRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<User>> GetAllAsync(bool includeInactive)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, PasswordSalt, Role,
                       PasswordResetToken, PasswordResetTokenExpiry, IsActive, CreatedAt
                FROM Users
                WHERE @IncludeInactive = 1 OR IsActive = 1
                ORDER BY FullName;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IncludeInactive", includeInactive);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<User>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapUser(reader));
                }

                return items;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetAllAsync));
                throw;
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, PasswordSalt, Role,
                       PasswordResetToken, PasswordResetTokenExpiry, IsActive, CreatedAt
                FROM Users
                WHERE Email = @Email;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Email", email);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapUser(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByEmailAsync));
                throw;
            }
        }

        public async Task<User?> GetByIdAsync(int userId)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, PasswordSalt, Role,
                       PasswordResetToken, PasswordResetTokenExpiry, IsActive, CreatedAt
                FROM Users
                WHERE UserId = @UserId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapUser(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<User?> GetByResetTokenAsync(string token)
        {
            const string sql = @"
                SELECT UserId, FullName, Email, PasswordHash, PasswordSalt, Role,
                       PasswordResetToken, PasswordResetTokenExpiry, IsActive, CreatedAt
                FROM Users
                WHERE PasswordResetToken = @Token;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Token", token);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapUser(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByResetTokenAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(User user)
        {
            const string sql = @"
                INSERT INTO Users (FullName, Email, PasswordHash, PasswordSalt, Role)
                VALUES (@FullName, @Email, @PasswordHash, @PasswordSalt, @Role);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@FullName", user.FullName);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);
                command.Parameters.AddWithValue("@Role", user.Role);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(CreateAsync));
                throw;
            }
        }

        public async Task<bool> UpdatePasswordAsync(int userId, string passwordHash, string passwordSalt)
        {
            const string sql = @"
                UPDATE Users
                SET PasswordHash = @PasswordHash,
                    PasswordSalt = @PasswordSalt,
                    PasswordResetToken = NULL,
                    PasswordResetTokenExpiry = NULL
                WHERE UserId = @UserId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@PasswordHash", passwordHash);
                command.Parameters.AddWithValue("@PasswordSalt", passwordSalt);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(UpdatePasswordAsync));
                throw;
            }
        }

        public async Task<bool> SetPasswordResetTokenAsync(int userId, string token, DateTime expiry)
        {
            const string sql = @"
                UPDATE Users
                SET PasswordResetToken = @Token,
                    PasswordResetTokenExpiry = @Expiry
                WHERE UserId = @UserId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Token", token);
                command.Parameters.AddWithValue("@Expiry", expiry);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(SetPasswordResetTokenAsync));
                throw;
            }
        }

        public async Task<bool> SetActiveStatusAsync(int userId, bool isActive)
        {
            const string sql = @"
                UPDATE Users
                SET IsActive = @IsActive
                WHERE UserId = @UserId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@UserId", userId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(SetActiveStatusAsync));
                throw;
            }
        }

        private static User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserId = Convert.ToInt32(reader["UserId"]),
                FullName = Convert.ToString(reader["FullName"])!,
                Email = Convert.ToString(reader["Email"])!,
                PasswordHash = Convert.ToString(reader["PasswordHash"])!,
                PasswordSalt = Convert.ToString(reader["PasswordSalt"])!,
                Role = Convert.ToString(reader["Role"])!,
                PasswordResetToken = reader["PasswordResetToken"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["PasswordResetToken"]),
                PasswordResetTokenExpiry = reader["PasswordResetTokenExpiry"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["PasswordResetTokenExpiry"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}
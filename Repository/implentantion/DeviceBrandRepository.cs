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
    public class DeviceBrandRepository : IDeviceBrandRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<DeviceBrandRepository> _logger;

        public DeviceBrandRepository(AppDbContext db, ILogger<DeviceBrandRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<DeviceBrand>> GetAllAsync(bool includeInactive)
        {
            const string sql = @"
                SELECT BrandId, BrandName, IsActive, CreatedAt
                FROM DeviceBrands
                WHERE @IncludeInactive = 1 OR IsActive = 1
                ORDER BY BrandName;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IncludeInactive", includeInactive);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<DeviceBrand>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapBrand(reader));
                }

                return items;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetAllAsync));
                throw;
            }
        }

        public async Task<DeviceBrand?> GetByIdAsync(int brandId)
        {
            const string sql = @"
                SELECT BrandId, BrandName, IsActive, CreatedAt
                FROM DeviceBrands
                WHERE BrandId = @BrandId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandId", brandId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapBrand(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<DeviceBrand?> GetByNameAsync(string brandName)
        {
            const string sql = @"
                SELECT BrandId, BrandName, IsActive, CreatedAt
                FROM DeviceBrands
                WHERE BrandName = @BrandName;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandName", brandName);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapBrand(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByNameAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(DeviceBrand brand)
        {
            const string sql = @"
                INSERT INTO DeviceBrands (BrandName)
                VALUES (@BrandName);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandName", brand.BrandName);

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

        public async Task<bool> UpdateAsync(DeviceBrand brand)
        {
            const string sql = @"
                UPDATE DeviceBrands
                SET BrandName = @BrandName
                WHERE BrandId = @BrandId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandName", brand.BrandName);
                command.Parameters.AddWithValue("@BrandId", brand.BrandId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(UpdateAsync));
                throw;
            }
        }

        public async Task<bool> SetActiveStatusAsync(int brandId, bool isActive)
        {
            const string sql = @"
                UPDATE DeviceBrands
                SET IsActive = @IsActive
                WHERE BrandId = @BrandId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@BrandId", brandId);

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

        private static DeviceBrand MapBrand(SqlDataReader reader)
        {
            return new DeviceBrand
            {
                BrandId = Convert.ToInt32(reader["BrandId"]),
                BrandName = Convert.ToString(reader["BrandName"])!,
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}
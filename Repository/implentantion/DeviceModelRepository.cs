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
    public class DeviceModelRepository : IDeviceModelRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<DeviceModelRepository> _logger;

        public DeviceModelRepository(AppDbContext db, ILogger<DeviceModelRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<DeviceModel>> GetAllAsync(int? brandId, bool includeInactive)
        {
            const string sql = @"
                SELECT m.ModelId, m.BrandId, m.ModelName, m.IsActive, m.CreatedAt, b.BrandName
                FROM DeviceModels m
                JOIN DeviceBrands b ON b.BrandId = m.BrandId
                WHERE (@BrandId IS NULL OR m.BrandId = @BrandId)
                  AND (@IncludeInactive = 1 OR m.IsActive = 1)
                ORDER BY b.BrandName, m.ModelName;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandId", (object?)brandId ?? DBNull.Value);
                command.Parameters.AddWithValue("@IncludeInactive", includeInactive);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<DeviceModel>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapModel(reader));
                }

                return items;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetAllAsync));
                throw;
            }
        }

        public async Task<DeviceModel?> GetByIdAsync(int modelId)
        {
            const string sql = @"
                SELECT m.ModelId, m.BrandId, m.ModelName, m.IsActive, m.CreatedAt, b.BrandName
                FROM DeviceModels m
                JOIN DeviceBrands b ON b.BrandId = m.BrandId
                WHERE m.ModelId = @ModelId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@ModelId", modelId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapModel(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<DeviceModel?> GetByBrandAndNameAsync(int brandId, string modelName)
        {
            const string sql = @"
                SELECT m.ModelId, m.BrandId, m.ModelName, m.IsActive, m.CreatedAt, b.BrandName
                FROM DeviceModels m
                JOIN DeviceBrands b ON b.BrandId = m.BrandId
                WHERE m.BrandId = @BrandId AND m.ModelName = @ModelName;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandId", brandId);
                command.Parameters.AddWithValue("@ModelName", modelName);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapModel(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByBrandAndNameAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(DeviceModel model)
        {
            const string sql = @"
                INSERT INTO DeviceModels (BrandId, ModelName)
                VALUES (@BrandId, @ModelName);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandId", model.BrandId);
                command.Parameters.AddWithValue("@ModelName", model.ModelName);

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

        public async Task<bool> UpdateAsync(DeviceModel model)
        {
            const string sql = @"
                UPDATE DeviceModels
                SET BrandId = @BrandId,
                    ModelName = @ModelName
                WHERE ModelId = @ModelId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@BrandId", model.BrandId);
                command.Parameters.AddWithValue("@ModelName", model.ModelName);
                command.Parameters.AddWithValue("@ModelId", model.ModelId);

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

        public async Task<bool> SetActiveStatusAsync(int modelId, bool isActive)
        {
            const string sql = @"
                UPDATE DeviceModels
                SET IsActive = @IsActive
                WHERE ModelId = @ModelId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@ModelId", modelId);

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

        private static DeviceModel MapModel(SqlDataReader reader)
        {
            return new DeviceModel
            {
                ModelId = Convert.ToInt32(reader["ModelId"]),
                BrandId = Convert.ToInt32(reader["BrandId"]),
                ModelName = Convert.ToString(reader["ModelName"])!,
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                BrandName = Convert.ToString(reader["BrandName"])!
            };
        }
    }
}
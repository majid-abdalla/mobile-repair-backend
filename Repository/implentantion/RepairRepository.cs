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
    public class RepairRepository : IRepairRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<RepairRepository> _logger;

        public RepairRepository(AppDbContext db, ILogger<RepairRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<(List<Repair> Items, int TotalCount)> GetAllAsync(
            string? status, int? customerId, int? technicianId, int pageNumber, int pageSize)
        {
            const string sql = @"
                SELECT r.RepairId, r.CustomerId, r.ModelId, r.IssueDescription, r.Status,
                       r.TechnicianId, r.RegisteredBy, r.EstimatedCost, r.ActualCost,
                       r.ReceivedDate, r.CompletedDate,
                       c.FullName AS CustomerName, m.ModelName AS ModelName, t.FullName AS TechnicianName
                FROM Repairs r
                JOIN Customers c ON c.CustomerId = r.CustomerId
                JOIN DeviceModels m ON m.ModelId = r.ModelId
                LEFT JOIN Users t ON t.UserId = r.TechnicianId
                WHERE (@Status IS NULL OR r.Status = @Status)
                  AND (@CustomerId IS NULL OR r.CustomerId = @CustomerId)
                  AND (@TechnicianId IS NULL OR r.TechnicianId = @TechnicianId)
                ORDER BY r.ReceivedDate DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(*)
                FROM Repairs r
                WHERE (@Status IS NULL OR r.Status = @Status)
                  AND (@CustomerId IS NULL OR r.CustomerId = @CustomerId)
                  AND (@TechnicianId IS NULL OR r.TechnicianId = @TechnicianId);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Status", (object?)status ?? DBNull.Value);
                command.Parameters.AddWithValue("@CustomerId", (object?)customerId ?? DBNull.Value);
                command.Parameters.AddWithValue("@TechnicianId", (object?)technicianId ?? DBNull.Value);
                command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<Repair>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapRepair(reader));
                }

                await reader.NextResultAsync();
                int totalCount = 0;
                if (await reader.ReadAsync())
                {
                    totalCount = Convert.ToInt32(reader[0]);
                }

                return (items, totalCount);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetAllAsync));
                throw;
            }
        }

        public async Task<Repair?> GetByIdAsync(int repairId)
        {
            const string sql = @"
                SELECT r.RepairId, r.CustomerId, r.ModelId, r.IssueDescription, r.Status,
                       r.TechnicianId, r.RegisteredBy, r.EstimatedCost, r.ActualCost,
                       r.ReceivedDate, r.CompletedDate,
                       c.FullName AS CustomerName, m.ModelName AS ModelName, t.FullName AS TechnicianName
                FROM Repairs r
                JOIN Customers c ON c.CustomerId = r.CustomerId
                JOIN DeviceModels m ON m.ModelId = r.ModelId
                LEFT JOIN Users t ON t.UserId = r.TechnicianId
                WHERE r.RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapRepair(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(Repair repair)
        {
            const string sql = @"
                INSERT INTO Repairs (CustomerId, ModelId, IssueDescription, RegisteredBy, EstimatedCost)
                VALUES (@CustomerId, @ModelId, @IssueDescription, @RegisteredBy, @EstimatedCost);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CustomerId", repair.CustomerId);
                command.Parameters.AddWithValue("@ModelId", repair.ModelId);
                command.Parameters.AddWithValue("@IssueDescription", repair.IssueDescription);
                command.Parameters.AddWithValue("@RegisteredBy", repair.RegisteredBy);
                command.Parameters.AddWithValue("@EstimatedCost", (object?)repair.EstimatedCost ?? DBNull.Value);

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

        public async Task<bool> UpdateIssueDescriptionAsync(int repairId, string issueDescription)
        {
            const string sql = @"
                UPDATE Repairs
                SET IssueDescription = @IssueDescription
                WHERE RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IssueDescription", issueDescription);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(UpdateIssueDescriptionAsync));
                throw;
            }
        }

        public async Task<bool> AssignTechnicianAsync(int repairId, int technicianId)
        {
            const string sql = @"
                UPDATE Repairs
                SET TechnicianId = @TechnicianId
                WHERE RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@TechnicianId", technicianId);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(AssignTechnicianAsync));
                throw;
            }
        }

        public async Task<bool> UpdateStatusAsync(int repairId, string status, DateTime? completedDate)
        {
            const string sql = @"
                UPDATE Repairs
                SET Status = @Status,
                    CompletedDate = @CompletedDate
                WHERE RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Status", status);
                command.Parameters.AddWithValue("@CompletedDate", (object?)completedDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(UpdateStatusAsync));
                throw;
            }
        }

        public async Task<bool> UpdateCostsAsync(int repairId, decimal? estimatedCost, decimal? actualCost)
        {
            const string sql = @"
                UPDATE Repairs
                SET EstimatedCost = @EstimatedCost,
                    ActualCost = @ActualCost
                WHERE RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@EstimatedCost", (object?)estimatedCost ?? DBNull.Value);
                command.Parameters.AddWithValue("@ActualCost", (object?)actualCost ?? DBNull.Value);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(UpdateCostsAsync));
                throw;
            }
        }

        private static Repair MapRepair(SqlDataReader reader)
        {
            return new Repair
            {
                RepairId = Convert.ToInt32(reader["RepairId"]),
                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                ModelId = Convert.ToInt32(reader["ModelId"]),
                IssueDescription = Convert.ToString(reader["IssueDescription"])!,
                Status = Convert.ToString(reader["Status"])!,
                TechnicianId = reader["TechnicianId"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(reader["TechnicianId"]),
                RegisteredBy = Convert.ToInt32(reader["RegisteredBy"]),
                EstimatedCost = reader["EstimatedCost"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["EstimatedCost"]),
                ActualCost = reader["ActualCost"] == DBNull.Value
                    ? null
                    : Convert.ToDecimal(reader["ActualCost"]),
                ReceivedDate = Convert.ToDateTime(reader["ReceivedDate"]),
                CompletedDate = reader["CompletedDate"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["CompletedDate"]),
                CustomerName = Convert.ToString(reader["CustomerName"])!,
                ModelName = Convert.ToString(reader["ModelName"])!,
                TechnicianName = reader["TechnicianName"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["TechnicianName"])
            };
        }
    }
}
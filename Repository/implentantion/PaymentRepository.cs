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
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<PaymentRepository> _logger;

        public PaymentRepository(AppDbContext db, ILogger<PaymentRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<(List<Payment> Items, int TotalCount)> GetAllAsync(
            DateTime? fromDate, DateTime? toDate, string? paymentMethod, int pageNumber, int pageSize)
        {
            const string sql = @"
                SELECT p.PaymentId, p.RepairId, p.Amount, p.PaymentMethod, p.PaymentDate, p.ReceivedBy,
                       u.FullName AS ReceivedByName
                FROM Payments p
                JOIN Users u ON u.UserId = p.ReceivedBy
                WHERE (@FromDate IS NULL OR p.PaymentDate >= @FromDate)
                  AND (@ToDate IS NULL OR p.PaymentDate <= @ToDate)
                  AND (@PaymentMethod IS NULL OR p.PaymentMethod = @PaymentMethod)
                ORDER BY p.PaymentDate DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(*)
                FROM Payments p
                WHERE (@FromDate IS NULL OR p.PaymentDate >= @FromDate)
                  AND (@ToDate IS NULL OR p.PaymentDate <= @ToDate)
                  AND (@PaymentMethod IS NULL OR p.PaymentMethod = @PaymentMethod);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@FromDate", (object?)fromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object?)toDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@PaymentMethod", (object?)paymentMethod ?? DBNull.Value);
                command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<Payment>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapPayment(reader));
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

        public async Task<List<Payment>> GetByRepairIdAsync(int repairId)
        {
            const string sql = @"
                SELECT p.PaymentId, p.RepairId, p.Amount, p.PaymentMethod, p.PaymentDate, p.ReceivedBy,
                       u.FullName AS ReceivedByName
                FROM Payments p
                JOIN Users u ON u.UserId = p.ReceivedBy
                WHERE p.RepairId = @RepairId
                ORDER BY p.PaymentDate;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<Payment>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapPayment(reader));
                }

                return items;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByRepairIdAsync));
                throw;
            }
        }

        public async Task<Payment?> GetByIdAsync(int paymentId)
        {
            const string sql = @"
                SELECT p.PaymentId, p.RepairId, p.Amount, p.PaymentMethod, p.PaymentDate, p.ReceivedBy,
                       u.FullName AS ReceivedByName
                FROM Payments p
                JOIN Users u ON u.UserId = p.ReceivedBy
                WHERE p.PaymentId = @PaymentId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@PaymentId", paymentId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapPayment(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(Payment payment)
        {
            const string sql = @"
                INSERT INTO Payments (RepairId, Amount, PaymentMethod, ReceivedBy)
                VALUES (@RepairId, @Amount, @PaymentMethod, @ReceivedBy);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@RepairId", payment.RepairId);
                command.Parameters.AddWithValue("@Amount", payment.Amount);
                command.Parameters.AddWithValue("@PaymentMethod", payment.PaymentMethod);
                command.Parameters.AddWithValue("@ReceivedBy", payment.ReceivedBy);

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

        public async Task<decimal> GetTotalPaidByRepairIdAsync(int repairId)
        {
            const string sql = @"
                SELECT ISNULL(SUM(Amount), 0)
                FROM Payments
                WHERE RepairId = @RepairId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@RepairId", repairId);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                return Convert.ToDecimal(result);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetTotalPaidByRepairIdAsync));
                throw;
            }
        }

        private static Payment MapPayment(SqlDataReader reader)
        {
            return new Payment
            {
                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                RepairId = Convert.ToInt32(reader["RepairId"]),
                Amount = Convert.ToDecimal(reader["Amount"]),
                PaymentMethod = Convert.ToString(reader["PaymentMethod"])!,
                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                ReceivedBy = Convert.ToInt32(reader["ReceivedBy"]),
                ReceivedByName = Convert.ToString(reader["ReceivedByName"])
            };
        }
    }
}
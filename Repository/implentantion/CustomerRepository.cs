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
    public class CustomerRepository : ICustomerRepository
    {
        private readonly AppDbContext _db;
        private readonly ILogger<CustomerRepository> _logger;

        public CustomerRepository(AppDbContext db, ILogger<CustomerRepository> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<(List<Customer> Items, int TotalCount)> GetAllAsync(string? searchTerm, int pageNumber, int pageSize)
        {
            const string sql = @"
                SELECT CustomerId, FullName, Phone, Email, Address, IsActive, CreatedAt
                FROM Customers
                WHERE (@Search IS NULL OR FullName LIKE '%' + @Search + '%' OR Phone LIKE '%' + @Search + '%')
                ORDER BY CustomerId
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(*)
                FROM Customers
                WHERE (@Search IS NULL OR FullName LIKE '%' + @Search + '%' OR Phone LIKE '%' + @Search + '%');";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Search", (object?)searchTerm ?? DBNull.Value);
                command.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);
                command.Parameters.AddWithValue("@PageSize", pageSize);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                var items = new List<Customer>();
                while (await reader.ReadAsync())
                {
                    items.Add(MapCustomer(reader));
                }

                await reader.NextResultAsync();
                int totalCount = 0;
                if (await reader.ReadAsync())
                {
                    totalCount = reader.GetInt32(0);
                }

                return (items, totalCount);
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetAllAsync));
                throw;
            }
        }

        public async Task<Customer?> GetByIdAsync(int customerId)
        {
            const string sql = @"
                SELECT CustomerId, FullName, Phone, Email, Address, IsActive, CreatedAt
                FROM Customers
                WHERE CustomerId = @CustomerId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CustomerId", customerId);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapCustomer(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByIdAsync));
                throw;
            }
        }

        public async Task<Customer?> GetByPhoneAsync(string phone)
        {
            const string sql = @"
                SELECT CustomerId, FullName, Phone, Email, Address, IsActive, CreatedAt
                FROM Customers
                WHERE Phone = @Phone;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Phone", phone);

                await connection.OpenAsync();
                using var reader = await command.ExecuteReaderAsync();

                return await reader.ReadAsync() ? MapCustomer(reader) : null;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(GetByPhoneAsync));
                throw;
            }
        }

        public async Task<int> CreateAsync(Customer customer)
        {
            const string sql = @"
                INSERT INTO Customers (FullName, Phone, Email, Address)
                VALUES (@FullName, @Phone, @Email, @Address);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@FullName", customer.FullName);
                command.Parameters.AddWithValue("@Phone", customer.Phone);
                command.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object?)customer.Address ?? DBNull.Value);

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

        public async Task<bool> UpdateAsync(Customer customer)
        {
            const string sql = @"
                UPDATE Customers
                SET FullName = @FullName,
                    Phone = @Phone,
                    Email = @Email,
                    Address = @Address
                WHERE CustomerId = @CustomerId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@FullName", customer.FullName);
                command.Parameters.AddWithValue("@Phone", customer.Phone);
                command.Parameters.AddWithValue("@Email", (object?)customer.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@Address", (object?)customer.Address ?? DBNull.Value);
                command.Parameters.AddWithValue("@CustomerId", customer.CustomerId);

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

        public async Task<bool> SetActiveStatusAsync(int customerId, bool isActive)
        {
            const string sql = @"
                UPDATE Customers
                SET IsActive = @IsActive
                WHERE CustomerId = @CustomerId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@CustomerId", customerId);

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

        // ← CUSUB: Hubi customer repairs leeyahay
        public async Task<bool> HasRepairsAsync(int customerId)
        {
            const string sql = @"
                SELECT COUNT(*)
                FROM Repairs
                WHERE CustomerId = @CustomerId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CustomerId", customerId);

                await connection.OpenAsync();
                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result) > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(HasRepairsAsync));
                throw;
            }
        }

        // ← CUSUB: Delete dhab ah
        public async Task<bool> DeleteAsync(int customerId)
        {
            const string sql = @"
                DELETE FROM Customers
                WHERE CustomerId = @CustomerId;";

            try
            {
                using var connection = _db.CreateConnection();
                using var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@CustomerId", customerId);

                await connection.OpenAsync();
                var rows = await command.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Database error in {Method}", nameof(DeleteAsync));
                throw;
            }
        }

        private static Customer MapCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                FullName = Convert.ToString(reader["FullName"])!,
                Phone = Convert.ToString(reader["Phone"])!,
                Email = reader["Email"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["Email"]),
                Address = reader["Address"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["Address"]),
                IsActive = Convert.ToBoolean(reader["IsActive"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            };
        }
    }
}
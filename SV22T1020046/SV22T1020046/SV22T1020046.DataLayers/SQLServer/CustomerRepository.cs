using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.Common;
using SV22T1020046.Models.Partner;
using SV22T1020046.Models.Security;

namespace SV22T1020046.DataLayers.SQLServer
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly string _connectionString;

        public CustomerRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<int> AddAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                INSERT INTO Customers(CustomerName, ContactName, Address, Phone, Email, Password, IsLocked)
                VALUES (@CustomerName, @ContactName, @Address, @Phone, @Email, @Password, @IsLocked);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        public async Task<bool> UpdateAsync(Customer data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                UPDATE Customers
                SET CustomerName = @CustomerName,
                    ContactName  = @ContactName,
                    Province     = @Province,
                    Address      = @Address,
                    Phone        = @Phone,
                    IsLocked     = @IsLocked
                WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "DELETE FROM Customers WHERE CustomerID = @CustomerID";

            int rows = await connection.ExecuteAsync(sql, new { CustomerID = id });
            return rows > 0;
        }

        public async Task<Customer?> GetAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT CustomerID, CustomerName, ContactName, Province,
                       Address, Phone, Email, IsLocked
                FROM   Customers
                WHERE  CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { CustomerID = id });
        }

        public async Task<PagedResult<Customer>> ListAsync(PaginationSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Customer>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string searchValue = $"%{input.SearchValue}%";

            string countSql = @"
                SELECT COUNT(*)
                FROM   Customers
                WHERE  CustomerName LIKE @SearchValue
                    OR ContactName  LIKE @SearchValue
                    OR Phone        LIKE @SearchValue
                    OR Email        LIKE @SearchValue";

            result.RowCount = await connection.ExecuteScalarAsync<int>(countSql,
                new { SearchValue = searchValue });

            if (result.RowCount == 0)
                return result;

            string dataSql = @"
                SELECT CustomerID, CustomerName, ContactName, Province,
                       Address, Phone, Email, IsLocked
                FROM   Customers
                WHERE  CustomerName LIKE @SearchValue
                    OR ContactName  LIKE @SearchValue
                    OR Phone        LIKE @SearchValue
                    OR Email        LIKE @SearchValue
                ORDER  BY CustomerName
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Customer>(dataSql, new
            {
                SearchValue = searchValue,
                Offset = input.Offset,
                PageSize = input.PageSize
            });

            result.DataItems = data.ToList();
            return result;
        }

        public async Task<bool> IsUsedAsync(int id)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "SELECT COUNT(*) FROM Orders WHERE CustomerID = @CustomerID";

            int count = await connection.ExecuteScalarAsync<int>(sql, new { CustomerID = id });
            return count > 0;
        }

        public async Task<bool> ValidateEmailAsync(string email, int id = 0)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql;

            if (id == 0)
            {
                sql = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                int count = await connection.ExecuteScalarAsync<int>(sql, new { Email = email });
                return count == 0;
            }
            else
            {
                sql = @"SELECT COUNT(*) FROM Customers
                        WHERE Email = @Email AND CustomerID <> @CustomerID";
                int count = await connection.ExecuteScalarAsync<int>(sql,
                    new { Email = email, CustomerID = id });
                return count == 0;
            }
        }

        public async Task<CustomerLoginResult?> AuthenticateAsync(
            string email, string hashedPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT CustomerID, CustomerName
                FROM   Customers
                WHERE  Email     = @Email
                  AND  Password  = @Password
                  AND  IsLocked  = 0";

            return await connection.QueryFirstOrDefaultAsync<CustomerLoginResult>(sql,
                new { Email = email, Password = hashedPassword });
        }

        public async Task<bool> ChangePasswordAsync(
            int customerID, string oldHashedPassword, string newHashedPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                UPDATE Customers
                SET    Password  = @NewPassword
                WHERE  CustomerID = @CustomerID
                  AND  Password   = @OldPassword";

            int rows = await connection.ExecuteAsync(sql, new
            {
                CustomerID = customerID,
                OldPassword = oldHashedPassword,
                NewPassword = newHashedPassword
            });
            return rows > 0;
        }

        public async Task<CustomerProfileResult?> GetProfileAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT CustomerID, CustomerName, ContactName,
                       Phone, Email, Province, Address
                FROM   Customers
                WHERE  CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<CustomerProfileResult>(sql,
                new { CustomerID = customerID });
        }

        public async Task<CustomerDeliveryInfo?> GetDeliveryInfoAsync(int customerID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"
                SELECT Province, Address
                FROM   Customers
                WHERE  CustomerID = @CustomerID";

            return await connection.QueryFirstOrDefaultAsync<CustomerDeliveryInfo>(sql,
                new { CustomerID = customerID });
        }
    }
}
using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.Security;

namespace SV22T1020046.DataLayers.SQLServer
{
    public class EmployeeAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public EmployeeAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"SELECT 
                                EmployeeID AS UserId,
                                Email AS UserName,
                                FullName AS DisplayName,
                                Email,
                                ISNULL(Photo,'') AS Photo,
                                ISNULL(RoleNames,'') AS RoleNames
                           FROM Employees
                           WHERE Email = @userName 
                             AND Password = @password
                             AND IsWorking = 1";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(sql, new { userName, password });
        }

        /// <summary>
        /// Tự đổi mật khẩu (Cần kiểm tra mật khẩu cũ để đảm bảo chính chủ)
        /// </summary>
        public async Task<bool> ChangePasswordAsync(string userName, string oldPassword, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE Employees
                           SET Password = @newPassword
                           WHERE Email = @userName AND Password = @oldPassword";

            var rowsAffected = await connection.ExecuteAsync(sql, new { userName, oldPassword, newPassword });
            return rowsAffected > 0;
        }

        /// <summary>
        /// Admin đặt lại mật khẩu (Không cần mật khẩu cũ)
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string userName, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);
            string sql = @"UPDATE Employees
                           SET Password = @newPassword
                           WHERE Email = @userName";

            var rowsAffected = await connection.ExecuteAsync(sql, new { userName, newPassword });
            return rowsAffected > 0;
        }
    }
}
using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.Security;

namespace SV22T1020046.DataLayers.SQLServer
{
    /// <summary>
    /// Xử lý đăng nhập tài khoản khách hàng
    /// </summary>
    public class CustomerAccountRepository : IUserAccountRepository
    {
        private readonly string _connectionString;

        public CustomerAccountRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Kiểm tra đăng nhập tài khoản khách hàng
        /// </summary>
        public async Task<UserAccount?> AuthenticateAsync(string userName, string password)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT 
                                CustomerID AS UserId,
                                UserName,
                                CustomerName AS DisplayName,
                                Email,
                                Photo,
                                'customer' AS RoleNames
                           FROM Customers
                           WHERE UserName = @UserName
                           AND Password = @Password";

            return await connection.QueryFirstOrDefaultAsync<UserAccount>(
                sql,
                new { UserName = userName, Password = password });
        }

        /// <summary>
        /// Cá nhân khách hàng tự đổi mật khẩu (Yêu cầu mật khẩu cũ)
        /// </summary>
        public async Task<bool> ChangePasswordAsync(string userName, string oldPassword, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Customers
                           SET Password = @NewPassword
                           WHERE UserName = @UserName AND Password = @OldPassword";

            int rows = await connection.ExecuteAsync(sql,
                new
                {
                    UserName = userName,
                    OldPassword = oldPassword,
                    NewPassword = newPassword
                });

            return rows > 0;
        }

        /// <summary>
        /// Admin đặt lại mật khẩu cho khách hàng (Không cần mật khẩu cũ)
        /// </summary>
        public async Task<bool> ResetPasswordAsync(string userName, string newPassword)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Customers
                           SET Password = @NewPassword
                           WHERE UserName = @UserName";

            int rows = await connection.ExecuteAsync(sql,
                new
                {
                    UserName = userName,
                    NewPassword = newPassword
                });

            return rows > 0;
        }
    }
}
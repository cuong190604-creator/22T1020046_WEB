using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.DataLayers.SQLServer;
using SV22T1020046.Models.Security;

namespace SV22T1020046.BusinessLayers
{
    public enum AccountTypes
    {
        Employee,
        Customer
    }

    public static class UserAccountService
    {
        private static readonly IUserAccountRepository employeeAccountDB;
        private static readonly IUserAccountRepository customerAccountDB;

        static UserAccountService()
        {
            employeeAccountDB = new EmployeeAccountRepository(Configuration.ConnectionString);
            customerAccountDB = new CustomerAccountRepository(Configuration.ConnectionString);
        }

        public static async Task<UserAccount?> AuthorizeAsync(AccountTypes accountType, string userName, string password)
        {
            var repo = (accountType == AccountTypes.Employee) ? employeeAccountDB : customerAccountDB;
            return await repo.AuthenticateAsync(userName, password);
        }

        /// <summary>
        /// Chức năng cho cá nhân tự thay đổi mật khẩu (Cần pass cũ để xác thực)
        /// </summary>
        public static async Task<bool> ChangePasswordAsync(AccountTypes accountType, string userName, string oldPassword, string newPassword)
        {
            var repo = (accountType == AccountTypes.Employee) ? employeeAccountDB : customerAccountDB;
            return await repo.ChangePasswordAsync(userName, oldPassword, newPassword);
        }

        /// <summary>
        /// Chức năng cho Admin đặt lại mật khẩu cho nhân viên/khách hàng (Không cần pass cũ)
        /// </summary>
        public static async Task<bool> ResetPasswordAsync(AccountTypes accountType, string userName, string newPassword)
        {
            var repo = (accountType == AccountTypes.Employee) ? employeeAccountDB : customerAccountDB;
            return await repo.ResetPasswordAsync(userName, newPassword);
        }
    }
}
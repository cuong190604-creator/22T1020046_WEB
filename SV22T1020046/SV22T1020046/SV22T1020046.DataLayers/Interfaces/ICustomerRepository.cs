using SV22T1020046.Models.Common;
using SV22T1020046.Models.Partner;
using SV22T1020046.Models.Security;

namespace SV22T1020046.DataLayers.Interfaces
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        /// <summary>Kiểm tra email đã tồn tại chưa</summary>
        Task<bool> ValidateEmailAsync(string email, int customerID = 0);

        /// <summary>
        /// Xác thực đăng nhập — chỉ trả về 3 trường, KHÔNG trả Password
        /// </summary>
        Task<CustomerLoginResult?> AuthenticateAsync(string email, string hashedPassword);

        /// <summary>Đổi mật khẩu — kiểm tra mật khẩu cũ trước khi cập nhật</summary>
        Task<bool> ChangePasswordAsync(int customerID, string oldHashedPassword, string newHashedPassword);

        /// <summary>Lấy thông tin profile — KHÔNG chứa Password</summary>
        Task<CustomerProfileResult?> GetProfileAsync(int customerID);

        /// <summary>Lấy thông tin giao hàng — chỉ Province + Address</summary>
        Task<CustomerDeliveryInfo?> GetDeliveryInfoAsync(int customerID);
    }
}
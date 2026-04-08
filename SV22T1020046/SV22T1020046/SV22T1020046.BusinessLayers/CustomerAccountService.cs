using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.DataLayers.SQLServer;
using SV22T1020046.Models.Partner;
using SV22T1020046.Models.Security;

namespace SV22T1020046.BusinessLayers
{
    /// <summary>
    /// Service xử lý nghiệp vụ tài khoản khách hàng dành cho Shop.
    /// Tách biệt khỏi PartnerDataService để tuân thủ Single Responsibility.
    /// Mọi mật khẩu đều được hash trước khi lưu/so sánh — không lưu plain-text.
    /// </summary>
    public static class CustomerAccountService
    {
        private static readonly ICustomerRepository _customerRepo;

        static CustomerAccountService()
        {
            _customerRepo = new CustomerRepository(Configuration.ConnectionString);
        }

        // ============================================================
        // ĐĂNG KÝ
        // ============================================================

        /// <summary>
        /// Đăng ký tài khoản khách hàng mới.
        /// Password phải được hash MD5/SHA256 bởi caller trước khi truyền vào.
        /// </summary>
        public static async Task<int> RegisterAsync(
            string customerName,
            string contactName,
            string phone,
            string email,
            string hashedPassword,
            string province = "",
            string address = "")
        {
            // Không cho đăng ký email đã tồn tại
            bool emailValid = await _customerRepo.ValidateEmailAsync(email, 0);
            if (!emailValid)
                throw new InvalidOperationException("Email này đã được sử dụng.");

            var newCustomer = new Customer
            {
                CustomerName = customerName?.Trim() ?? "",
                ContactName = contactName?.Trim() ?? "",
                Phone = phone?.Trim() ?? "",
                Email = email?.Trim().ToLower() ?? "",
                Password = hashedPassword,
                Province = province?.Trim() ?? "",
                Address = address?.Trim() ?? "",
                IsLocked = false
            };

            return await _customerRepo.AddAsync(newCustomer);
        }

        // ============================================================
        // ĐĂNG NHẬP
        // ============================================================

        /// <summary>
        /// Xác thực đăng nhập.
        /// Trả về CustomerLoginResult (ID + Name) hoặc null nếu sai.
        /// </summary>
        public static async Task<CustomerLoginResult?> AuthenticateAsync(
            string email, string hashedPassword)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(hashedPassword))
                return null;

            return await _customerRepo.AuthenticateAsync(
                email.Trim().ToLower(), hashedPassword);
        }

        // ============================================================
        // MẬT KHẨU
        // ============================================================

        /// <summary>
        /// Đổi mật khẩu khách hàng.
        /// ✅ ĐÃ FIX: Tên hàm chuẩn Async và loại bỏ tham số thừa 'int v'.
        /// </summary>
        public static async Task<bool> ChangePasswordAsync(
            int customerID,
            string oldHashedPassword,
            string newHashedPassword)
        {
            if (string.IsNullOrWhiteSpace(newHashedPassword))
                throw new ArgumentException("Mật khẩu mới không được rỗng.");

            if (oldHashedPassword == newHashedPassword)
                throw new InvalidOperationException("Mật khẩu mới không được trùng mật khẩu cũ.");

            return await _customerRepo.ChangePasswordAsync(
                customerID, oldHashedPassword, newHashedPassword);
        }

        // ============================================================
        // PROFILE
        // ============================================================

        /// <summary>
        /// Lấy thông tin profile để hiển thị.
        /// </summary>
        public static async Task<CustomerProfileResult?> GetProfileAsync(int customerID)
        {
            if (customerID <= 0) return null;
            return await _customerRepo.GetProfileAsync(customerID);
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân.
        /// ✅ ĐÃ FIX: Loại bỏ tham số 'photo' hoàn toàn để khớp với yêu cầu của bạn.
        /// </summary>
        public static async Task<bool> UpdateProfileAsync(
            int customerID,
            string customerName,
            string contactName,
            string phone,
            string province,
            string address)
        {
            if (customerID <= 0)
                throw new ArgumentException("CustomerID không hợp lệ.");

            var existing = await _customerRepo.GetAsync(customerID);
            if (existing == null) return false;

            existing.CustomerName = customerName?.Trim() ?? "";
            existing.ContactName = contactName?.Trim() ?? "";
            existing.Phone = phone?.Trim() ?? "";
            existing.Province = province?.Trim() ?? "";
            existing.Address = address?.Trim() ?? "";

            return await _customerRepo.UpdateAsync(existing);
        }

        // ============================================================
        // TIỆN ÍCH
        // ============================================================

        /// <summary>
        /// Kiểm tra email đã tồn tại chưa.
        /// </summary>
        public static async Task<bool> EmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            bool valid = await _customerRepo.ValidateEmailAsync(email, 0);
            return !valid;
        }

        /// <summary>
        /// Lấy thông tin giao hàng mặc định.
        /// </summary>
        public static async Task<CustomerDeliveryInfo?> GetDeliveryInfoAsync(int customerID)
        {
            if (customerID <= 0) return null;
            return await _customerRepo.GetDeliveryInfoAsync(customerID);
        }
    }
}
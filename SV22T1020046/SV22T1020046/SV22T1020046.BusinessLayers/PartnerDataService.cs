using SV22T1020046.BusinessLayers;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.DataLayers.SQLServer;
using SV22T1020046.Models.Common;
using SV22T1020046.Models.Partner;
using SV22T1020046.Models.Security;

/// <summary>
/// Cung cấp các chức năng xử lý dữ liệu liên quan đến các đối tác của hệ thống
/// bao gồm: nhà cung cấp (Supplier), khách hàng (Customer) và người giao hàng (Shipper)
/// </summary>
public static class PartnerDataService
{
    private static readonly IGenericRepository<Supplier> supplierDB;
    private static readonly ICustomerRepository customerDB;
    private static readonly IGenericRepository<Shipper> shipperDB;

    /// <summary>
    /// Ctor
    /// </summary>
    static PartnerDataService()
    {
        supplierDB = new SupplierRepository(Configuration.ConnectionString);
        customerDB = new CustomerRepository(Configuration.ConnectionString);
        shipperDB = new ShipperRepository(Configuration.ConnectionString);
    }

    #region Supplier

    /// <summary>
    /// Tìm kiếm và lấy danh sách nhà cung cấp dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Supplier>> ListSuppliersAsync(PaginationSearchInput input)
    {
        return await supplierDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    public static async Task<Supplier?> GetSupplierAsync(int supplierID)
    {
        return await supplierDB.GetAsync(supplierID);
    }

    /// <summary>
    /// Bổ sung một nhà cung cấp mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddSupplierAsync(Supplier data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await supplierDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một nhà cung cấp.
    /// </summary>
    public static async Task<bool> UpdateSupplierAsync(Supplier data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await supplierDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một nhà cung cấp dựa vào mã nhà cung cấp.
    /// </summary>
    public static async Task<bool> DeleteSupplierAsync(int supplierID)
    {
        if (await supplierDB.IsUsedAsync(supplierID))
            return false;

        return await supplierDB.DeleteAsync(supplierID);
    }

    /// <summary>
    /// Kiểm tra xem một nhà cung cấp có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedSupplierAsync(int supplierID)
    {
        return await supplierDB.IsUsedAsync(supplierID);
    }

    #endregion

    #region Customer

    /// <summary>
    /// Tìm kiếm và lấy danh sách khách hàng dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Customer>> ListCustomerAsync(PaginationSearchInput input)
    {
        return await customerDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một khách hàng dựa vào mã khách hàng.
    /// </summary>
    public static async Task<Customer?> GetCustomerAsync(int customerID)
    {
        return await customerDB.GetAsync(customerID);
    }

    /// <summary>
    /// Bổ sung một khách hàng mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddCustomerAsync(Customer data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await customerDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một khách hàng.
    /// </summary>
    public static async Task<bool> UpdateCustomerAsync(Customer data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await customerDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một khách hàng dựa vào mã khách hàng.
    /// </summary>
    public static async Task<bool> DeleteCustomerAsync(int customerID)
    {
        if (await customerDB.IsUsedAsync(customerID))
            return false;

        return await customerDB.DeleteAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem một khách hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedCustomerAsync(int customerID)
    {
        return await customerDB.IsUsedAsync(customerID);
    }

    /// <summary>
    /// Kiểm tra xem email của khách hàng có hợp lệ không.
    /// </summary>
    /// <param name="email">Địa chỉ email cần kiểm tra</param>
    /// <param name="customerID">
    /// Bằng 0 nếu kiểm tra email đối với khách hàng mới.
    /// Khác 0 nếu kiểm tra email của khách hàng có mã là <paramref name="customerID"/>
    /// </param>
    /// <returns>True nếu email hợp lệ (chưa tồn tại), False nếu đã tồn tại.</returns>
    public static async Task<bool> ValidatelCustomerEmailAsync(string email, int customerID = 0)
    {
        return await customerDB.ValidateEmailAsync(email, customerID);
    }

    /// <summary>
    /// Xác thực đăng nhập khách hàng từ Shop.
    /// Chỉ trả về CustomerID, CustomerName, Photo — KHÔNG trả về Password.
    /// Password phải được hash SHA256 bởi caller trước khi truyền vào.
    /// </summary>
    /// <param name="email">Email đăng nhập</param>
    /// <param name="hashedPassword">Mật khẩu đã được hash SHA256</param>
    /// <returns>
    /// CustomerLoginResult nếu xác thực thành công, null nếu sai thông tin hoặc tài khoản bị khóa.
    /// </returns>
    public static async Task<CustomerLoginResult?> AuthenticateCustomerAsync(
        string email, string hashedPassword)
    {
        return await customerDB.AuthenticateAsync(email, hashedPassword);
    }

    /// <summary>
    /// Đổi mật khẩu khách hàng.
    /// Kiểm tra mật khẩu cũ trong DB trước khi cập nhật mới.
    /// Cả hai tham số password đều phải được hash SHA256 trước khi truyền vào.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần đổi mật khẩu</param>
    /// <param name="oldHashedPassword">Mật khẩu cũ đã hash</param>
    /// <param name="newHashedPassword">Mật khẩu mới đã hash</param>
    /// <returns>True nếu đổi thành công (mật khẩu cũ đúng), False nếu ngược lại.</returns>
    public static async Task<bool> ChangeCustomerPasswordAsync(
        int customerID, string oldHashedPassword, string newHashedPassword)
    {
        return await customerDB.ChangePasswordAsync(customerID, oldHashedPassword, newHashedPassword);
    }

    /// <summary>
    /// Lấy thông tin profile khách hàng để hiển thị trang cá nhân.
    /// Kết quả KHÔNG chứa Password.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần lấy profile</param>
    /// <returns>
    /// CustomerProfileResult nếu tìm thấy, null nếu không tồn tại.
    /// </returns>
    public static async Task<CustomerProfileResult?> GetCustomerProfileAsync(int customerID)
    {
        return await customerDB.GetProfileAsync(customerID);
    }

    /// <summary>
    /// Lấy thông tin giao hàng mặc định để pre-fill form Checkout.
    /// Chỉ trả về Province + Address — tránh over-fetch toàn bộ bảng Customer.
    /// </summary>
    /// <param name="customerID">Mã khách hàng cần lấy thông tin giao hàng</param>
    /// <returns>
    /// CustomerDeliveryInfo nếu tìm thấy, null nếu không tồn tại.
    /// </returns>
    public static async Task<CustomerDeliveryInfo?> GetCustomerDeliveryInfoAsync(int customerID)
    {
        return await customerDB.GetDeliveryInfoAsync(customerID);
    }

    #endregion

    #region Shipper

    /// <summary>
    /// Tìm kiếm và lấy danh sách người giao hàng dưới dạng phân trang.
    /// </summary>
    public static async Task<PagedResult<Shipper>> ListShippersAsync(PaginationSearchInput input)
    {
        return await shipperDB.ListAsync(input);
    }

    /// <summary>
    /// Lấy thông tin chi tiết của một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    public static async Task<Shipper?> GetShipperAsync(int shipperID)
    {
        return await shipperDB.GetAsync(shipperID);
    }

    /// <summary>
    /// Bổ sung một người giao hàng mới vào hệ thống.
    /// </summary>
    public static async Task<int> AddShipperAsync(Shipper data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await shipperDB.AddAsync(data);
    }

    /// <summary>
    /// Cập nhật thông tin của một người giao hàng.
    /// </summary>
    public static async Task<bool> UpdateShipperAsync(Shipper data)
    {
        //TODO: Kiểm tra dữ liệu hợp lệ
        return await shipperDB.UpdateAsync(data);
    }

    /// <summary>
    /// Xóa một người giao hàng dựa vào mã người giao hàng.
    /// </summary>
    public static async Task<bool> DeleteShipperAsync(int shipperID)
    {
        if (await shipperDB.IsUsedAsync(shipperID))
            return false;

        return await shipperDB.DeleteAsync(shipperID);
    }

    /// <summary>
    /// Kiểm tra xem một người giao hàng có đang được sử dụng trong dữ liệu hay không.
    /// </summary>
    public static async Task<bool> IsUsedShipperAsync(int shipperID)
    {
        return await shipperDB.IsUsedAsync(shipperID);
    }

    #endregion
}
namespace SV22T1020046.Models.Security
{
    /// <summary>
    /// Kết quả trả về sau khi xác thực đăng nhập thành công.
    /// Chỉ chứa 3 trường tối thiểu — KHÔNG bao giờ chứa Password.
    /// </summary>
    public class CustomerLoginResult
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = "";
    }
}
namespace SV22T1020046.Models.Security
{
    /// <summary>
    /// DTO hiển thị trang Profile của khách hàng.
    /// Không chứa Password.
    /// </summary>
    public class CustomerProfileResult
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = "";
        public string ContactName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Province { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
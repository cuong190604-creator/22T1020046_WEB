namespace SV22T1020046.Models.Partner
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ContactName { get; set; } = string.Empty;
        public string? Province { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string Email { get; set; } = string.Empty;

        // 🔥 THÊM 2 FIELD NÀY
        public string Password { get; set; } = string.Empty;

        public bool IsLocked { get; set; }

        public string Status => IsLocked ? "Bị khóa" : "Hoạt động";
        public string StatusClass => IsLocked ? "badge bg-danger" : "badge bg-success";
    }
}
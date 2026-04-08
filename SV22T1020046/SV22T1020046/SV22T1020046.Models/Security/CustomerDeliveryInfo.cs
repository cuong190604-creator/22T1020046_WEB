namespace SV22T1020046.Models.Security
{
    /// <summary>
    /// DTO pre-fill form Checkout.
    /// Chỉ chứa 2 cột Province + Address — tránh over-fetch toàn bộ bảng Customer.
    /// </summary>
    public class CustomerDeliveryInfo
    {
        public string Province { get; set; } = "";
        public string Address { get; set; } = "";
    }
}
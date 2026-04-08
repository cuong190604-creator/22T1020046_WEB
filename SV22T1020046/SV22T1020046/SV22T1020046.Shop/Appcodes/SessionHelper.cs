using System.Text.Json;

namespace SV22T1020046.Shop.Appcodes
{
    /// <summary>
    /// Lưu/lấy điều kiện tìm kiếm vào Session để duy trì kết quả
    /// khi khách hàng chuyển trang rồi quay lại.
    /// </summary>
    public static class SessionHelper
    {
        public static void Set<T>(ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T? Get<T>(ISession session, string key)
        {
            var json = session.GetString(key);
            return json == null ? default : JsonSerializer.Deserialize<T>(json);
        }

        public static void Remove(ISession session, string key)
        {
            session.Remove(key);
        }
    }

    /// <summary>Các key Session dùng chung toàn Shop</summary>
    public static class SessionKeys
    {
        public const string PRODUCT_SEARCH = "Shop_ProductSearch";
        public const string ORDER_HISTORY_SEARCH = "Shop_OrderHistorySearch";
    }
}
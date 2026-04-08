namespace SV22T1020046.BusinessLayers
{
    /// <summary>
    /// lớp lưu giữ các thông tin cấu hình sử dụng Business Layer
    /// </summary>
    public static class Configuration
    {
        private static string _connectionString = "";
        /// <summary>
        /// Hàm có chức nagnw khởi tạo cấu hình cho Business Layer
        /// (Hàm này phải đc gọi khi chạy ứng dụng)
        /// </summary>
        /// <param name="connectionString"></param>
        public static void Initialize(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        ///  Lấy chuỗi tham số kết nối đến cơ sở dữ liệu
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}

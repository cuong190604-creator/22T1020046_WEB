namespace SV22T1020046.Shop.Appcodes
{
    /// <summary>Chuẩn hóa response JSON cho AJAX calls</summary>
    public class ApiResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public object? Data { get; set; }

        public static ApiResult Ok(string message = "Thành công", object? data = null)
            => new() { Success = true, Message = message, Data = data };

        public static ApiResult Fail(string message)
            => new() { Success = false, Message = message };
    }
}
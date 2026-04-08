namespace SV22T1020046.Shop.Appcodes
{
    /// <summary>Input model cho đăng nhập — chỉ chứa đúng 2 trường cần thiết</summary>
    public class LoginInput
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    /// <summary>Input model đăng ký tài khoản mới</summary>
    public class RegisterInput
    {
        public string CustomerName { get; set; } = "";
        public string ContactName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
        public string? Province { get; set; }
        public string? Address { get; set; }
    }

    /// <summary>Input đổi mật khẩu</summary>
    public class ChangePasswordInput
    {
        public string OldPassword { get; set; } = "";
        public string NewPassword { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
    }
}
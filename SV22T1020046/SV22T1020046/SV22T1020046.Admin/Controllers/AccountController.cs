using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Models.Security;
using System.Threading.Tasks;

namespace SV22T1020046.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến tài khoản người dùng
    /// </summary>
    [Authorize]
    public class AccountController : Controller
    {
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.Username = username;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Vui lòng nhập tên đăng nhập và mật khẩu");
                return View();
            }
            string hashedPassword = CryptHelper.HashMD5(password);
            //TODO: lấy thông tin tài khoản từ dựa vào tên đăng nhập và mật khẩu, vid dụ:
            //var account = await SecurityDataService.AuthenticateEmployeeAsync(username, hashedPassword);
            //giả lập tạm
            var userAccount = await UserAccountService.AuthorizeAsync(AccountTypes.Employee, username, hashedPassword);
            if (userAccount == null)
            {
                ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
                return View();
            }
            // thông tin đăng nhập hợp lệ:

            //Chuẩn bị thông tin sẽ ghi lên giấy chứng nhận
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };
            // Tạo giấy chứng nhận (claimPrincipal)
            var principal = userData.CreatePrincipal();

            // Trao giấy chứng nhận cho Client
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        // GET: Account/ChangePassword
        [HttpGet]
        public IActionResult ChangePassword()
        {
            // Chỉ trả về View, không cần Model Employee vì đây là tài khoản cá nhân
            return View();
        }

        // POST: Account/ChangePassword
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            // 1. Kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                ModelState.AddModelError("", "Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới");
                return View();
            }

            // 2. Kiểm tra khớp mật khẩu mới
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Xác nhận mật khẩu mới không khớp");
                return View();
            }

            // 3. Lấy UserName của người đang đăng nhập
            string userName = User.GetUserData()?.UserName;

            // 4. Gọi Service đổi mật khẩu (Cần mật khẩu cũ để xác thực)
            bool result = await UserAccountService.ChangePasswordAsync(
                AccountTypes.Employee,
                userName,
                CryptHelper.HashMD5(oldPassword),
                CryptHelper.HashMD5(newPassword)
            );

            if (result)
            {
                ViewBag.Message = "Đổi mật khẩu thành công!";
                return View();
            }
            else
            {
                ModelState.AddModelError("", "Mật khẩu cũ không chính xác");
                return View();
            }
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Models.Security;
using SV22T1020046.Shop.Appcodes;
using System.Security.Claims;

namespace SV22T1020046.Shop.Controllers
{
    public class AccountController : Controller
    {
        // ============================================================
        // ĐĂNG KÝ (FIX LỖI 404)
        // ============================================================
        [HttpGet]
        public IActionResult Register()
        {
            if (ApplicationContext.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View(new RegisterInput());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterInput model)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                bool emailExists = await CustomerAccountService.EmailExistsAsync(model.Email);
                if (emailExists)
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng");
                    return View(model);
                }

                // Gọi RegisterAsync (Đảm bảo Business Layer của bạn khớp tham số này)
                int newId = await CustomerAccountService.RegisterAsync(
                    model.CustomerName,
                    model.ContactName ?? "",
                    model.Phone ?? "",
                    model.Email,
                    CryptHelper.HashMD5(model.Password),
                    model.Province ?? "",
                    model.Address ?? ""
                );

                if (newId > 0)
                {
                    await SignInCustomerAsync(newId, model.CustomerName, model.Email);
                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Đăng ký thất bại, vui lòng thử lại.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(model);
            }
        }

        // ============================================================
        // ĐĂNG NHẬP
        // ============================================================
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (ApplicationContext.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginInput());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginInput model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (string.IsNullOrWhiteSpace(model.Email) || string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("", "Vui lòng nhập email và mật khẩu");
                return View(model);
            }

            var customer = await CustomerAccountService.AuthenticateAsync(model.Email, CryptHelper.HashMD5(model.Password));

            if (customer == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng");
                return View(model);
            }

            await SignInCustomerAsync(customer.CustomerID, customer.CustomerName, model.Email, model.RememberMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ============================================================
        // ĐĂNG XUẤT & ĐỔI MẬT KHẨU
        // ============================================================
        [Authorize, HttpGet]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [Authorize, HttpGet]
        public IActionResult ChangePassword() => View(new ChangePasswordInput());

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordInput model)
        {
            if (!ModelState.IsValid) return View(model);

            var current = ApplicationContext.CurrentCustomer!;
            bool ok = await CustomerAccountService.ChangePasswordAsync(
                current.CustomerID,
                CryptHelper.HashMD5(model.OldPassword),
                CryptHelper.HashMD5(model.NewPassword)
            );

            if (!ok)
            {
                ModelState.AddModelError("OldPassword", "Mật khẩu hiện tại không đúng");
                return View(model);
            }

            TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("Index", "Profile");
        }

        private async Task SignInCustomerAsync(int id, string name, string email, bool rememberMe = false)
        {
            var claims = new List<Claim> {
                new Claim("CustomerID", id.ToString()),
                new Claim("CustomerName", name),
                new Claim(ClaimTypes.Email, email ?? "")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var authProps = new AuthenticationProperties { IsPersistent = rememberMe };
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProps);
        }
    }
}
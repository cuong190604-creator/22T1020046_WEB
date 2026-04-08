using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Models.Security;
using SV22T1020046.Shop.Appcodes;

namespace SV22T1020046.Shop.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        /// <summary>
        /// Hiển thị trang thông tin cá nhân
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Lấy thông tin khách hàng từ ApplicationContext
            var current = ApplicationContext.CurrentCustomer;
            if (current == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy profile chi tiết từ Database
            CustomerProfileResult? profile =
                await CustomerAccountService.GetProfileAsync(current.CustomerID);

            if (profile == null)
                return RedirectToAction("Logout", "Account");

            ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
            return View(profile);
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân (Đã loại bỏ xử lý Photo)
        /// </summary>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(
            string customerName,
            string? contactName,
            string? phone,
            string? province,
            string? address)
        {
            var current = ApplicationContext.CurrentCustomer;
            if (current == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra dữ liệu đầu vào cơ bản
            if (string.IsNullOrWhiteSpace(customerName))
            {
                ModelState.AddModelError("CustomerName", "Vui lòng nhập tên khách hàng");
                ViewBag.Provinces = await DictionaryDataService.ListProvincesAsync();
                var profile = await CustomerAccountService.GetProfileAsync(current.CustomerID);
                return View("Index", profile);
            }

            // Gọi Service cập nhật thông tin (Không truyền tham số Photo)
            bool ok = await CustomerAccountService.UpdateProfileAsync(
                customerID: current.CustomerID,
                customerName: customerName,
                contactName: contactName ?? "",
                phone: phone ?? "",
                province: province ?? "",
                address: address ?? ""
            );

            if (ok)
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            else
                TempData["ErrorMessage"] = "Cập nhật thất bại, vui lòng thử lại!";

            return RedirectToAction("Index");
        }
    }
}
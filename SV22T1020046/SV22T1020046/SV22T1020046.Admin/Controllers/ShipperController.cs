using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Models.Common;
using SV22T1020046.Models.Partner;

namespace SV22T1020046.Admin.Controllers
{
    [Authorize]
    public class ShipperController : Controller
    {
        private const string SHIPPER_SEARCH = "ShipperSearchInput";

        /// <summary>
        /// Hiển thị trang chính + giữ trạng thái tìm kiếm
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);

            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = string.Empty
                };
            }
            else
            {
                // 🔥 đảm bảo không lỗi PageSize = 0
                input.PageSize = ApplicationContext.PageSize;
            }

            return View(input);
        }

        /// <summary>
        /// Tìm kiếm + lưu lại trạng thái
        /// </summary>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            // 🔥 đảm bảo PageSize luôn hợp lệ
            input.PageSize = ApplicationContext.PageSize;

            // 🔥 LƯU SESSION
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);

            var result = await PartnerDataService.ListShippersAsync(input);

            return View(result);
        }

        /// <summary>
        /// Tạo mới
        /// </summary>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung người giao hàng";

            var model = new Shipper()
            {
                ShipperID = 0
            };

            return View("Edit", model);
        }

        /// <summary>
        /// Lưu dữ liệu (thêm / cập nhật)
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            try
            {
                ViewBag.Title = data.ShipperID == 0
                    ? "Bổ sung người giao hàng"
                    : "Cập nhật thông tin người giao hàng";

                // Validate
                if (string.IsNullOrWhiteSpace(data.ShipperName))
                    ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

                if (string.IsNullOrWhiteSpace(data.Phone))
                    ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Save
                if (data.ShipperID == 0)
                    await PartnerDataService.AddShipperAsync(data);
                else
                    await PartnerDataService.UpdateShipperAsync(data);

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Hệ thống lỗi, vui lòng thử lại");
                return View("Edit", data);
            }
        }

        /// <summary>
        /// Sửa
        /// </summary>
        public async Task<IActionResult> Edit(int id)
        {
            var model = await PartnerDataService.GetShipperAsync(id);

            if (model == null)
            {
                return RedirectToAction("Index");
            }

            ViewBag.Title = "Chỉnh sửa người giao hàng";
            return View(model);
        }

        /// <summary>
        /// Xóa
        /// </summary>
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                if (Request.Method == "POST")
                {
                    await PartnerDataService.DeleteShipperAsync(id);
                    return RedirectToAction("Index");
                }

                var model = await PartnerDataService.GetShipperAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                ViewBag.CanDelete = !await PartnerDataService.IsUsedShipperAsync(id);

                return View(model);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
    }
}
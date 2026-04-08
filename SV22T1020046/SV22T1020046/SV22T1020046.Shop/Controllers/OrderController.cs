using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Shop.Appcodes;
using SV22T1020046.Shop.Models;
using SV22T1020046.Models.Sales;

namespace SV22T1020046.Shop.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private ShoppingCartService CartService =>
            new ShoppingCartService(HttpContext.Session);

        // ============================================================
        // CHECKOUT
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = CartService.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var current = ApplicationContext.CurrentCustomer!;

            var deliveryInfo = await CustomerAccountService
                .GetDeliveryInfoAsync(current.CustomerID);

            ViewBag.Cart = cart;
            ViewBag.Total = CartService.TotalAmount;
            ViewBag.Provinces = DictionaryDataService.ListProvinces();
            ViewBag.DeliveryInfo = deliveryInfo;

            return View();
        }

        // ============================================================
        // PLACE ORDER
        // ============================================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(string deliveryProvince, string deliveryAddress)
        {
            var cart = CartService.GetCart();
            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            var current = ApplicationContext.CurrentCustomer!;

            if (string.IsNullOrWhiteSpace(deliveryAddress))
            {
                ModelState.AddModelError("", "Vui lòng nhập địa chỉ giao hàng");
                ViewBag.Cart = cart;
                ViewBag.Total = CartService.TotalAmount;
                ViewBag.Provinces = DictionaryDataService.ListProvinces();
                return View("Checkout");
            }

            try
            {
                var orderDetails = cart.Select(c => new OrderDetail
                {
                    ProductID = c.ProductID,
                    Quantity = c.Quantity,
                    SalePrice = c.Price
                }).ToList();

                // 🔥 FIX QUAN TRỌNG
                int orderId = await SalesDataService.CreateOrderAsync(
                    current.CustomerID,
                    deliveryProvince,
                    deliveryAddress,
                    orderDetails
                );

                CartService.ClearCart();

                return RedirectToAction("Detail", new { id = orderId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View("Checkout");
            }
        }

        // ============================================================
        // ORDER DETAIL
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var current = ApplicationContext.CurrentCustomer!;

            var order = await SalesDataService
                .GetCustomerOrderAsync(id, current.CustomerID);

            if (order == null)
                return NotFound();

            // 🔥 FIX METHOD
            var details = await SalesDataService.ListDetailsAsync(id);

            ViewBag.Details = details;
            return View(order);
        }

        // ============================================================
        // ORDER HISTORY
        // ============================================================
        [HttpGet]
        public async Task<IActionResult> History(int? page, int? status)
        {
            var input = SessionHelper.Get<OrderHistorySearchInput>(
                            HttpContext.Session, SessionKeys.ORDER_HISTORY_SEARCH)
                        ?? new OrderHistorySearchInput();

            if (page.HasValue) input.Page = page.Value;
            if (status.HasValue)
            {
                input.Status = status.Value;
                input.Page = 1;
            }

            input.PageSize = 10;

            SessionHelper.Set(HttpContext.Session,
                SessionKeys.ORDER_HISTORY_SEARCH, input);

            var current = ApplicationContext.CurrentCustomer!;

            var result = await SalesDataService.ListCustomerOrdersAsync(
                current.CustomerID,
                input.Page,
                input.PageSize,
                input.Status
            );

            ViewBag.Input = input;
            ViewBag.RowCount = result.RowCount;
            ViewBag.PageCount = result.PageCount;

            return View(result.DataItems);
        }

        // ============================================================
        // CANCEL ORDER
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var current = ApplicationContext.CurrentCustomer!;

            bool ok = await SalesDataService
                .CustomerCancelOrderAsync(id, current.CustomerID);

            if (!ok)
                return Json(ApiResult.Fail("Không thể hủy"));

            return Json(ApiResult.Ok("Đã hủy"));
        }
    }
}
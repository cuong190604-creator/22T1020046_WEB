using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Shop.Appcodes;
using SV22T1020046.Shop.Models;

namespace SV22T1020046.Shop.Controllers
{
    public class CartController : Controller
    {
        private ShoppingCartService CartService =>
            new ShoppingCartService(HttpContext.Session);

        // ============================================================
        // XEM GIỎ HÀNG
        // ============================================================
        public IActionResult Index()
        {
            var cart = CartService.GetCart();
            return View(cart);
        }

        // ============================================================
        // THÊM VÀO GIỎ (AJAX)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await ProductDataService.GetProductAsync(productId);
            if (product == null || !product.IsSelling)
                return Json(ApiResult.Fail("Sản phẩm không tồn tại"));

            if (quantity < 1) quantity = 1;

            CartService.AddToCart(new CartItem
            {
                ProductID = product.ProductID,
                ProductName = product.ProductName,
                Photo = product.Photo ?? "",
                Price = product.Price,
                Unit = product.Unit,
                Quantity = quantity
            });

            return Json(ApiResult.Ok("Đã thêm vào giỏ hàng", new { count = CartService.Count }));
        }

        // ============================================================
        // CẬP NHẬT SỐ LƯỢNG (AJAX)
        // ============================================================
        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            CartService.UpdateQuantity(productId, quantity);
            var cart = CartService.GetCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            return Json(ApiResult.Ok(data: new
            {
                subTotal = item?.SubTotal ?? 0,
                total = CartService.TotalAmount,
                count = CartService.Count
            }));
        }

        // ============================================================
        // XÓA KHỎI GIỎ
        // ============================================================
        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            CartService.RemoveFromCart(productId);
            return Json(ApiResult.Ok(data: new
            {
                total = CartService.TotalAmount,
                count = CartService.Count
            }));
        }

        // ============================================================
        // XÓA TOÀN BỘ GIỎ
        // ============================================================
        [HttpPost]
        public IActionResult ClearCart()
        {
            CartService.ClearCart();
            return RedirectToAction("Index");
        }

        // ============================================================
        // SỐ LƯỢNG GIỎ (AJAX - cho badge header)
        // ============================================================
        public IActionResult GetCount()
        {
            return Json(new { count = CartService.Count });
        }
    }
}
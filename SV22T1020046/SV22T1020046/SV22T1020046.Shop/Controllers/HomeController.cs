using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
// Thêm 2 dòng này để nhận diện đúng Model
using SV22T1020046.Models.Catalog;
using SV22T1020046.Models.Common;

namespace SV22T1020046.Shop.Controllers
{
    public class HomeController : Controller
    {
        public async Task<IActionResult> Index()
        {
            // Lấy danh sách sản phẩm nổi bật (Trang 1, 8 sản phẩm)
            var productResult = await ProductDataService.ListProductsAsync(
                new ProductSearchInput // Đã nhận diện được nhờ namespace Catalog ở trên
                {
                    Page = 1,
                    PageSize = 8,
                    SearchValue = ""
                });

            // Lấy danh sách loại hàng để hiển thị Menu/Sidebar
            var categoryResult = await CatalogDataService.ListCategoriesAsync(
                new PaginationSearchInput // Đã nhận diện được nhờ namespace Common ở trên
                {
                    Page = 1,
                    PageSize = 20,
                    SearchValue = ""
                });

            // Truyền dữ liệu ra View thông qua ViewBag
            ViewBag.FeaturedProducts = productResult.DataItems;
            ViewBag.Categories = categoryResult.DataItems;

            return View();
        }

        public IActionResult Error() => View();
    }
}
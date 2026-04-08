using Microsoft.AspNetCore.Mvc;
using SV22T1020046.BusinessLayers;
using SV22T1020046.Shop.Appcodes;
using SV22T1020046.Shop.Models;
using CatalogSearchInput = SV22T1020046.Models.Catalog.ProductSearchInput;

namespace SV22T1020046.Shop.Controllers
{
    public class ProductController : Controller
    {
        private const int DEFAULT_PAGE_SIZE = 12;

        public async Task<IActionResult> Detail(int id)
        {
            var product = await ProductDataService.GetProductAsync(id);
            if (product == null || !product.IsSelling)
                return RedirectToAction("Index");
            return View(product);
        }
        [HttpGet]
        public async Task<IActionResult> Index(int? page, string? searchValue, int? categoryId, string? sortBy, decimal? minPrice, decimal? maxPrice, bool clearSearch = false)
        {
            var input = SessionHelper.Get<CatalogSearchInput>(HttpContext.Session, SessionKeys.PRODUCT_SEARCH) ?? new CatalogSearchInput();

            if (clearSearch)
            {
                input = new CatalogSearchInput();
            }
            else
            {
                if (page.HasValue) input.Page = page.Value;
                if (searchValue != null) { input.SearchValue = searchValue; input.Page = 1; }
                if (categoryId.HasValue) { input.CategoryID = categoryId.Value; input.Page = 1; }
                if (sortBy != null) { input.SortBy = sortBy; input.Page = 1; }
                if (minPrice.HasValue) { input.MinPrice = minPrice.Value; input.Page = 1; }
                if (maxPrice.HasValue) { input.MaxPrice = maxPrice.Value; input.Page = 1; }
            }

            input.PageSize = DEFAULT_PAGE_SIZE;
            input.IsSelling = true; // Luôn chỉ lấy hàng đang bán ở Shop

            SessionHelper.Set(HttpContext.Session, SessionKeys.PRODUCT_SEARCH, input);

            // Gửi dữ liệu xuống Business Layer
            var result = await ProductDataService.ListProductsAsync(input);

            var categories = await CatalogDataService.ListCategoriesAsync(new SV22T1020046.Models.Common.PaginationSearchInput
            {
                Page = 1,
                PageSize = 100,
                SearchValue = ""
            });

            ViewBag.Input = input;
            ViewBag.RowCount = result.RowCount;
            ViewBag.PageCount = result.PageCount;
            ViewBag.Categories = categories.DataItems;

            return View(result.DataItems);
        }
    }
}
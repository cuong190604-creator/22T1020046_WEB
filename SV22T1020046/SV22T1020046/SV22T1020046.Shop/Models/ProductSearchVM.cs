namespace SV22T1020046.Shop.Models
{
    public class ProductSearchVM
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public string SearchValue { get; set; } = "";
        public int CategoryID { get; set; } = 0;
        public decimal MinPrice { get; set; } = 0;
        public decimal MaxPrice { get; set; } = 0;
        public string SortBy { get; set; } = ""; // "price_asc", "price_desc", "newest"
    }

    public class OrderHistorySearchInput
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int Status { get; set; } = 0;
    }
}
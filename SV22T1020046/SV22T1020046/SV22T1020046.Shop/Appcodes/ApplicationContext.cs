using SV22T1020046.Models;
using System.Security.Claims;

namespace SV22T1020046.Shop.Appcodes
{
    public static class ApplicationContext
    {
        private static IHttpContextAccessor? _contextAccessor;
        public static void Configure(IHttpContextAccessor accessor) => _contextAccessor = accessor;
        private static HttpContext? HttpContext => _contextAccessor?.HttpContext;

        public static CustomerAccount? CurrentCustomer
        {
            get
            {
                var user = HttpContext?.User;
                if (user == null || user.Identity == null || !user.Identity.IsAuthenticated) return null;

                int.TryParse(user.FindFirstValue("CustomerID"), out int id);
                if (id <= 0) return null;

                return new CustomerAccount
                {
                    CustomerID = id,
                    CustomerName = user.FindFirstValue("CustomerName") ?? "",
                    Email = user.FindFirstValue(ClaimTypes.Email) ?? ""
                };
            }
        }

        public static bool IsAuthenticated => HttpContext?.User?.Identity?.IsAuthenticated == true;
    }

    public class CustomerAccount
    {
        public int CustomerID { get; set; }
        public string CustomerName { get; set; } = "";
        public string Email { get; set; } = "";
        // ĐÃ XÓA PHOTO
    }
}
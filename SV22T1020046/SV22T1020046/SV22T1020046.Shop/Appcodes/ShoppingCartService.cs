using SV22T1020046.Shop.Models;
using System.Text.Json;

namespace SV22T1020046.Shop.Appcodes
{
    /// <summary>
    /// Quản lý giỏ hàng trong Session (không lưu DB cho đến khi đặt hàng).
    /// Key: ProductID → CartItem.
    /// </summary>
    public class ShoppingCartService
    {
        private const string CART_KEY = "ShoppingCart";
        private readonly ISession _session;

        public ShoppingCartService(ISession session)
        {
            _session = session;
        }

        private List<CartItem> LoadCart()
        {
            var json = _session.GetString(CART_KEY);
            return string.IsNullOrEmpty(json)
                ? new List<CartItem>()
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            _session.SetString(CART_KEY, JsonSerializer.Serialize(cart));
        }

        public List<CartItem> GetCart() => LoadCart();

        public int Count => LoadCart().Sum(x => x.Quantity);

        public void AddToCart(CartItem item)
        {
            var cart = LoadCart();
            var existing = cart.FirstOrDefault(x => x.ProductID == item.ProductID);
            if (existing != null)
                existing.Quantity += item.Quantity;
            else
                cart.Add(item);
            SaveCart(cart);
        }

        public void UpdateQuantity(int productId, int quantity)
        {
            var cart = LoadCart();
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null)
            {
                if (quantity <= 0)
                    cart.Remove(item);
                else
                    item.Quantity = quantity;
            }
            SaveCart(cart);
        }

        public void RemoveFromCart(int productId)
        {
            var cart = LoadCart();
            cart.RemoveAll(x => x.ProductID == productId);
            SaveCart(cart);
        }

        public void ClearCart()
        {
            _session.Remove(CART_KEY);
        }

        public decimal TotalAmount => LoadCart().Sum(x => x.Price * x.Quantity);
    }
}
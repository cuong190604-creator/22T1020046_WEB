using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.DataLayers.SQLServer;
using SV22T1020046.Models.Common;
using SV22T1020046.Models.Sales;

namespace SV22T1020046.BusinessLayers
{
    public static class SalesDataService
    {
        private static readonly IOrderRepository orderDB;

        static SalesDataService()
        {
            orderDB = new OrderRepository(Configuration.ConnectionString);
        }

        // ============================================================
        // ADMIN
        // ============================================================

        public static async Task<PagedResult<OrderViewInfo>> ListOrdersAsync(OrderSearchInput input)
        {
            return await orderDB.ListAsync(input);
        }

        public static async Task<OrderViewInfo?> GetOrderAsync(int orderID)
        {
            return await orderDB.GetAsync(orderID);
        }

        public static async Task<int> AddOrderAsync(Order data)
        {
            data.Status = OrderStatusEnum.New;
            data.OrderTime = DateTime.Now;
            return await orderDB.AddAsync(data);
        }

        public static async Task<bool> UpdateOrderAsync(Order data)
        {
            return await orderDB.UpdateAsync(data);
        }

        public static async Task<bool> DeleteOrderAsync(int orderID)
        {
            return await orderDB.DeleteAsync(orderID);
        }

        // ============================================================
        // CUSTOMER - NEW METHODS 🔥
        // ============================================================

        /// <summary>
        /// Tạo đơn hàng từ giỏ hàng
        /// </summary>
        public static async Task<int> CreateOrderAsync(
            int customerID,
            string deliveryProvince,
            string deliveryAddress,
            List<OrderDetail> details)
        {
            var order = new Order
            {
                CustomerID = customerID,
                DeliveryProvince = deliveryProvince,
                DeliveryAddress = deliveryAddress,
                OrderTime = DateTime.Now,
                Status = OrderStatusEnum.New
            };

            int orderId = await orderDB.AddAsync(order);

            foreach (var item in details)
            {
                item.OrderID = orderId;
                await orderDB.AddDetailAsync(item);
            }

            return orderId;
        }

        /// <summary>
        /// Lấy đơn hàng của customer (có kiểm tra quyền)
        /// </summary>
        public static async Task<OrderViewInfo?> GetCustomerOrderAsync(int orderID, int customerID)
        {
            var order = await orderDB.GetAsync(orderID);

            if (order == null || order.CustomerID != customerID)
                return null;

            return order;
        }

        /// <summary>
        /// Danh sách đơn hàng của customer
        /// </summary>
        public static async Task<PagedResult<OrderViewInfo>> ListCustomerOrdersAsync(
            int customerID,
            int page,
            int pageSize,
            int status = 0)
        {
            var input = new OrderSearchInput
            {
                Page = page,
                PageSize = pageSize,
                CustomerID = customerID,
                Status = (OrderStatusEnum)status
            };

            return await orderDB.ListAsync(input);
        }

        /// <summary>
        /// Hủy đơn hàng (customer)
        /// </summary>
        public static async Task<bool> CustomerCancelOrderAsync(int orderID, int customerID)
        {
            var order = await orderDB.GetAsync(orderID);

            if (order == null || order.CustomerID != customerID)
                return false;

            if (order.Status != OrderStatusEnum.New)
                return false;

            order.Status = OrderStatusEnum.Cancelled;
            order.FinishedTime = DateTime.Now;

            return await orderDB.UpdateAsync(order);
        }

        // ============================================================
        // ORDER STATUS (ADMIN)
        // ============================================================

        public static async Task<bool> AcceptOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.AcceptTime = DateTime.Now;
            order.Status = OrderStatusEnum.Accepted;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> RejectOrderAsync(int orderID, int employeeID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.New)
                return false;

            order.EmployeeID = employeeID;
            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Rejected;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CancelOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null)
                return false;

            if (order.Status != OrderStatusEnum.New &&
                order.Status != OrderStatusEnum.Accepted)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Cancelled;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> ShipOrderAsync(int orderID, int shipperID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.Accepted)
                return false;

            order.ShipperID = shipperID;
            order.ShippedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Shipping;

            return await orderDB.UpdateAsync(order);
        }

        public static async Task<bool> CompleteOrderAsync(int orderID)
        {
            var order = await orderDB.GetAsync(orderID);
            if (order == null || order.Status != OrderStatusEnum.Shipping)
                return false;

            order.FinishedTime = DateTime.Now;
            order.Status = OrderStatusEnum.Completed;

            return await orderDB.UpdateAsync(order);
        }

        // ============================================================
        // ORDER DETAILS
        // ============================================================

        public static async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            return await orderDB.ListDetailsAsync(orderID);
        }

        public static async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            return await orderDB.GetDetailAsync(orderID, productID);
        }

        public static async Task<bool> AddDetailAsync(OrderDetail data)
        {
            return await orderDB.AddDetailAsync(data);
        }

        public static async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            return await orderDB.UpdateDetailAsync(data);
        }

        public static async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            return await orderDB.DeleteDetailAsync(orderID, productID);
        }
    }
}
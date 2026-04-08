using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.Common;
using SV22T1020046.Models.Sales;

namespace SV22T1020046.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu đơn hàng
    /// </summary>
    public class OrderRepository : IOrderRepository
    {
        private readonly string _connectionString;

        public OrderRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Danh sách đơn hàng có phân trang
        /// </summary>
        public async Task<PagedResult<OrderViewInfo>> ListAsync(OrderSearchInput input)
        {
            PagedResult<OrderViewInfo> result = new PagedResult<OrderViewInfo>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            List<OrderViewInfo> data = new List<OrderViewInfo>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                await conn.OpenAsync();

                // Xây dựng điều kiện lọc
                string where = "WHERE (1 = 1)";
                if (input.Status != 0)
                    where += " AND Status = @Status";
                if (input.CustomerID.HasValue)
                    where += " AND o.CustomerID = @CustomerID";
                if (input.DateFrom.HasValue)
                    where += " AND OrderTime >= @DateFrom";
                if (input.DateTo.HasValue)
                    where += " AND OrderTime <= @DateTo";
                if (!string.IsNullOrEmpty(input.SearchValue))
                {
                    where += @" AND (CustomerName LIKE @SearchValue 
                                     OR DeliveryProvince LIKE @SearchValue
                                     OR DeliveryAddress LIKE @SearchValue)";
                }

                // Câu lệnh SQL lấy tổng số dòng
                string sqlCount = $@"SELECT COUNT(*) 
                                    FROM Orders AS o
                                    LEFT JOIN Customers AS c ON o.CustomerID = c.CustomerID
                                    {where}";

                SqlCommand cmdCount = new SqlCommand(sqlCount, conn);
                if (input.Status != 0) cmdCount.Parameters.AddWithValue("@Status", (int)input.Status);
                if (input.CustomerID.HasValue) cmdCount.Parameters.AddWithValue("@CustomerID", input.CustomerID.Value);
                if (input.DateFrom.HasValue) cmdCount.Parameters.AddWithValue("@DateFrom", input.DateFrom.Value);
                if (input.DateTo.HasValue) cmdCount.Parameters.AddWithValue("@DateTo", input.DateTo.Value);
                if (!string.IsNullOrEmpty(input.SearchValue)) cmdCount.Parameters.AddWithValue("@SearchValue", $"%{input.SearchValue}%");

                result.RowCount = Convert.ToInt32(await cmdCount.ExecuteScalarAsync());

                // Câu lệnh SQL lấy dữ liệu trang hiện tại
                string sql = $@"SELECT o.*, c.CustomerName, c.ContactName AS CustomerContactName,
                                       c.Email AS CustomerEmail, c.Phone AS CustomerPhone, c.Address AS CustomerAddress,
                                       e.FullName AS EmployeeName, s.ShipperName, s.Phone AS ShipperPhone
                                FROM Orders AS o
                                LEFT JOIN Customers AS c ON o.CustomerID = c.CustomerID
                                LEFT JOIN Employees AS e ON o.EmployeeID = e.EmployeeID
                                LEFT JOIN Shippers AS s ON o.ShipperID = s.ShipperID
                                {where}
                                ORDER BY OrderTime DESC
                                OFFSET @Offset ROWS
                                FETCH NEXT @PageSize ROWS ONLY";

                SqlCommand cmd = new SqlCommand(sql, conn);
                if (input.Status != 0) cmd.Parameters.AddWithValue("@Status", (int)input.Status);
                if (input.CustomerID.HasValue) cmd.Parameters.AddWithValue("@CustomerID", input.CustomerID.Value);
                if (input.DateFrom.HasValue) cmd.Parameters.AddWithValue("@DateFrom", input.DateFrom.Value);
                if (input.DateTo.HasValue) cmd.Parameters.AddWithValue("@DateTo", input.DateTo.Value);
                if (!string.IsNullOrEmpty(input.SearchValue)) cmd.Parameters.AddWithValue("@SearchValue", $"%{input.SearchValue}%");
                cmd.Parameters.AddWithValue("@Offset", (input.Page - 1) * input.PageSize);
                cmd.Parameters.AddWithValue("@PageSize", input.PageSize);

                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    data.Add(new OrderViewInfo()
                    {
                        OrderID = Convert.ToInt32(reader["OrderID"]),
                        CustomerID = reader["CustomerID"] as int?,
                        OrderTime = Convert.ToDateTime(reader["OrderTime"]),
                        DeliveryProvince = reader["DeliveryProvince"]?.ToString(),
                        DeliveryAddress = reader["DeliveryAddress"]?.ToString(),
                        EmployeeID = reader["EmployeeID"] as int?,
                        AcceptTime = reader["AcceptTime"] as DateTime?,
                        ShipperID = reader["ShipperID"] as int?,
                        ShippedTime = reader["ShippedTime"] as DateTime?,
                        FinishedTime = reader["FinishedTime"] as DateTime?,
                        Status = (OrderStatusEnum)Convert.ToInt32(reader["Status"]),

                        CustomerName = reader["CustomerName"]?.ToString() ?? "",
                        CustomerContactName = reader["CustomerContactName"]?.ToString() ?? "",
                        CustomerEmail = reader["CustomerEmail"]?.ToString() ?? "",
                        CustomerPhone = reader["CustomerPhone"]?.ToString() ?? "",
                        CustomerAddress = reader["CustomerAddress"]?.ToString() ?? "",
                        EmployeeName = reader["EmployeeName"]?.ToString() ?? "",
                        ShipperName = reader["ShipperName"]?.ToString() ?? "",
                        ShipperPhone = reader["ShipperPhone"]?.ToString() ?? ""
                    });
                }
            }

            result.DataItems = data;
            return result;
        }

        /// <summary>
        /// Lấy thông tin 1 đơn hàng
        /// </summary>
        public async Task<OrderViewInfo?> GetAsync(int orderID)
        {
            OrderViewInfo? data = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"SELECT * FROM Orders
                                        JOIN Customers ON Orders.CustomerID = Customers.CustomerID
                                        WHERE OrderID=@OrderID";

                await conn.OpenAsync();
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);

                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    data = new OrderViewInfo()
                    {
                        OrderID = Convert.ToInt32(reader["OrderID"]),
                        CustomerID = reader["CustomerID"] as int?,
                        OrderTime = Convert.ToDateTime(reader["OrderTime"]),
                        DeliveryProvince = reader["DeliveryProvince"]?.ToString(),
                        DeliveryAddress = reader["DeliveryAddress"]?.ToString(),
                        Status = (OrderStatusEnum)Convert.ToInt32(reader["Status"]),
                        CustomerName = reader["CustomerName"]?.ToString(),
                        CustomerPhone = reader["Phone"]?.ToString()
                    };
                }
            }
            return data;
        }

        /// <summary>
        /// Thêm đơn hàng
        /// </summary>
        public async Task<int> AddAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Orders
                           (CustomerID, OrderTime, DeliveryProvince,
                            DeliveryAddress, Status)
                           VALUES
                           (@CustomerID, @OrderTime, @DeliveryProvince,
                            @DeliveryAddress, @Status);
                           SELECT CAST(SCOPE_IDENTITY() AS INT)";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật đơn hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Order data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Orders
                           SET CustomerID = @CustomerID,
                               DeliveryProvince = @DeliveryProvince,
                               DeliveryAddress = @DeliveryAddress,
                               EmployeeID = @EmployeeID,
                               AcceptTime = @AcceptTime,
                               ShipperID = @ShipperID,
                               ShippedTime = @ShippedTime,
                               FinishedTime = @FinishedTime,
                               Status = @Status
                           WHERE OrderID = @OrderID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa đơn hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM Orders WHERE OrderID = @OrderID";

            int rows = await connection.ExecuteAsync(sql, new { OrderID = orderID });
            return rows > 0;
        }

        /// <summary>
        /// Danh sách chi tiết đơn hàng
        /// </summary>
        public async Task<List<OrderDetailViewInfo>> ListDetailsAsync(int orderID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT od.*, p.ProductName
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @OrderID";

            var data = await connection.QueryAsync<OrderDetailViewInfo>(sql,
                new { OrderID = orderID });

            return data.ToList();
        }

        /// <summary>
        /// Lấy 1 chi tiết đơn hàng
        /// </summary>
        public async Task<OrderDetailViewInfo?> GetDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT od.*, p.ProductName
                           FROM OrderDetails od
                           JOIN Products p ON od.ProductID = p.ProductID
                           WHERE od.OrderID = @OrderID
                           AND od.ProductID = @ProductID";

            return await connection.QueryFirstOrDefaultAsync<OrderDetailViewInfo>(sql,
                new { OrderID = orderID, ProductID = productID });
        }

        /// <summary>
        /// Thêm mặt hàng vào đơn hàng
        /// </summary>
        public async Task<bool> AddDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO OrderDetails
                           (OrderID, ProductID, Quantity, SalePrice)
                           VALUES
                           (@OrderID, @ProductID, @Quantity, @SalePrice)";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Cập nhật chi tiết đơn hàng
        /// </summary>
        public async Task<bool> UpdateDetailAsync(OrderDetail data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE OrderDetails
                           SET Quantity = @Quantity,
                               SalePrice = @SalePrice
                           WHERE OrderID = @OrderID
                           AND ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa mặt hàng khỏi đơn hàng
        /// </summary>
        public async Task<bool> DeleteDetailAsync(int orderID, int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM OrderDetails
                           WHERE OrderID = @OrderID
                           AND ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql,
                new { OrderID = orderID, ProductID = productID });

            return rows > 0;
        }
    }
}
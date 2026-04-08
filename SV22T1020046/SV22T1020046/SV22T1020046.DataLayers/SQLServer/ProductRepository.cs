using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.Catalog;
using SV22T1020046.Models.Common;

namespace SV22T1020046.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp thực hiện các thao tác truy xuất dữ liệu bảng Products,
    /// ProductAttributes và ProductPhotos trong SQL Server
    /// </summary>
    public class ProductRepository : IProductRepository
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        public ProductRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Tìm kiếm danh sách mặt hàng có phân trang
        /// </summary>
        public async Task<PagedResult<Product>> ListAsync(ProductSearchInput input)
        {
            using var connection = new SqlConnection(_connectionString);

            var result = new PagedResult<Product>()
            {
                Page = input.Page,
                PageSize = input.PageSize
            };

            string searchValue = $"%{input.SearchValue}%";

            // Sắp xếp
            string orderClause = input.SortBy switch
            {
                "price_asc" => "Price ASC",
                "price_desc" => "Price DESC",
                "newest" => "ProductID DESC",
                _ => "ProductName ASC"
            };

            // Điều kiện lọc
            string whereClause = @"(@SearchValue = '' OR ProductName LIKE @SearchValue)
                                AND (@CategoryID = 0 OR CategoryID = @CategoryID)
                                AND (@SupplierID = 0 OR SupplierID = @SupplierID)
                                AND (@MinPrice = 0 OR Price >= @MinPrice)
                                AND (@MaxPrice = 0 OR Price <= @MaxPrice)
                                AND (@IsSelling IS NULL OR IsSelling = @IsSelling)";

            string countSQL = $@"SELECT COUNT(*) FROM Products WHERE {whereClause}";

            result.RowCount = await connection.ExecuteScalarAsync<int>(
                countSQL, new
                {
                    SearchValue = input.SearchValue == "" ? "" : searchValue,
                    CategoryID = input.CategoryID,
                    SupplierID = input.SupplierID,
                    MinPrice = input.MinPrice,
                    MaxPrice = input.MaxPrice,
                    IsSelling = input.IsSelling
                });

            if (result.RowCount == 0)
                return result;

            string dataSQL = $@"SELECT *
                               FROM Products
                               WHERE {whereClause}
                               ORDER BY {orderClause}
                               OFFSET @Offset ROWS
                               FETCH NEXT @PageSize ROWS ONLY";

            var data = await connection.QueryAsync<Product>(dataSQL,
                new
                {
                    SearchValue = input.SearchValue == "" ? "" : searchValue,
                    CategoryID = input.CategoryID,
                    SupplierID = input.SupplierID,
                    MinPrice = input.MinPrice,
                    MaxPrice = input.MaxPrice,
                    IsSelling = input.IsSelling,
                    Offset = input.Offset,
                    PageSize = input.PageSize
                });

            result.DataItems = data.ToList();
            return result;
        }

        /// <summary>
        /// Lấy thông tin 1 mặt hàng
        /// </summary>
        public async Task<Product?> GetAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT * 
                           FROM Products
                           WHERE ProductID = @ProductID";

            return await connection.QueryFirstOrDefaultAsync<Product>(sql,
                new { ProductID = productID });
        }

        /// <summary>
        /// Thêm mới mặt hàng
        /// </summary>
        public async Task<int> AddAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO Products
                           (ProductName, ProductDescription, SupplierID,
                            CategoryID, Unit, Price, Photo, IsSelling)
                           VALUES
                           (@ProductName, @ProductDescription, @SupplierID,
                            @CategoryID, @Unit, @Price, @Photo, @IsSelling);
                           SELECT CAST(SCOPE_IDENTITY() AS INT)";

            return await connection.ExecuteScalarAsync<int>(sql, data);
        }

        /// <summary>
        /// Cập nhật mặt hàng
        /// </summary>
        public async Task<bool> UpdateAsync(Product data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE Products
                           SET ProductName = @ProductName,
                               ProductDescription = @ProductDescription,
                               SupplierID = @SupplierID,
                               CategoryID = @CategoryID,
                               Unit = @Unit,
                               Price = @Price,
                               Photo = @Photo,
                               IsSelling = @IsSelling
                           WHERE ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa mặt hàng
        /// </summary>
        public async Task<bool> DeleteAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = "DELETE FROM Products WHERE ProductID = @ProductID";

            int rows = await connection.ExecuteAsync(sql, new { ProductID = productID });
            return rows > 0;
        }

        /// <summary>
        /// Kiểm tra mặt hàng có dữ liệu liên quan không
        /// </summary>
        public async Task<bool> IsUsedAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT COUNT(*)
                           FROM OrderDetails
                           WHERE ProductID = @ProductID";

            int count = await connection.ExecuteScalarAsync<int>(sql,
                new { ProductID = productID });

            return count > 0;
        }

        /// <summary>
        /// Lấy danh sách thuộc tính của mặt hàng
        /// </summary>
        public async Task<List<ProductAttribute>> ListAttributesAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE ProductID = @ProductID
                           ORDER BY DisplayOrder";

            var data = await connection.QueryAsync<ProductAttribute>(sql,
                new { ProductID = productID });

            return data.ToList();
        }

        /// <summary>
        /// Lấy thông tin 1 thuộc tính
        /// </summary>
        public async Task<ProductAttribute?> GetAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductAttributes
                           WHERE AttributeID = @AttributeID";

            return await connection.QueryFirstOrDefaultAsync<ProductAttribute>(sql,
                new { AttributeID = attributeID });
        }

        /// <summary>
        /// Thêm thuộc tính
        /// </summary>
        public async Task<long> AddAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductAttributes
                           (ProductID, AttributeName, AttributeValue, DisplayOrder)
                           VALUES
                           (@ProductID, @AttributeName, @AttributeValue, @DisplayOrder);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT)";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        /// <summary>
        /// Cập nhật thuộc tính
        /// </summary>
        public async Task<bool> UpdateAttributeAsync(ProductAttribute data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductAttributes
                           SET AttributeName = @AttributeName,
                               AttributeValue = @AttributeValue,
                               DisplayOrder = @DisplayOrder
                           WHERE AttributeID = @AttributeID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa thuộc tính
        /// </summary>
        public async Task<bool> DeleteAttributeAsync(long attributeID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductAttributes
                           WHERE AttributeID = @AttributeID";

            int rows = await connection.ExecuteAsync(sql, new { AttributeID = attributeID });
            return rows > 0;
        }

        /// <summary>
        /// Lấy danh sách ảnh của mặt hàng
        /// </summary>
        public async Task<List<ProductPhoto>> ListPhotosAsync(int productID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE ProductID = @ProductID
                           ORDER BY DisplayOrder";

            var data = await connection.QueryAsync<ProductPhoto>(sql,
                new { ProductID = productID });

            return data.ToList();
        }

        /// <summary>
        /// Lấy thông tin 1 ảnh
        /// </summary>
        public async Task<ProductPhoto?> GetPhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT *
                           FROM ProductPhotos
                           WHERE PhotoID = @PhotoID";

            return await connection.QueryFirstOrDefaultAsync<ProductPhoto>(sql,
                new { PhotoID = photoID });
        }

        /// <summary>
        /// Thêm ảnh
        /// </summary>
        public async Task<long> AddPhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"INSERT INTO ProductPhotos
                           (ProductID, Photo, Description, DisplayOrder, IsHidden)
                           VALUES
                           (@ProductID, @Photo, @Description, @DisplayOrder, @IsHidden);
                           SELECT CAST(SCOPE_IDENTITY() AS BIGINT)";

            return await connection.ExecuteScalarAsync<long>(sql, data);
        }

        /// <summary>
        /// Cập nhật ảnh
        /// </summary>
        public async Task<bool> UpdatePhotoAsync(ProductPhoto data)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"UPDATE ProductPhotos
                           SET Photo = @Photo,
                               Description = @Description,
                               DisplayOrder = @DisplayOrder,
                               IsHidden = @IsHidden
                           WHERE PhotoID = @PhotoID";

            int rows = await connection.ExecuteAsync(sql, data);
            return rows > 0;
        }

        /// <summary>
        /// Xóa ảnh
        /// </summary>
        public async Task<bool> DeletePhotoAsync(long photoID)
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"DELETE FROM ProductPhotos
                           WHERE PhotoID = @PhotoID";

            int rows = await connection.ExecuteAsync(sql, new { PhotoID = photoID });
            return rows > 0;
        }
    }
}
using Dapper;
using Microsoft.Data.SqlClient;
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.Models.DataDictionary;

namespace SV22T1020046.DataLayers.SQLServer
{
    /// <summary>
    /// Lớp truy xuất dữ liệu bảng Provinces
    /// </summary>
    public class ProvinceRepository : IDataDictionaryRepository<Province>
    {
        private readonly string _connectionString;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="connectionString"></param>
        public ProvinceRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Lấy danh sách tỉnh/thành
        /// </summary>
        public async Task<List<Province>> ListAsync()
        {
            using var connection = new SqlConnection(_connectionString);

            string sql = @"SELECT ProvinceName
                           FROM Provinces
                           ORDER BY ProvinceName";

            var data = await connection.QueryAsync<Province>(sql);

            return data.ToList();
        }
    }
}
using SV22T1020046.DataLayers.Interfaces;
using SV22T1020046.DataLayers.SQLServer;
using SV22T1020046.Models.DataDictionary;

namespace SV22T1020046.BusinessLayers
{
    public static class DictionaryDataService
    {
        private static readonly IDataDictionaryRepository<Province> provinceDB;

        static DictionaryDataService()
        {
            provinceDB = new ProvinceRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// Lấy danh sách tỉnh thành (Bất đồng bộ)
        /// </summary>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            var data = await provinceDB.ListAsync();
            return data.ToList();
        }

        /// <summary>
        /// Hàm đồng bộ (Dùng để fix lỗi nếu Controller của bạn không dùng await)
        /// </summary>
        public static List<Province> ListProvinces()
        {
            return provinceDB.ListAsync().GetAwaiter().GetResult().ToList();
        }
    }
}
using ITAssetManager.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories.Contracts
{
    public interface IAssetRepository
    {
        Task<IEnumerable<Asset>> GetAllAsync(
           Expression<Func<Asset, bool>>? filter = null,
           int? skip = null,
           int? take = null,
           bool ignoreQueryFilters = false);

        Task<int> CountAsync(
            Expression<Func<Asset, bool>>? filter = null,
            bool ignoreQueryFilters = false);


        Task<Asset?> GetDetailsByIdAsync(int id);


        Task<Asset?> GetByIdAsync(int id, bool ignoreQueryFilters = false);

        Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeAssetId = null);

        Task<bool> AddAsync(Asset asset);

        Task<bool> UpdateAsync(Asset asset);
    }
}

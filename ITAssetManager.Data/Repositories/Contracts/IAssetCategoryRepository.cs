using ITAssetManager.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories.Contracts
{
    public interface IAssetCategoryRepository
    {
        Task<IEnumerable<AssetCategory>> GetAllAsync();
        Task<bool> ExistsAsync(int id);
    }
}

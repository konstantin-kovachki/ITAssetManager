using ITAssetManager.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories.Contracts
{
    public interface IAssetAssignmentRepository
    {
        Task<IEnumerable<AssetAssignment>> GetAllAsync(bool activeOnly, int skip, int take);

        Task<int> CountAsync(bool activeOnly);
        Task<AssetAssignment?> GetByIdAsync(int id);
        Task<IEnumerable<AssetAssignment>> GetByUserIdAsync(string userId);
        Task<Employee?> GetEmployeeByUserIdAsync(string userId);
        Task<IEnumerable<Asset>> GetAvailableAssetsAsync();
        Task<IEnumerable<Employee>> GetEmployeesAsync();

        Task<bool> AddAsync(AssetAssignment assignment);

        Task<bool> UpdateAsync(AssetAssignment assignment);
    }
}

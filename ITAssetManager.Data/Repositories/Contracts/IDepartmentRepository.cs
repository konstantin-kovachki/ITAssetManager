using ITAssetManager.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories.Contracts
{
    public interface IDepartmentRepository
    {
        Task<IEnumerable<Department>> GetAllAsync();
        Task<IEnumerable<Department>> GetAllWithAssetsAndEmployeesAsync();
        Task<Department?> GetByIdWithAssetsAndEmployeesAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}

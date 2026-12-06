using ITAssetManager.Services.Models.Common;
using ITAssetManager.Services.Models.Departments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core.Contracts
{
    public interface IDepartmentService
    {
        Task<IEnumerable<LookupDto>> GetAllForSelectAsync();

        Task<IEnumerable<DepartmentListDto>> GetAllAsync();

        Task<DepartmentDetailsDto> GetDetailsAsync(int id);
    }
}

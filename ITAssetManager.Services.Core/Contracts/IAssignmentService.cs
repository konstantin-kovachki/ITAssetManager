using ITAssetManager.Services.Models.Assignments;
using ITAssetManager.Services.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core.Contracts
{
    public interface IAssignmentService
    {
        Task<IEnumerable<AssignmentAllDto>> GetAllAsync(bool activeOnly, int pageNumber);

        Task<int> GetCountAsync(bool activeOnly);
        Task AssignAsync(AssignmentFormDto model);
        Task ReturnAsync(int assignmentId);
        Task<IEnumerable<LookupDto>> GetAvailableAssetsAsync();

        Task<IEnumerable<LookupDto>> GetEmployeesAsync();
        Task<string?> GetEmployeeNameByUserIdAsync(string userId);
        Task<IEnumerable<AssignmentAllDto>> GetByUserIdAsync(string userId);
    }
}

using ITAssetManager.Services.Models.Common;
using ITAssetManager.Services.Models.Employees;

namespace ITAssetManager.Services.Core.Contracts
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeAllDto>> GetAllAsync(string? searchTerm, int pageNumber);

        Task<int> GetCountAsync(string? searchTerm);


        Task<EmployeeFormDto> GetForEditAsync(int id);


        Task<int> CreateAsync(EmployeeFormDto model);

        Task EditAsync(int id, EmployeeFormDto model);


        Task<bool> ToggleDeleteAsync(int id);

        Task<IEnumerable<UserLookupDto>> GetFreeUsersAsync(int? employeeId);
    }
}

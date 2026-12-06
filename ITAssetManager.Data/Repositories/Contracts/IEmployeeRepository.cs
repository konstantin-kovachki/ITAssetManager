using Microsoft.AspNetCore.Identity;
using ITAssetManager.DataModels;

namespace ITAssetManager.Data.Repositories.Contracts
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllAsync(string? searchTerm, int skip, int take);

        Task<int> CountAsync(string? searchTerm);

        Task<Employee?> GetByIdAsync(int id, bool includeDeleted);

        Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId);

        Task<bool> IsUserLinkedAsync(string userId, int? excludeEmployeeId);

        Task<bool> UserExistsAsync(string userId);

        Task<IEnumerable<IdentityUser>> GetFreeUsersAsync(int? excludeEmployeeId);

        Task<bool> HasActiveAssignmentsAsync(int employeeId);

        Task<bool> AddAsync(Employee employee);

        Task<bool> UpdateAsync(Employee employee);
    }
}

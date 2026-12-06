using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManager.Data.Repositories
{
    public class EmployeeRepository : BaseRepository, IEmployeeRepository
    {
        public EmployeeRepository(AssetManagerDbContext dbContext)
           : base(dbContext)
        {
        }

        public async Task<IEnumerable<Employee>> GetAllAsync(string? searchTerm, int skip, int take)
        {
            IQueryable<Employee> query = this.BuildSearchQuery(searchTerm);

            return await query
                .Include(e => e.Department)  
                .Include(e => e.User)        
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .ThenBy(e => e.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> CountAsync(string? searchTerm)
        {
            IQueryable<Employee> query = this.BuildSearchQuery(searchTerm);

            return await query.CountAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id, bool includeDeleted)
        {
            IQueryable<Employee> query = this.DbContext.Employees;

            if (includeDeleted)
            {
                query = query.IgnoreQueryFilters();
            }

            return await query.FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<bool> EmailExistsAsync(string email, int? excludeEmployeeId)
        {
            return await this.DbContext.Employees
                .IgnoreQueryFilters()
                .AnyAsync(e => e.Email == email && e.Id != excludeEmployeeId);
        }

        public async Task<bool> IsUserLinkedAsync(string userId, int? excludeEmployeeId)
        {
            return await this.DbContext.Employees
                .IgnoreQueryFilters()
                .AnyAsync(e => e.UserId == userId && e.Id != excludeEmployeeId);
        }

        public async Task<bool> UserExistsAsync(string userId)
        {
            return await this.DbContext.Users.AnyAsync(u => u.Id == userId);
        }

        public async Task<IEnumerable<IdentityUser>> GetFreeUsersAsync(int? excludeEmployeeId)
        {
            return await this.DbContext.Users
                .AsNoTracking()
                .Where(u => !this.DbContext.Employees
                    .IgnoreQueryFilters()
                    .Any(e => e.UserId == u.Id && e.Id != excludeEmployeeId))
                .OrderBy(u => u.Email)
                .ToListAsync();
        }

        public async Task<bool> HasActiveAssignmentsAsync(int employeeId)
        {
            return await this.DbContext.AssetAssignments
                .AnyAsync(a => a.EmployeeId == employeeId && a.ReturnedOn == null);
        }

        public async Task<bool> AddAsync(Employee employee)
        {
            await this.DbContext.Employees.AddAsync(employee);
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            this.DbContext.Employees.Update(employee);
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }
        private IQueryable<Employee> BuildSearchQuery(string? searchTerm)
        {
            IQueryable<Employee> query = this.DbContext.Employees
                .AsNoTracking()
                .IgnoreQueryFilters();  

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim();

                query = query.Where(e => e.FirstName.Contains(term) ||
                                         e.LastName.Contains(term) ||
                                         e.Email.Contains(term));
            }

            return query;
        }
    }
}

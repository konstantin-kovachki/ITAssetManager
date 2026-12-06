using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManager.Data.Repositories
{
    public class DepartmentRepository : BaseRepository, IDepartmentRepository
    {
        public DepartmentRepository(AssetManagerDbContext dbContext)
            : base(dbContext)
        {
        }
        public async Task<bool> ExistsAsync(int id)
        {
            return await this.DbContext
                .Departments
                .AnyAsync(d => d.Id == id);
        }

        public async Task<IEnumerable<Department>> GetAllAsync()
        {
            return await this.DbContext
                .Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToArrayAsync();
        }

        public async Task<IEnumerable<Department>> GetAllWithAssetsAndEmployeesAsync()
        {
            return await this.DbContext
                          .Departments
                          .AsNoTracking()
                          .Include(d => d.Assets)
                          .Include(d => d.Employees)
                          .OrderBy(d => d.Name)
                          .ToArrayAsync();
        }

        public async Task<Department?> GetByIdWithAssetsAndEmployeesAsync(int id)
        {
            return await this.DbContext
              .Departments
              .AsNoTracking()
              .Include(d => d.Assets)
                  .ThenInclude(a => a.AssetCategory)
              .Include(d => d.Employees)
              .FirstOrDefaultAsync(d => d.Id == id);
        }
    }
}

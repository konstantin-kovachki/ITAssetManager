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
    }
}

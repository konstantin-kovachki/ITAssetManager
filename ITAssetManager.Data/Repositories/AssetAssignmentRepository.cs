using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories
{
    public class AssetAssignmentRepository : BaseRepository, IAssetAssignmentRepository
    {
        public AssetAssignmentRepository(AssetManagerDbContext dbContext)
            : base(dbContext)
        {
        }

        public async Task<IEnumerable<AssetAssignment>> GetAllAsync(bool activeOnly, int skip, int take)
        {
            IQueryable<AssetAssignment> query = this.BuildQuery(activeOnly);

            return await query
                .Include(a => a.Asset)
                .Include(a => a.Employee)
                .OrderByDescending(a => a.AssignedOn)   // newest first
                .ThenByDescending(a => a.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        public async Task<int> CountAsync(bool activeOnly)
        {
            IQueryable<AssetAssignment> query = this.BuildQuery(activeOnly);

            return await query.CountAsync();
        }

        public async Task<AssetAssignment?> GetByIdAsync(int id)
        {
            return await this.DbContext.AssetAssignments
                .Include(a => a.Asset)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<AssetAssignment>> GetByUserIdAsync(string userId)
        {
            return await this.DbContext.AssetAssignments
                .AsNoTracking()
                .Include(a => a.Asset)
                .Include(a => a.Employee)
                .Where(a => a.Employee.UserId == userId)
                .OrderByDescending(a => a.AssignedOn)
                .ThenByDescending(a => a.Id)
                .ToListAsync();
        }

        public async Task<Employee?> GetEmployeeByUserIdAsync(string userId)
        {
            return await this.DbContext.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userId);
        }

        public async Task<IEnumerable<Asset>> GetAvailableAssetsAsync()
        {
            return await this.DbContext.Assets
                .AsNoTracking()
                .Where(a => a.Status == AssetStatus.InStorage)
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<Employee>> GetEmployeesAsync()
        {
            return await this.DbContext.Employees
                .AsNoTracking()
                .OrderBy(e => e.LastName)
                .ThenBy(e => e.FirstName)
                .ToListAsync();
        }

        public async Task<bool> AddAsync(AssetAssignment assignment)
        {
            await this.DbContext.AssetAssignments.AddAsync(assignment);
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }

        public async Task<bool> UpdateAsync(AssetAssignment assignment)
        {
            this.DbContext.AssetAssignments.Update(assignment);
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }

        private IQueryable<AssetAssignment> BuildQuery(bool activeOnly)
        {
            IQueryable<AssetAssignment> query = this.DbContext.AssetAssignments.AsNoTracking();

            if (activeOnly)
            {
                query = query.Where(a => a.ReturnedOn == null);
            }

            return query;
        }
    }
}

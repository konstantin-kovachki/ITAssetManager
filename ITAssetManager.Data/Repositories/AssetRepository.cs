using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories
{
    public class AssetRepository : BaseRepository, IAssetRepository
    {
        public AssetRepository(AssetManagerDbContext dbContext) : base(dbContext)
        {

        }

        public async Task<bool> AddAsync(Asset asset)
        {
            await this.DbContext.Assets.AddAsync(asset); 
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }

        public async Task<int> CountAsync(Expression<Func<Asset, bool>>? filter = null, bool ignoreQueryFilters = false)
        {
            IQueryable<Asset> query = this.DbContext.Assets.AsNoTracking();

            if (ignoreQueryFilters)
            {
                query = query.IgnoreQueryFilters();
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Asset>> GetAllAsync(Expression<Func<Asset, bool>>? filter = null, int? skip = null, int? take = null, bool ignoreQueryFilters = false)
        {
            IQueryable<Asset> query = this.DbContext
             .Assets
             .AsNoTracking()                
             .Include(a => a.AssetCategory) 
             .Include(a => a.Department);    

            if (ignoreQueryFilters)
            {

                query = query.IgnoreQueryFilters();
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            query = query
                .OrderBy(a => a.Name)
                .ThenBy(a => a.Id);

            if (skip.HasValue && skip.Value > 0)
            {
                query = query.Skip(skip.Value);
            }

            if (take.HasValue && take.Value > 0)
            {
                query = query.Take(take.Value);
            }

            return await query.ToArrayAsync();
        }

        public async Task<Asset?> GetByIdAsync(int id, bool ignoreQueryFilters = false)
        {
            IQueryable<Asset> query = this.DbContext.Assets;

            if (ignoreQueryFilters)
            {
                query = query.IgnoreQueryFilters();  
            }

            return await query.SingleOrDefaultAsync(a => a.Id == id);
        }

        public async Task<Asset?> GetDetailsByIdAsync(int id)
        {
            return await this.DbContext
                 .Assets
                 .AsNoTracking()
                 .Include(a => a.AssetCategory)
                 .Include(a => a.Department)
                 .SingleOrDefaultAsync(a => a.Id == id);
        }

        public async Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeAssetId = null)
        {
            return await this.DbContext
               .Assets
               .IgnoreQueryFilters()
               .AnyAsync(a => a.SerialNumber == serialNumber &&
                              (excludeAssetId == null || a.Id != excludeAssetId));
        }

        public async Task<bool> UpdateAsync(Asset asset)
        {
            this.DbContext.Assets.Update(asset);   
            int changedRows = await this.SaveChangesAsync();

            return changedRows > 0;
        }
    }
}

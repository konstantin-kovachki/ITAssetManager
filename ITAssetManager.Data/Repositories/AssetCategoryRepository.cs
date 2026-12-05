using ITAssetManager.Data.Repositories.Contracts;
using ITAssetManager.DataModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories
{
    public class AssetCategoryRepository : BaseRepository, IAssetCategoryRepository
    {
        public AssetCategoryRepository(AssetManagerDbContext dbContext) 
            : base(dbContext)
        {

        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await this.DbContext
                 .AssetCategories
                 .AnyAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<AssetCategory>> GetAllAsync()
        {
            return await this.DbContext
                .AssetCategories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToArrayAsync();
        }
    }
}

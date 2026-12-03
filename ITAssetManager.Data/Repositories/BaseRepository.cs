using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Repositories
{
    public abstract class BaseRepository
    {
        protected BaseRepository(AssetManagerDbContext dbContext)
        {
            this.DbContext = dbContext;
        }


        protected AssetManagerDbContext DbContext { get; }


        protected async Task<int> SaveChangesAsync()
        {
            return await this.DbContext.SaveChangesAsync();
        }
    }
}

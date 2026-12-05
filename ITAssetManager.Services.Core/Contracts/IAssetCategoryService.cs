using ITAssetManager.Services.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Services.Core.Contracts
{
    public interface IAssetCategoryService
    {
        Task<IEnumerable<LookupDto>> GetAllForSelectAsync();
    }
}
